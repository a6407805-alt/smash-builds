"""Builds Wilbur the fighter: skinned mesh, skeleton, animations, 8 skin palettes, wilbur.fbx / .glb / .blend.
Run: python3 build_wilbur_fighter.py   (needs: pip install bpy numpy pillow)"""
import bpy, os, sys, math, colorsys, numpy as np
from mathutils import Vector, Euler
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE); OUT = os.path.dirname(HERE)
from clips import C
D = np.load(os.path.join(HERE, 'wilbur_parts.npz'))
mats = list(D['mats']); base = dict(zip(mats, D['colors'].tolist()))
u2b = lambda v: np.stack([-v[..., 0], -v[..., 2], v[..., 1]], -1)     # Unity (x right, y up, z fwd) -> Blender facing -Y
# ---------- skins: 4x4 swatches, one per material, so a skin is only a texture swap
def skin(main, belly, snout, ear, hoof=(.3,.18,.14), blush=None, lid=None, brow=(.42,.22,.2)):
    s = dict(base); s.update(pink=main, belly=belly, snout=snout, earInner=ear, hoof=hoof, blush=blush or ear, brow=brow,
        lid=lid or tuple(c*.88 for c in main), snoutShine=tuple(min(1, c+.25) for c in snout)); return s
SK = {'1_Classic': base,
 '2_ChocolateTruffle': skin((.42,.26,.2),(.66,.46,.36),(.72,.42,.38),(.6,.32,.3),(.14,.09,.08),brow=(.15,.08,.07)),
 '3_GoldenPiggyBank': skin((1,.78,.2),(1,.9,.5),(.95,.6,.12),(.88,.5,.1),(.5,.3,.08),brow=(.5,.28,.05)),
 '4_Mudbath': skin((.93,.62,.66),(.45,.3,.2),(.8,.42,.46),(.5,.32,.22),(.25,.16,.1)),
 '5_BlueberryPie': skin((.45,.5,.88),(.72,.77,1),(.33,.32,.72),(.62,.4,.85),(.16,.14,.32),brow=(.15,.14,.36)),
 '6_SourGas': skin((.6,.83,.38),(.83,.95,.62),(.4,.62,.24),(.36,.55,.25),(.18,.24,.1),brow=(.2,.32,.1)),
 '7_BlackTie': skin((.2,.2,.24),(.95,.95,.95),(.85,.5,.56),(.85,.5,.56),(.93,.93,.93),brow=(.9,.9,.9)),
 '8_GhostPepper': skin((.86,.2,.16),(1,.62,.3),(.62,.1,.12),(1,.5,.15),(.12,.07,.07),brow=(.2,.04,.04))}
