import bpy,math,sys
from mathutils import Vector as V, Matrix as M
F="/home/claude/a6407805-alt/ironfauna/Assets/Resources/ClamshellMeshes/"
bpy.ops.wm.read_factory_settings(use_empty=True)
col=bpy.context.scene.collection
src={}
def load(n):
    if n in src: return src[n]
    old=set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=F+n+".fbx")
    new=[o for o in bpy.data.objects if o not in old]
    o=[o for o in new if o.type=='MESH'][0]
    me=o.data.copy(); me.transform(o.matrix_world)
    me["roles"]=",".join(m.name.split('.')[0] for m in o.data.materials)
    for q in new: bpy.data.objects.remove(q)
    src[n]=me; return me
def hexc(h): 
    c=[int(h[i:i+2],16)/255 for i in(0,2,4)]
    return [x/12.92 if x<.04045 else ((x+.055)/1.055)**2.4 for x in c]+[1]
mc={}
def mat(h,metal=.35,rough=.42,em=0):
    k=(h,metal,rough,em)
    if k in mc: return mc[k]
    m=bpy.data.materials.new(str(k)); m.use_nodes=True; b=m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value=hexc(h); b.inputs["Metallic"].default_value=metal; b.inputs["Roughness"].default_value=rough
    if em: b.inputs["Emission Color"].default_value=hexc(h); b.inputs["Emission Strength"].default_value=em
    mc[k]=m; return m
def role(r,shell,skel):
    r=r.lower()
    if 'panel' in r: return mat('F0ECE1',.1)
    if 'hazard' in r: return mat('E6B800',.2)
    if 'dark' in r: return mat('23272D',.7,.5)
    if 'frame' in r: return mat('5A616B',.85,.4)
    if 'glow' in r: return mat('24E5FF',0,.5,4)
    if 'core' in r: return mat('FF7A1A',0,.5,1.5)
    if 'copper' in r: return mat('C86D3B',.9,.35)
    return mat(shell)
def put(me,mx,shell,skel=False):
    c=me.copy(); c.transform(mx); 
    if mx.determinant()<0: c.flip_normals()
    ix=[p.material_index for p in c.polygons]; c.materials.clear()
    for r in me["roles"].split(','): c.materials.append(role(r,shell,skel))
    c.polygons.foreach_set("material_index",ix)
    o=bpy.data.objects.new("p",c); col.objects.link(o); o.matrix_world=ROOT; return o
def bb(me):
    a=[v.co for v in me.vertices]; return V([min(p[i] for p in a) for i in range(3)]),V([max(p[i] for p in a) for i in range(3)])
def rot(a,b,out):       # local Z along bone, local -Y toward out
    z=(b-a).normalized(); y=-(out-z*out.dot(z)).normalized(); x=y.cross(z)
    return M((x,y,z)).transposed().to_4x4()
FR=V((0,-1,0)); UP=V((0,0,1)); ST='5A616B'
W={'L':(.88,.85,.9,.9,.43,.86,.27),'M':(1,1,1,1,.48,.95,.3),'H':(1.14,1.15,1.12,1.12,.55,1.07,.38)}
NM={'L':'Light','M':'Medium','H':'Heavy'}
D=dict(Thigh=(.52,.22,.09),Calf=(.42,.22,.09),Body=(1,.3,.17),Head=(.448,.12,.12),Shoulder=(.44,.18,.08),UpperArm=(.34,.15,.07),LowerArm=(.36,.16,.07),Hand=(.3,.12,.06))
def armor(slot,a,b,ca,cb,out,w,S,paint):
    d=b-a; L=d.length; ln=max(.12,L-ca-cb); c=a+d.normalized()*(ca+ln/2); R=rot(a,b,out)
    s=W[w] if w else (1,1,1); wd,dp,inn=D[slot][0]*s[0],D[slot][1]*s[1],D[slot][2]*s[2]
    for side in('Front','Back'):
        me=load(f"{slot}{side}_{S}"); lo,hi=bb(me); sz=hi-lo; sx=wd/sz.x; sz_=ln/sz.z; sy=min((sx+sz_)/2,dp*1.6/sz.y)
        T=M.Translation((0,-inn,0))@M.Diagonal((sx,sy,sz_,1))@M.Translation((-(lo.x+hi.x)/2,-hi.y,-(lo.z+hi.z)/2))
        if side=='Back': T=M.Rotation(math.pi,4,'Z')@T
        put(me,M.Translation(c)@R@T,paint[side=='Back'])
