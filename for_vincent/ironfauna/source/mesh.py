"""10 IronFauna mechs -> skinned toon meshes (Unity axes), one rigid bone per part"""
import sys; sys.argv=[sys.argv[0]]
exec(open('line.py').read().split("L=[(")[0])
import numpy as np
src_l=("L=[("+open('line.py').read().split("L=[(")[1]).split('if __name__')[0]; exec(src_l)
ARM=1.12; HAND=1.3; HEAD=1.12
SC={'Set01':.42,'Set02':.45,'Set03':.415,'Set04':.415,'Set05':.40,'Set06':.42,'Set07':.44,'Set08':.475,'Set09':.40,'Set10':.435}
dec={}
def dload(n,ratio):
    if n in dec: return dec[n]
    me=load(n); r=me["roles"]; o=bpy.data.objects.new("d",me.copy()); col.objects.link(o)
    m=o.modifiers.new("d",'DECIMATE'); m.ratio=1; m.use_collapse_triangulate=True
    dg=bpy.context.evaluated_depsgraph_get(); e=bpy.data.meshes.new_from_object(o.evaluated_get(dg)); bpy.data.objects.remove(o)
    V=np.array([v.co for v in e.vertices]); e.calc_loop_triangles(); T=np.array([t.vertices for t in e.loop_triangles]); mi=np.array([t.material_index for t in e.loop_triangles])
    dec[n]=(V,T,mi,r.split(',')); return dec[n]
def h2(h): return np.array(hexc(h)[:3])
def look(r,shell):
    r=r.lower()     # colour, emissive, spec, ink-free/keep
    if 'panel' in r: return h2('F0ECE1'),0,.3
    if 'hazard' in r: return h2('F2C200'),0,.3
    if 'dark' in r: return h2('2B3038'),0,.3
    if 'frame' in r: return h2('6A727E'),0,.5
    if 'glow' in r: return h2('3FEAFF'),.8,0
    if 'core' in r: return h2('FF8A2A'),.6,0
    if 'copper' in r: return h2('D07A45'),0,.5
    return h2(shell),0,.5
parts=[]; cur=None
from mathutils.bvhtree import BVHTree
rng=np.random.default_rng(3); DIR=rng.normal(size=(20,3)); DIR/=np.linalg.norm(DIR,axis=1,keepdims=True)
def slim(ps,budget):
    """ps: parts of one bone -> list of (verts,tris,look index), looks"""
    P=[];T=[];Q=[];looks=[];n=0
    for _,W_,T_,mi,R,shell in ps:
        P.append(W_);T.append(T_+n);n+=len(W_);Q+= [(R[i],shell) for i in mi]
    P=np.concatenate(P);T=np.concatenate(T); looks=sorted(set(Q)); li=np.array([looks.index(q) for q in Q])
    # loose pieces: drop the tiny ones
    par=np.arange(len(P))
    from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import connected_components
    e=np.concatenate([T[:,[0,1]],T[:,[1,2]]]); _,lab=connected_components(coo_matrix((np.ones(len(e)),(e[:,0],e[:,1])),shape=(len(P),)*2),directed=False)
    size=np.zeros((lab.max()+1,)); mn=np.full((lab.max()+1,3),1e9);mx=-mn
    for k in range(3): np.minimum.at(mn[:,k],lab,P[:,k]);np.maximum.at(mx[:,k],lab,P[:,k])
    ext=np.sort(mx-mn,1); keep=(ext[:,1]>.055)[lab[T[:,0]]]|np.array(['glow' in looks[i][0].lower() for i in li]); T,li=T[keep],li[keep]
    bv=BVHTree.FromPolygons([tuple(p) for p in P],[tuple(map(int,t)) for t in T]); c=P[T].mean(1); fn=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); L_=np.linalg.norm(fn,axis=1); good=L_>1e-9
    vis=np.zeros(len(T),bool)
    for i in np.flatnonzero(good):
        nn=fn[i]/L_[i]
        for d in DIR:
            q=d@nn
            if abs(q)<.15: continue
            if q<0: d=-d
            o=c[i]+nn*.002
            if bv.ray_cast(V(o),V(d),3)[0] is None: vis[i]=True;break
    T,li=T[vis],li[vis]
    me=bpy.data.meshes.new('b'); me.from_pydata([tuple(p) for p in P],[],[tuple(map(int,t)) for t in T]); [me.materials.append(mat('%06x'%(i+1))) for i in range(len(looks))]; me.polygons.foreach_set('material_index',li.astype(np.int32))
    o=bpy.data.objects.new('b',me); col.objects.link(o)
    w=o.modifiers.new('w','WELD'); w.merge_threshold=.016
    z=o.modifiers.new('z','DECIMATE'); z.decimate_type='DISSOLVE'; z.angle_limit=math.radians(9); z.delimit={'MATERIAL'}
    tr=o.modifiers.new('t','TRIANGULATE')
    d=o.modifiers.new('d','DECIMATE'); o.modifiers.remove(d); ev=o.evaluated_get(bpy.context.evaluated_depsgraph_get()); cnt=len(ev.data.polygons); d=o.modifiers.new('d','DECIMATE'); d.ratio=min(1,budget/max(1,cnt)); d.use_collapse_triangulate=True
    e=bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); bpy.data.objects.remove(o); e.calc_loop_triangles()
    print(ps[0][0],cnt,end=' '); return np.array([v.co for v in e.vertices]),np.array([t.vertices for t in e.loop_triangles]),np.array([t.material_index for t in e.loop_triangles]),looks
