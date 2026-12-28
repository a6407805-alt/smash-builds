"""pose -> IK -> bone matrices. Unity axes: x right, y up, z forward. Poses are written for a 2.07 m mech and scaled."""
import numpy as np
from scipy.interpolate import PchipInterpolator
FIELDS=dict(h=3,hr=3,s=3,n=3,l=3,r=3,fl=4,fr=4,R=3,T=3)
G=dict(h=(0,-.10,0),hr=(0,14,0),s=(6,10,0),n=(0,0,0),l=(-.20,1.62,.44),r=(.20,1.55,.30),fl=(-.19,0,.24,0),fr=(.21,0,-.26,0),R=(0,0,0),T=(0,0,0))
def P(**o): q=dict(G); [q.__setitem__(k,tuple(v)+((0,) if FIELDS[k]==4 and len(v)==3 else ())) for k,v in o.items()]; return q
def on(b,**o): q=dict(b); q.update({k:tuple(v)+((0,) if FIELDS[k]==4 and len(v)==3 else ()) for k,v in o.items()}); return q
def mir(p):
    f=lambda v:(-v[0],)+tuple(v[1:]); e=lambda v:(v[0],-v[1],-v[2])
    return dict(h=f(p['h']),hr=e(p['hr']),s=e(p['s']),n=e(p['n']),l=f(p['r']),r=f(p['l']),fl=f(p['fr']),fr=f(p['fl']),R=e(p['R']),T=f(p['T']))
def rx(a): a=np.radians(a);c,s,o,i=np.cos(a),np.sin(a),0*a,0*a+1; return np.stack([i,o,o,o,c,-s,o,s,c],-1).reshape(-1,3,3)
def ry(a): a=np.radians(a);c,s,o,i=np.cos(a),np.sin(a),0*a,0*a+1; return np.stack([c,o,s,o,i,o,-s,o,c],-1).reshape(-1,3,3)
def rz(a): a=np.radians(a);c,s,o,i=np.cos(a),np.sin(a),0*a,0*a+1; return np.stack([c,-s,o,s,c,o,o,o,i],-1).reshape(-1,3,3)
def eul(e): return ry(e[:,1])@rx(e[:,0])@rz(e[:,2])
nz=lambda v:v/np.maximum(np.linalg.norm(v,axis=-1,keepdims=True),1e-9)
mv=lambda R,v:np.einsum('nij,nj->ni',R,np.broadcast_to(v,(len(R),3)))
def limb(a,t,l1,l2,pole,front):
    d=t-a;L=np.linalg.norm(d,axis=1);L2=np.clip(L,abs(l1-l2)+.02,l1+l2-.004);u=nz(d)
    q=pole-(pole*u).sum(1,keepdims=True)*u; q=nz(q)
    x=(l1*l1-l2*l2+L2**2)/(2*L2);y=np.sqrt(np.maximum(l1*l1-x*x,0))
    k=a+u*x[:,None]+q*y[:,None];e=a+u*L2[:,None]
    def fr(dirv):
        Y=-dirv;Z=q*front;Z=nz(Z-(Z*Y).sum(1,keepdims=True)*Y);X=np.cross(Y,Z);return np.stack([X,Y,Z],-1)
    return k,e,fr(nz(k-a)),fr(nz(e-k))
def sample(n,keys,loop=False):
    f=sorted(keys);assert f[0]==0 and f[-1]==n,(f,n);t=np.arange(n+1);o={}
    for k in FIELDS:
        A=np.array([keys[i][k] for i in f],float);o[k]=PchipInterpolator(f,A)(t) if len(f)>1 else np.repeat(A,n+1,0)
    return o