def bone(n,a,b,L): put(load(n),M.Translation((a+b)/2)@rot(a,b,FR)@M.Diagonal((1,1,(b-a).length/L,1)),ST)
def hub(p,r): put(load('Skel_Joint'),M.Translation(p)@M.Scale(r,4),ST)
def mech(S,tw,lw,paint,x):
    global ROOT
    ROOT=M.Translation((x,0,0))@M.Rotation(math.radians(24),4,'Z')
    t,l=W[tw],W[lw]; hipH=.26+.94*2.3; waist=V((0,0,hipH+.3)); neck=waist+UP*1.5
    for s in(-1,1):
        o=V((s*t[4]*1.12,0,0)); ank=o+UP*.26+FR*(-.12*s); hip=V((s*t[4],0,hipH-.04)); d=ank-hip; h=d.length/2
        n=(FR-d*(FR.dot(d)/d.dot(d))).normalized(); knee=(hip+ank)/2+n*math.sqrt(max(0,1.15**2-h*h)); r=.15*l[3]
        hub(hip,r);hub(knee,r);hub(ank,r*.8)
        bone("Skel_Thigh_"+NM[lw],knee,hip,1.15);bone("Skel_Calf_"+NM[lw],ank,knee,1.15)
        armor('Thigh',knee,hip,r+.06,r+.06,FR,lw,S,paint);armor('Calf',ank,knee,r+.06,r+.06,FR,lw,S,paint)
        fp=V((ank.x,ank.y,0)); put(load("Skel_Foot_"+NM[lw]),M.Translation(fp)@M.Diagonal((l[0],1,1,1)),ST)
        for side,ln,y0,sg in(('Front',.48,-.20,1),('Back',.28,.16,-1)):
            me=load(f"Foot{side}_{S}");lo,hi=bb(me);k=ln/(hi.z-lo.z)
            # length Z -> front(-Y)/back, height -Y -> up
            R=M(((1,0,0),(0,0,-1),(0,-1,0))).to_4x4() if sg>0 else M(((-1,0,0),(0,0,1),(0,-1,0))).to_4x4()
            T=M.Diagonal((k*l[0],k,k,1))@M.Translation((-(lo.x+hi.x)/2,-hi.y,-lo.z))
            put(me,M.Translation(fp+V((0,y0,.06)))@R@T,paint[sg<0])
    put(load("Skel_TorsoHumanoid_"+NM[tw]),M.Translation(waist),ST); hub(waist,.165*t[3]);hub(neck,.1275)
    armor('Body',waist,neck,.24,.2,FR,tw,S,paint)
    put(load("Skel_Head"),M.Translation(neck)@M.Scale(.8,4),ST); armor('Head',neck,neck+UP*.576,.144,0,FR,None,S,paint)
    sy=neck.z-.3
    for s in(-1,1):
        a=V((s*t[6],0,sy)); sh=V((s*t[5],0,sy)); armor('Shoulder',a,sh,.2,.21,UP,tw,S,paint)
        e=sh+V((s*.2,.12 if s>0 else .02,-.64)).normalized()*.705; w=e+V((-s*.12,-.55,-.05 if s>0 else .22)).normalized()*.677; tip=w+V((-s*.04,-.3,.1)).normalized()*.35
        hub(sh,.15*t[3]);hub(e,.13*t[3]);hub(w,.11*t[3])
        bone("Skel_UpperArm_"+NM[tw],e,sh,(sh-e).length);bone("Skel_LowerArm_"+NM[tw],w,e,(e-w).length)
        o2=V((s*.25,-.2,.6)); put(load("Skel_Hand"),M.Translation(w)@rot(w,tip,o2),ST)
        armor('UpperArm',e,sh,.18,.2,FR,tw,S,paint);armor('LowerArm',w,e,.16,.18,o2,tw,S,paint);armor('Hand',w,tip,.15,0,o2,None,S,paint)
L=[("Set01_Ironclad",'M','M',('C8282E','6E1E26')),("Set02_Bastion",'H','H',('2F6FC8','1B3566')),("Set03_Overclock",'L','M',('E6B800','3A3F46')),("Set04_Ripjaw",'M','L',('6F7C94','39414F')),("Set05_Afterburn",'L','L',('5E7A3E','2F4426')),
("Set06_Voltaic",'M','M',('F5C02E','C86D3B')),("Set07_Salvo",'H','M',('39F542','2F4426')),("Set08_Goliath",'H','H',('DDE3E8','6F7F8C')),("Set09_Mantis",'L','L',('C9A15B','7A5A2E')),("Set10_Aegis",'M','H',('A638FF','2A2F38'))]
if __name__=="__main__":
    row=int(sys.argv[1]); 
    for i,m in enumerate(L[row*5:row*5+5]): mech(*m,(i-2)*2.75)
    me=bpy.data.meshes.new("g"); me.from_pydata([(-60,-20,0),(60,-20,0),(60,40,0),(-60,40,0)],[],[(0,1,2,3)]); me.materials.append(mat('2A303C',0,.6)); col.objects.link(bpy.data.objects.new("g",me))
    def sun(e,s,a,c=(1,1,1)):
        d=bpy.data.lights.new("s",'SUN'); d.energy=s; d.angle=a; d.color=c; o=bpy.data.objects.new("s",d); o.rotation_euler=[math.radians(q) for q in e]; col.objects.link(o)
    sun((50,0,35),4,.1); sun((60,0,-60),1.6,.6,(.7,.8,1)); sun((-60,0,20),3,.2,(1,.85,.7))
    w=bpy.data.worlds.new("w"); bpy.context.scene.world=w; w.use_nodes=True; w.node_tree.nodes["Background"].inputs[0].default_value=(.10,.13,.19,1); w.node_tree.nodes["Background"].inputs[1].default_value=1.6
    c=bpy.data.cameras.new("c"); c.lens=54; o=bpy.data.objects.new("c",c); o.location=(0,-26,3.35); o.rotation_euler=(math.radians(88),0,0); col.objects.link(o)
    s=bpy.context.scene; s.camera=o; s.render.engine='CYCLES'; s.cycles.samples=int(sys.argv[2]); s.cycles.use_denoising=True; s.cycles.max_bounces=3
    s.render.resolution_x=1600; s.render.resolution_y=560; s.view_settings.view_transform='AgX'; s.render.image_settings.file_format='JPEG'; s.render.filepath=f"/home/claude/fauna/row{row}.jpg"
    bpy.ops.render.render(write_still=True)