BUD=dict(hips=1500,spine=6500,head=2600,thigh=1500,calf=1400,foot=1000,uarm=1200,fore=1200,hand=1500)
def put(me_name,mx,shell,ratio=1):
    V,T,mi,R=dload(me_name,1); m=np.array(mx); W=V@m[:3,:3].T+m[:3,3]
    if np.linalg.det(m[:3,:3])<0: T=T[:,::-1]
    parts.append((cur,W,T,mi,R,shell))
def armor(slot,a,b,ca,cb,out,w,S,paint):
    d=b-a; L_=d.length; ln=max(.12,L_-ca-cb); c=a+d.normalized()*(ca+ln/2); R=rot(a,b,out)
    s=W[w] if w else (1,1,1); wd,dp,inn=D[slot][0]*s[0],D[slot][1]*s[1],D[slot][2]*s[2]
    if slot=='Hand': wd*=HAND;dp*=.85;inn*=.95
    if slot=='Head': wd*=HEAD;dp*=HEAD;inn*=HEAD
    for side in('Front','Back'):
        n=f"{slot}{side}_{S}"; V,T,mi,Rr=dload(n,.30); lo,hi=V.min(0),V.max(0); sz=hi-lo; sx=wd/sz[0]; s2=ln/sz[2]; sy=min((sx+s2)/2,dp*1.6/sz[1])
        X=M.Translation((0,-inn,0))@M.Diagonal((sx,sy,s2,1))@M.Translation((-(lo[0]+hi[0])/2,-hi[1],-(lo[2]+hi[2])/2))
        if side=='Back': X=M.Rotation(math.pi,4,'Z')@X
        put(n,M.Translation(c)@R@X,paint[side=='Back'],.30)
