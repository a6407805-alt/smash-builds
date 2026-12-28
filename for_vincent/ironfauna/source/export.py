import struct,os,numpy as np,glob
from scipy.spatial.transform import Rotation
import moves; from rig import *
OUT='pak'; [os.makedirs(f'{OUT}/{d}',exist_ok=True) for d in('Clips','Figures','Portraits','Audio')]
fs=lambda a:np.asarray(a,'<f4').tobytes();i4=lambda *a:struct.pack('<%di'%len(a),*a)
def st(s):b=s.encode();return bytes([len(b)])+b
def F1(a):a=np.asarray(a);return a[:1] if np.ptp(a,axis=0).max()<1e-6 else a
def quat(R):
    q=Rotation.from_matrix(R).as_quat();d=np.sign((q[1:]*q[:-1]).sum(1));d[d==0]=1;q[1:]*=np.cumprod(d)[:,None];return q
stats={}
for mi,f in enumerate(sorted(glob.glob('m/*.npz'))):
    z=np.load(f);d={k:z[k] for k in z.files};R=Rig(d);id=f'IronFauna{mi+1}';bn=[str(x) for x in d['names']]
    V,B=d['V'],d['B'];sub={b:V[B==j][np.random.default_rng(1).permutation((B==j).sum())[:60]]-d['J'][j] for j,b in enumerate(bn)}
    ex={b:np.concatenate([sub[b],(V[B==j]-d['J'][j])[[ (V[B==j][:,a]*s).argmax() for a in range(3) for s in(1,-1)]]]) for j,b in enumerate(bn)}
    cl={};cb=i4(len(moves.C))
    for nm,(n,lp,k) in moves.C.items():
        W,p=R.solve(sample(n,k))
        if nm!='LedgeHang':
            low=np.min([np.einsum('nij,mj->nmi',W[b],ex[b])[:,:,1].min(1)+p[b][:,1] for b in NAMES],axis=0);up=np.maximum(0,-low-.012)
            if nm in('Launched','Hurt'):up*=0
            for b in NAMES:p[b]=p[b]+np.stack([0*up,up,0*up],1)
        pts=R.points(W,p);cb+=st(nm)+i4(n)+bytes([lp])+i4(9*(n+1))+fs(pts);cl[nm]=(n,R.local(W,p))
        if nm=='LedgeHang':stats[id]=[round(float(x),3) for x in pts[0,3]]
    open(f'{OUT}/Clips/{id}.clips','wb').write(cb)
    N=NAMES;nodes=[(id,-1,(0,0,0)),('Body',0,(0,0,0))]+[(n,0 if PAR[n] is None else 2+N.index(PAR[n]),R.J[n]-(R.J[PAR[n]] if PAR[n] else 0)) for n in N]
    fb=i4(len(nodes))
    for n,pa,x in nodes:fb+=st(n)+i4(pa)+fs(x)+fs([0,0,0,1])+fs([1,1,1])
    fb+=i4(1,len(N))+i4(*range(2,2+len(N)))
    one=np.ones(len(V));T=d['T'];fb+=st(id)+i4(len(V))+fs(V)+fs(d['N'])+i4(len(V))+fs(np.c_[d['S'],one])+i4(len(V))+fs(np.c_[d['C'],one])+i4(len(V))+fs(d['I'])+i4(T.size)+T.astype('<i4').tobytes()
    w=np.zeros(len(V),dtype=[('i','<i4',4),('w','<f4',4)]);w['i'][:,0]=np.array([N.index(b) for b in bn])[B];w['w'][:,0]=1;fb+=i4(len(V))+w.tobytes()+i4(len(N))
    for n in N:x=-R.J[n];fb+=fs([1,0,0,x[0],0,1,0,x[1],0,0,1,x[2]])
    fb+=i4(len(cl))
    for nm,(n,L) in cl.items():
        fb+=st(nm)+i4(n,len(N))
        for j,b in enumerate(N):
            T0,R0=L[b];p=F1(T0);q=F1(np.round(quat(R0)*32767));fb+=i4(2+j)+i4(p.size)+fs(p)+i4(q.size)+q.astype('<i2').tobytes()+i4(3)+fs([1,1,1])
    open(f'{OUT}/Figures/{id}.fig','wb').write(fb);print(id,len(V),len(T),len(fb),len(cb),'hang',stats[id],flush=True)