os.makedirs(OUT+'/skins', exist_ok=True); os.makedirs(OUT+'/model', exist_ok=True)
for n, s in SK.items():
    a = np.zeros((64, 64, 3), 'u1')
    for i, m in enumerate(mats): a[(i//4)*16:(i//4)*16+16, (i%4)*16:(i%4)*16+16] = np.clip(np.array(s[m])*255+.5, 0, 255)
    Image.fromarray(a).save(f'{OUT}/skins/wilbur_{n}.png')
# ---------- skeleton
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; sc.render.fps = 60
piv = {str(n): D['pivots'][i] for i, n in enumerate(D['pivot_names'])}
J = {'root': ((0,0,0), None), 'hips': ((0,.6,0), 'root'), 'body': ((0,.6,0), 'hips'), 'head': (piv['head'], 'body'),
     'mouth': ((0,.61,.80), 'head'), 'jowls': ((0,.72,.68), 'head'), 'eyes': (piv['eyes'], 'head'), 'lids': (piv['lids'], 'head'),
     'brows': (piv['brows'], 'head'), 'ear_L': (piv['ear_L'], 'head'), 'ear_R': (piv['ear_R'], 'head'), 'tail': (piv['tail'], 'body'),
     **{k: (piv[k], 'hips') for k in ('leg_FL', 'leg_FR', 'leg_BL', 'leg_BR')}}
arm = bpy.data.objects.new('Wilbur', bpy.data.armatures.new('WilburRig')); sc.collection.objects.link(arm)
bpy.context.view_layer.objects.active = arm; bpy.ops.object.mode_set(mode='EDIT')
for n, (p, par) in J.items():
    b = arm.data.edit_bones.new(n); b.head = Vector(u2b(np.array(p, float))); b.tail = b.head + Vector((0, 0, .15)); b.roll = 0
    if par: b.parent = arm.data.edit_bones[par]
bpy.ops.object.mode_set(mode='OBJECT')
# ---------- mesh
mat = bpy.data.materials.new('Wilbur'); mat.use_nodes = True; nt = mat.node_tree; bs = nt.nodes['Principled BSDF']
tx = nt.nodes.new('ShaderNodeTexImage'); tx.image = bpy.data.images.load(f'{OUT}/skins/wilbur_1_Classic.png'); tx.interpolation = 'Closest'
nt.links.new(tx.outputs['Color'], bs.inputs['Base Color']); bs.inputs['Roughness'].default_value = .55
obs = []
for k, s in enumerate(D['names']):
    name, bone, m = str(s).split('|'); v = u2b(D[f'v{k}']); f = D[f'f{k}'][:, ::-1]
    if name == 'MouthOpen': v = v + np.array([0, .09, .01])            # tucked inside the snout until an animation opens it
    me = bpy.data.meshes.new(name); me.from_pydata(v.tolist(), [], f.tolist()); me.validate(); i = mats.index(m)
    uv = me.uv_layers.new(name='UVMap'); uv.data.foreach_set('uv', np.tile([(i%4+.5)/4, 1-(i//4+.5)/4], len(me.loops)))
    me.materials.append(mat); o = bpy.data.objects.new(name, me); sc.collection.objects.link(o)
    o.vertex_groups.new(name=bone).add(range(len(v)), 1, 'REPLACE'); bpy.context.view_layer.objects.active = o
    w = o.modifiers.new('w', 'WELD'); w.merge_threshold = 1e-5
    d = o.modifiers.new('d', 'DECIMATE'); d.ratio = .6 if len(f) > 1500 else (.35 if len(f) > 1000 else .8)
    bpy.ops.object.modifier_apply(modifier='w'); bpy.ops.object.modifier_apply(modifier='d')
    obs.append(o)
bpy.ops.object.select_all(action='DESELECT')
for o in obs: o.select_set(True)
bpy.context.view_layer.objects.active = obs[0]; bpy.ops.object.join(); mesh = obs[0]; mesh.name = mesh.data.name = 'WilburMesh'
mesh.data.polygons.foreach_set('use_smooth', [True]*len(mesh.data.polygons))
mesh.data.validate(); mesh.parent = arm; mesh.modifiers.new('rig', 'ARMATURE').object = arm
print('TRIS', sum(len(p.vertices)-2 for p in mesh.data.polygons), 'VERTS', len(mesh.data.vertices))
# ---------- animations
for pb in arm.pose.bones: pb.rotation_mode = 'XYZ'
arm.animation_data_create()
for clip, (n, loop, keys) in C.items():
    assert min(keys) == 0 and max(keys) == n, clip
    assert not loop or all(np.allclose(np.array(sum([list(np.atleast_1d(q)) for q in keys[0].get(b, (0,0,0))], []))[:3] % 360, np.array(keys[n].get(b, (0,0,0))[:3]) % 360) for b in J), clip
    act = bpy.data.actions.new(clip); act.use_fake_user = True; arm.animation_data.action = act
    used = {b for p in keys.values() for b in p}
    for fr, pose in sorted(keys.items()):
        assert set(pose) <= set(J), (clip, set(pose) - set(J))
        for b in J:                                                    # every bone keyed, so clips never leak into each other
            if b not in used and fr not in (0, n): continue
            t = tuple(pose.get(b, ())); r = t[:3] or (0,0,0); l = t[3:6] or (0,0,0); s = t[6] if len(t) > 6 else 1
            pb = arm.pose.bones[b]; pb.rotation_euler = [math.radians(x) for x in r]; pb.location = l
            pb.scale = s if isinstance(s, tuple) else (s, s, s)
            for dp in ('rotation_euler', 'location', 'scale'): pb.keyframe_insert(dp, frame=fr)
    fcs = act.layers[0].strips[0].channelbags[0].fcurves
    for fc in fcs:
        for kp in fc.keyframe_points: kp.handle_left_type = kp.handle_right_type = 'AUTO_CLAMPED'
        fc.update()
    act.use_cyclic = bool(loop); act.use_frame_range = True; act.frame_start = 0; act.frame_end = n
arm.animation_data.action = bpy.data.actions['Idle']; sc.frame_start = 0; sc.frame_end = 60; sc.frame_set(0)
bpy.ops.wm.save_as_mainfile(filepath=OUT+'/model/wilbur.blend', compress=True)
bpy.ops.export_scene.fbx(filepath=OUT+'/model/wilbur.fbx', object_types={'ARMATURE', 'MESH'}, add_leaf_bones=False, apply_scale_options='FBX_SCALE_ALL',
    bake_anim=True, bake_anim_use_all_actions=True, bake_anim_use_nla_strips=False, bake_anim_simplify_factor=.1, mesh_smooth_type='FACE', path_mode='COPY', embed_textures=True)
bpy.ops.export_scene.gltf(filepath=OUT+'/model/wilbur.glb', export_format='GLB', export_animation_mode='ACTIONS')
print('CLIPS', len(C))
