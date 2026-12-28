import json,struct,os,sys,re,subprocess,numpy as np
from scipy.spatial.transform import Rotation as Ro
G='src/';OUT='pak/'
ORDER='CurlyTail Necromouser EmperorPenguin Cockatrice ToadAlchemist Pyromaniac BandOfTroublemakers PlatyPope CarnivorousQueen Consul KingOfTheMillions CapybaraTrader BloomingBriar Faust MoleAndShrew Surveyor RubberDucky'.split()
COL={'EmperorPenguin':{'Body':'24466B'},'CarnivorousQueen':{'Body':'4F7B2E','Blanket':'C9B23A','Hell':'A81E22'},'MoleAndShrew':{'Body':'26262C'},'PlatyPope':{'Body':'B0835A'}}
#            attack speed, wind-up share, pose size
FEEL={'CurlyTail':(1,1,1),'Necromouser':(1,1,1.1),'EmperorPenguin':(.94,1.12,1.35),'Cockatrice':(1.12,.9,1.3),'ToadAlchemist':(.98,1.1,1.6),'Pyromaniac':(1.2,.82,1.4),'BandOfTroublemakers':(1.04,1.06,1.35),'PlatyPope':(.95,1.08,1.35),'CarnivorousQueen':(1.16,.8,1.3),'Consul':(1.05,.95,1.35),'KingOfTheMillions':(.95,1.1,1.35),'CapybaraTrader':(.88,1.18,1.5),'BloomingBriar':(.9,1.15,1.5),'Faust':(.98,1.02,1.4),'MoleAndShrew':(1.1,.92,1.4),'Surveyor':(.97,1.05,1.3),'RubberDucky':(.9,1.15,1.45)}
LOOP={'Idle','Walk','Run','Fall','Crouch','Shield','Launched','LedgeHang','Hold','CrashLoop'}
ATK='Jab1 Jab2 Jab3 ForwardTilt Roundhouse UpTilt DownTilt DashAttack ForwardSmash UpSmash DownSmash NeutralAir ForwardAir BackAir UpAir DownAir Grab Throw ItemSwing SpecialNeutral SpecialSide SpecialUp SpecialDown CrashFinish'.split()
MAP={'Head':'head','Chest':'spine','HandL':'hand.l','HandR':'hand.r','FootL':'foot.l','FootR':'foot.r','Tail':'tail','ForearmL':'fore.l','ForearmR':'fore.r','UpperArmL':'uarm.l','UpperArmR':'uarm.r'}
T={5120:'i1',5121:'u1',5122:'<i2',5123:'<u2',5125:'<u4',5126:'<f4'};K={'SCALAR':1,'VEC2':2,'VEC3':3,'VEC4':4,'MAT4':16}
fs=lambda a:np.asarray(a,'<f4').tobytes();i4=lambda *a:struct.pack('<%di'%len(a),*a)
def st(s):b=s.encode();return bytes([len(b)])+b
F1=lambda a:a[:1] if np.ptp(a,axis=0).max()<1e-6 else a
hexc=lambda h:[int(h[i:i+2],16)/255 for i in(0,2,4)]
def smooth(V,Tr):
    _,inv=np.unique(np.round(V*2000).astype(int),axis=0,return_inverse=True);inv=inv.ravel();fn=np.cross(V[Tr[:,1]]-V[Tr[:,0]],V[Tr[:,2]]-V[Tr[:,0]]);s=np.zeros((inv.max()+1,3))
    for k in range(3):np.add.at(s,inv[Tr[:,k]],fn)
    return (s/np.maximum(np.linalg.norm(s,axis=1,keepdims=True),1e-12))[inv]
def meshbytes(name,V,N,C,Tr,Jn,Wt,binds):
    one=np.ones(len(V));o=st(name)+i4(len(V))+fs(V)+fs(N)+i4(len(V))+fs(np.c_[smooth(V,Tr),one])+i4(len(V))+fs(np.c_[C,one])+i4(len(V))+fs(np.tile([0,0,.2,1],(len(V),1)))+i4(Tr.size)+Tr.astype('<i4').tobytes()
    if Jn is None:return o+i4(0)+i4(0)
    w=np.zeros(len(V),dtype=[('i','<i4',4),('w','<f4',4)]);w['i']=Jn;w['w']=Wt;o+=i4(len(V))+w.tobytes()+i4(len(binds))
    for b in binds:o+=fs(b[:3].ravel())
    return o