NAMES=['hips','spine','head','thigh.l','calf.l','foot.l','uarm.l','fore.l','hand.l','thigh.r','calf.r','foot.r','uarm.r','fore.r','hand.r']
PAR={'hips':None,'spine':'hips','head':'spine','thigh.l':'hips','calf.l':'thigh.l','foot.l':'calf.l','uarm.l':'spine','fore.l':'uarm.l','hand.l':'fore.l','thigh.r':'hips','calf.r':'thigh.r','foot.r':'calf.r','uarm.r':'spine','fore.r':'uarm.r','hand.r':'fore.r'}
class Rig:
    def __init__(s,npz):
        s.J=dict(zip([str(x) for x in npz['names']],npz['J']));s.k=float(npz['K'])/.42
    def solve(s,o):
        J=s.J;k=s.k;n=len(o['h']);W={};pos={}
        Rr=eul(o['R']);piv=np.array([0,1.0*k,0])
        H=J['hips']+o['h']*k;Rh=eul(o['hr']);W['hips']=Rh;pos['hips']=H
        Rs=Rh@eul(o['s']);W['spine']=Rs;pos['spine']=H+mv(Rh,J['spine']-J['hips'])
        W['head']=eul(o['n']);pos['head']=pos['spine']+mv(Rs,J['head']-J['spine'])
        an=J['foot.l'][1]
        for q,sg,f,hd in(('l',-1,'fl','l'),('r',1,'fr','r')):
            a=H+mv(Rh,J['thigh.'+q]-J['hips']);ft=o[f];wx=J['thigh.'+q][0]-sg*.2016
            t=ft[:,:3]*k+[wx*.6,0,0]
            Rf=ry(ft[:,3]*0+sg*8)@rx(ft[:,3]);t=t+mv(Rf,[0,an,0]);ph=np.radians(ft[:,3]);t=t+np.array([0,1,0])*(np.where(ph>0,.27*np.sin(ph),-.17*np.sin(ph))*np.clip(1-ft[:,1]*4,0,1)*k)[:,None]
            pole=mv(ry(o['hr'][:,1]*.6),np.array([sg*.28,0.,1.]))
            pole=pole+np.array([0,1,0])*np.clip((ft[:,1:2]-.5),0,2)*.8
            kn,e,A,B=limb(a,t,J['thigh.'+q][1]-J['calf.'+q][1],J['calf.'+q][1]-an,pole,1)
            W['thigh.'+q],W['calf.'+q],W['foot.'+q]=A,B,Rf;pos['thigh.'+q],pos['calf.'+q],pos['foot.'+q]=a,kn,e
            a=pos['spine']+mv(Rs,J['uarm.'+q]-J['spine']);wx=J['uarm.'+q][0]-sg*.399
            t=o[hd]*k+[wx*.5,0,0]
            pole=mv(Rs,np.array([sg*.75,-1,-.35]))
            el,e,A,B=limb(a,t,J['uarm.'+q][1]-J['fore.'+q][1],J['fore.'+q][1]-J['hand.'+q][1],pole,-1)
            W['uarm.'+q],W['fore.'+q],W['hand.'+q]=A,B,B;pos['uarm.'+q],pos['fore.'+q],pos['hand.'+q]=a,el,e
        for b in NAMES:
            pos[b]=mv(Rr,pos[b]-piv)+piv+o['T']*k;W[b]=Rr@W[b]
        return W,pos
    def local(s,W,pos):
        out={}
        for b in NAMES:
            p=PAR[b]
            if p is None: out[b]=(pos[b],W[b])
            else: out[b]=(np.broadcast_to(s.J[b]-s.J[p],pos[b].shape),np.swapaxes(W[p],1,2)@W[b])
        return out
    def points(s,W,pos):
        fist=np.array([0,-.14*s.k,.02]);pt=[pos['hips'],pos['spine']+mv(W['spine'],[0,.3*s.k,0]),pos['head']+mv(W['head'],[0,.12*s.k,0]),
         pos['hand.l']+mv(W['hand.l'],fist),pos['hand.r']+mv(W['hand.r'],fist),pos['foot.l'],pos['foot.r'],pos['hand.r']+mv(W['hand.r'],[0,-.2*s.k,.1]),pos['hand.r']+mv(W['hand.r'],[0,-.2*s.k,.5])]
        return np.stack([np.stack([p[:,2],p[:,1]],-1) for p in pt],1)
def skin(d,W,pos,i):
    V=d['V'];N=d['N'];J=d['J'];B=d['B'];o=np.zeros_like(V);m=np.zeros_like(N)
    for j,b in enumerate([str(x) for x in d['names']]):
        q=B==j;o[q]=(V[q]-J[j])@W[b][i].T+pos[b][i];m[q]=N[q]@W[b][i].T
    return o,m