def bone(n,a,b,L_): put(n,M.Translation((a+b)/2)@rot(a,b,FR)@M.Diagonal((1,1,(b-a).length/L_,1)),ST,.09)
def hub(p,r): put("Skel_Joint",M.Translation(p)@M.Scale(r,4),ST,.16)
def build(S,tw,lw,paint):
    global cur,parts
    parts=[]; K=SC[S[:5]]; t,l=W[tw],W[lw]; hipY=.26+2.3; J={}
    waist=V((0,0,hipY+.3)); neck=waist+UP*1.5; sy=neck.z-.3
    J['hips']=V((0,0,hipY)); J['spine']=waist; J['head']=neck
    cur='hips'; V0,T0,m0,R0=dload("Skel_TorsoHumanoid_"+NM[tw],.09); up=V0[T0].mean(1)[:,2]>-.015
    for nm,q in(('hips',~up),('spine',up)): parts.append((nm,V0+np.array(waist),T0[q],m0[q],R0,ST))
    cur='spine'; hub(waist,.165*t[3]); armor('Body',waist,neck,.24,.2,FR,tw,S,paint)
    cur='head'; hub(neck,.1275); put("Skel_Head",M.Translation(neck)@M.Scale(.8*HEAD,4),ST,.09); armor('Head',neck,neck+UP*.576*HEAD,.144*HEAD,0,FR,None,S,paint)
    for s,q in((1,'l'),(-1,'r')):          # facing -Y, the mech's left is +X in Blender
        hip=V((s*t[4],0,hipY)); knee=hip-UP*1.15; ank=knee-UP*1.15; r=.15*l[3]
        J['thigh.'+q],J['calf.'+q],J['foot.'+q]=hip,knee,ank
        cur='thigh.'+q; hub(hip,r); hub(knee,r); bone("Skel_Thigh_"+NM[lw],knee,hip,1.15); armor('Thigh',knee,hip,r+.06,r+.06,FR,lw,S,paint)
        cur='calf.'+q; bone("Skel_Calf_"+NM[lw],ank,knee,1.15); armor('Calf',ank,knee,r+.06,r+.06,FR,lw,S,paint)
        cur='foot.'+q; hub(ank,r*.8); fp=V((ank.x,0,0)); put("Skel_Foot_"+NM[lw],M.Translation(fp)@M.Diagonal((l[0],1,1,1)),ST,.08)
        for side,ln,y0,sg in(('Front',.48,-.20,1),('Back',.28,.16,-1)):
            n=f"Foot{side}_{S}"; v,_,_,_=dload(n,.3); lo,hi=v.min(0),v.max(0); k=ln/(hi[2]-lo[2])
            R=M(((1,0,0),(0,0,-1),(0,-1,0))).to_4x4() if sg>0 else M(((-1,0,0),(0,0,1),(0,-1,0))).to_4x4()
            put(n,M.Translation(fp+V((0,y0,.06)))@R@M.Diagonal((k*l[0],k,k,1))@M.Translation((-(lo[0]+hi[0])/2,-hi[1],-lo[2])),paint[sg<0],.3)
        cur='spine'; a=V((s*t[6],0,sy)); sh=V((s*t[5],0,sy)); armor('Shoulder',a,sh,.2,.21,UP,tw,S,paint)
        e=sh-UP*.705*ARM; w=e-UP*.677*ARM; tip=w-UP*.35*HAND
        J['uarm.'+q],J['fore.'+q],J['hand.'+q]=sh,e,w
        cur='uarm.'+q; hub(sh,.15*t[3]); hub(e,.13*t[3]); bone("Skel_UpperArm_"+NM[tw],e,sh,.705); armor('UpperArm',e,sh,.18,.2,FR,tw,S,paint)
        cur='fore.'+q; bone("Skel_LowerArm_"+NM[tw],w,e,.677); armor('LowerArm',w,e,.16,.18,FR,tw,S,paint)
        cur='hand.'+q; hub(w,.11*t[3]); put("Skel_Hand",M.Translation(w)@rot(w,tip,FR)@M.Scale(HAND,4),ST,.12); armor('Hand',w,tip,.15,0,FR,None,S,paint)
    uni=lambda p:np.array([-p[0],p[2],-p[1]])*K
    names=list(J); vs,ts,ns,sm,cs,inf,bi=[],[],[],[],[],[],[]; n0=0
    for b in names:
        P,T,mi,lk=slim([p for p in parts if p[0]==b],BUD[b.split('.')[0]])
        if not len(T): continue
        P=np.stack([-P[:,0],P[:,2],-P[:,1]],1)*K; T=T[:,::-1]
        fn=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); ok=np.linalg.norm(fn,axis=1)>1e-10; T,fn,mi=T[ok],fn[ok],mi[ok]
        key=np.round(P*1000).astype(int); _,inv=np.unique(key,axis=0,return_inverse=True); inv=inv.ravel()
        sn=np.zeros((inv.max()+1,3)); [np.add.at(sn,inv[T[:,k]],fn) for k in range(3)]; sn/=np.maximum(np.linalg.norm(sn,axis=1,keepdims=True),1e-12)
        fu=fn/np.linalg.norm(fn,axis=1,keepdims=True)
        # corners: smooth across edges under ~40 degrees, split otherwise
        adj={}; 
        for i,t3 in enumerate(T):
            for k in range(3): adj.setdefault(inv[t3[k]],[]).append(i)
        uniq={}; tri=np.zeros_like(T)
        for i,t3 in enumerate(T):
            for k in range(3):
                g=adj[inv[t3[k]]]; nn=fn[[j for j in g if fu[j]@fu[i]>.64]].sum(0); nn/=np.linalg.norm(nn)
                kk=(inv[t3[k]],mi[i],*np.round(nn*4).astype(int))
                if kk not in uniq:
                    uniq[kk]=len(vs); vs.append(P[t3[k]]); ns.append(nn); sm.append(sn[inv[t3[k]]]); c,e,sp=look(*lk[mi[i]]); cs.append(c); inf.append([0,e,sp,1]); bi.append(names.index(b))
                tri[i,k]=uniq[kk]
        ts.append(tri)
    jp=np.array([uni(J[n]) for n in names])
    np.savez(f'm/{S}.npz',V=np.array(vs),T=np.concatenate(ts),N=np.array(ns),S=np.array(sm),C=np.array(cs),I=np.array(inf),B=np.array(bi),names=names,J=jp,K=K)
    print('@@',S,len(vs),sum(map(len,ts)),'top',np.array(vs)[:,1].max().round(2),flush=True)
for S,tw,lw,p in L: build(S,tw,lw,p)