def load(n):
    b=open(f'{G}{n}/{n}.glb','rb').read();L=struct.unpack_from('<I',b,12)[0];j=json.loads(b[20:20+L]);B=b[28+L:]
    def acc(i):
        a=j['accessors'][i];v=j['bufferViews'][a['bufferView']];t=np.dtype(T[a['componentType']]);c=K[a['type']];o=v.get('byteOffset',0)+a.get('byteOffset',0)
        assert v.get('byteStride',t.itemsize*c)==t.itemsize*c;x=np.frombuffer(B,t,c*a['count'],o).reshape(-1,c)
        return x/np.iinfo(t).max if a.get('normalized') else x
    return j,acc
X=np.diag([-1.,1,1,1])
def trs(p,q,s):
    n=len(p);M=np.zeros((n,4,4));M[:,:3,:3]=Ro.from_quat(q).as_matrix()*s[:,None,:];M[:,:3,3]=p;M[:,3,3]=1;return M
def conv(n):
    j,acc=load(n);nd=j['nodes'];par={c:i for i,x in enumerate(nd) for c in x.get('children',[])};sk=j['skins'][0];jn=sk['joints'];names=[nd[k]['name'] for k in jn]
    order=[];seen=set()
    def add(k):
        if k in seen:return
        if k in par:add(par[k])
        seen.add(k);order.append(k)
    for k in jn:add(k)
    sp,wind,amp=FEEL[n];mir=lambda p:p*[-1,1,1];mq=lambda q:q*[1,-1,-1,1]
    rest={k:(mir(np.array(nd[k].get('translation',[0,0,0]),float)),mq(np.array(nd[k].get('rotation',[0,0,0,1]),float)),np.array(nd[k].get('scale',[1,1,1]),float)) for k in order}
    ib=acc(sk['inverseBindMatrices']).reshape(-1,4,4).transpose(0,2,1).astype(float);ib=np.array([X@m@X for m in ib])
    # mesh: the body, and what hangs on bones of its own
    P=dict(V=[],N=[],C=[],T=[],J=[],W=[]);nv=0;props={}
    for x in nd:
        if 'mesh' not in x:continue
        Q=dict(V=[],N=[],C=[],T=[],J=[],W=[]);m=0
        for p in j['meshes'][x['mesh']]['primitives']:
            a=p['attributes'];mat=j['materials'][p['material']];nm=mat['name'].split('.')[0];lin=np.array(mat['pbrMetallicRoughness'].get('baseColorFactor',[1,1,1,1])[:3]);c=lin
            if nm in COL.get(n,{}):h=np.array(hexc(COL[n][nm]));c=np.where(h<.04045,h/12.92,((h+.055)/1.055)**2.4)
            v=acc(a['POSITION'])*[-1,1,1];Q['V'].append(v);Q['N'].append(acc(a['NORMAL'])*[-1,1,1]);Q['C'].append(np.tile(c,(len(v),1)));Q['T'].append(acc(p['indices']).reshape(-1,3).astype(int)[:,::-1]+m);Q['J'].append(acc(a['JOINTS_0']).astype(int));Q['W'].append(acc(a['WEIGHTS_0']).astype(float));m+=len(v)
        Q={k:np.concatenate(v) for k,v in Q.items()};main=np.bincount(Q['J'][np.arange(m),Q['W'].argmax(1)]).argmax();isb=x['name']==n
        if not isb:
            v=Q['V'];c=(v.min(0)+v.max(0))/2;props[x['name']]=(v-c)/np.ptp(v,axis=0).max(),Q['N'],Q['C'],Q['T']
        if 1:
            Q['T']=Q['T']+nv
            for k in P:P[k].append(Q[k])
            nv+=m
    P={k:np.concatenate(v) for k,v in P.items()}
    ids=np.random.default_rng(1).permutation(nv)[:900];ids=np.unique(np.r_[ids,[ (P['V'][:,a]*s).argmax() for a in range(3) for s in(1,-1)]])
    mv={x['anim']:x for x in json.load(open(f'{G}{n}/moves.json'))['moves']};rng=np.random.default_rng(sum(map(ord,n)));cl={};info={}
    own=[i for i,x in enumerate(names) if not x.startswith('Prop')]
    for a in j['animations']:
        nm=a['name'];ch={}
        for c in a['channels']:
            s=a['samplers'][c['sampler']];ch.setdefault(c['target']['node'],{})[c['target']['path']]=(acc(s['input'])[:,0],acc(s['output']).astype(float))
        n0=int(round(max(t[-1] for q in ch.values() for t,_ in q.values())*60));N=n0;src=np.arange(n0+1,dtype=float);hit=None
        if nm in mv and mv[nm]['hits']:hit=[h['from'] for h in mv[nm]['hits']][-1],max(h['to'] for h in mv[nm]['hits'])
        warp=lambda f:f
        if nm in ATK and n not in('CurlyTail','Necromouser') and hit:
            r=rng.uniform(.93,1.08);h0,h1=hit;w=max(4,h0*wind*r);q=max(2,h1-h0);rec=(n0-h1)/sp*rng.uniform(.94,1.06);xs=[0,h0,h1,n0];ys=[0,w,w+q,w+q+rec];N=int(round(ys[-1]));src=np.interp(np.arange(N+1),ys,xs);src[-1]=n0;warp=lambda f,xs=xs,ys=ys:float(np.interp(f,xs,ys))
        tm=src/60;loc={}
        for k in order:
            p0,q0,s0=rest[k];c=ch.get(k,{});p=np.tile(p0,(N+1,1));q=np.tile(q0,(N+1,1));s=np.tile(s0,(N+1,1))
            if 'translation' in c:t,o=c['translation'];p=np.stack([np.interp(tm,t,o[:,i]) for i in range(3)],1)*[-1,1,1]
            if 'scale' in c:t,o=c['scale'];s=np.stack([np.interp(tm,t,o[:,i]) for i in range(3)],1)
            if 'rotation' in c:
                t,o=c['rotation'];o=mq(o.copy());o[1:]*=np.cumprod(np.where((o[1:]*o[:-1]).sum(1)<0,-1,1))[:,None];q=np.stack([np.interp(tm,t,o[:,i]) for i in range(4)],1);q/=np.linalg.norm(q,axis=1,keepdims=True)
            loc[k]=[p,q,s]
        if amp!=1 and nm in ATK:
            for k in order:
                b=nd[k]['name']
                if b.startswith('Prop') or b in('Root','Rig'):continue
                p,q,s=loc[k];b0=Ro.from_quat(q[0]);v=(Ro.from_quat(q)*b0.inv()).as_rotvec();L=np.linalg.norm(v,axis=1,keepdims=True);lim=(1.15 if b in('Hips','Chest','Head') else 2.1);g=np.where(L*amp>lim,np.maximum(L,lim),L*amp);turn=np.ptp(L)>2.4
                if not turn:q=(Ro.from_rotvec(v/np.maximum(L,1e-9)*g)*b0).as_quat()
                if b=='Hips':
                    p=p[:1]+(p-p[:1])*(1+(amp-1)*1.6)
                    if hit:
                        h=warp(hit[0]);t=np.arange(N+1);u=np.exp(-((t-h*.62)/(h*.28+1))**2);z=np.exp(-((t-h-1.5)/3.2)**2);k2=(amp-1)*.42;s=s*np.stack([1+.5*k2*u-.35*k2*z,1-k2*u-.25*k2*z,1+.3*k2*u+k2*z],1)
                loc[k]=[p,q,s]
        W={}
        def world():
            for k in order:
                m=trs(*loc[k]);W[k]=W[par[k]]@m if k in par else m
        world()
        S=np.stack([W[k]@ib[i] for i,k in enumerate(jn)],1);hv=np.c_[P['V'][ids],np.ones(len(ids))];ok=np.isin(P['J'][ids][np.arange(len(ids)),P['W'][ids].argmax(1)],own)
        y=np.einsum('vw,fvwj,vj->fv',P['W'][ids],S[:,P['J'][ids],1,:],hv)[:,ok];low=y.min(1);air=nm in('Launched','LedgeHang','Jump','Fall','Roll') or 'Air' in nm
        up=np.where(low<-.01,-low-.01,0)
        if nm in('NeutralAir','ForwardAir','BackAir','UpAir','DownAir','Launched','LedgeHang'):up*=0
        root=[k for k in order if nd[k]['name']=='Root'][0];loc[root][0]=loc[root][0]+np.stack([0*up,up,0*up],1);world()
        pos=lambda b:W[[k for k in order if nd[k]['name']==b][0]][:,:3,3]
        tip={}
        for i,b in enumerate(names):       # the far end of what a bone carries
            q=(P['J'][:,:]==i)&(P['W']>.5);v=P['V'][q.any(1)]
            if len(v):
                o=np.linalg.inv(ib[i])[:3,3];d=np.linalg.norm(v-o,axis=1);f=v[d>=np.quantile(d,.93)].mean(0) if b in('Sword','Axe','Staff','HandL','HandR','FootL','FootR','Tail') else v.mean(0);tip[b]=(W[jn[i]]@ib[i]@np.r_[f,1])[:,:3]
            else:tip[b]=pos(b)
        cl[nm]=(N,int(nm in LOOP),{k:loc[k] for k in order},np.stack([np.stack([t[:,2],t[:,1]],-1) for t in [pos('Hips'),tip['Chest'],tip['Head'],tip['HandL'],tip['HandR'],pos('FootL'),pos('FootR'),pos('HandR'),tip.get('Sword',tip['HandR'])]],1))
        if nm in mv:info[nm]=[dict(h,f0=round(warp(h['from'])),f1=round(warp(h['to'])),at=[float(x) for x in np.mean([[tip[h['bone']][f,2],tip[h['bone']][f,1]] for f in range(round(warp(h['from'])),min(N,round(warp(h['to'])))+1)],0)],far=float(tip[h['bone']][round(warp(h['from'])):round(warp(h['to']))+1,2].max()),low=float(y.min())) for h in mv[nm]['hits']]+[N]
    # clips
    cb=i4(len(cl))
    for nm,(N,lp,L,pt) in cl.items():cb+=st(nm)+i4(N)+bytes([lp])+i4(pt.shape[0]*pt.shape[1])+fs(pt)
    open(f'{OUT}Clips/{n}.clips','wb').write(cb)
    idx={k:i+1 for i,k in enumerate(order)};fb=i4(len(order)+1)+st(n)+i4(-1)+fs([0,0,0])+fs([0,0,0,1])+fs([1,1,1])
    for k in order:p,q,s=rest[k];b=nd[k]['name'];fb+=st(MAP.get(b,b))+i4(idx[par[k]] if k in par else 0)+fs(p)+fs(q)+fs(s)
    fb+=i4(0,len(jn))+i4(*[idx[k] for k in jn])+meshbytes(n,P['V'],P['N'],P['C'],P['T'],P['J'],P['W']/P['W'].sum(1,keepdims=True),ib)+i4(len(cl))
    for nm,(N,lp,L,pt) in cl.items():
        fb+=st(nm)+i4(N,len(order))
        for k in order:
            p,q,s=L[k];q=q.copy();q[1:]*=np.cumprod(np.where((q[1:]*q[:-1]).sum(1)<0,-1,1))[:,None];p=F1(p);q=F1(np.round(q*32767));s=F1(s);fb+=i4(idx[k])+i4(p.size)+fs(p)+i4(q.size)+q.astype('<i2').tobytes()+i4(s.size)+fs(s)
    open(f'{OUT}Figures/{n}.fig','wb').write(fb)
    for k,(V,Nn,C,Tr) in props.items():open(f'{OUT}Props/{k}.msh','wb').write(meshbytes(k,V,Nn,C,Tr,None,None,None))
    json.dump(info,open(f'info_{n}.json','w'));v=P['V'][np.isin(P['J'][np.arange(nv),P['W'].argmax(1)],own)];z=json.load(open('size.json')) if os.path.exists('size.json') else {};z[n]=[float(x) for x in np.ptp(v,axis=0)];json.dump(z,open('size.json','w'));print(n,nv,len(P['T']),len(fb)//1000,'KB size',np.ptp(v,axis=0).round(2),[ (k,cl[k][0]) for k in('Jab1','ForwardSmash','SpecialSide')],flush=True)
if __name__=='__main__':
    for n in sys.argv[1:] or ORDER:conv(n)
