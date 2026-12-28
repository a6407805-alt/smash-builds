"""Reads Wilbur out of the Risk of Rain 2 mod (src/WilburMod) and saves his parts, posed, as wilbur_parts.npz.
Run: python3 extract_parts.py <path to src/WilburMod>"""
import sys, os, numpy as np
sys.path.insert(0, os.path.join(sys.argv[1], 'model'))
import preview_wilbur as p
repl = p.load_bin(os.path.join(sys.argv[1], 'wilbur_model.bin'))
removed = {r for e in repl.values() for r in e[1]}
BONE = {'': 'body', 'HeadPivot': 'head', 'Eyes': 'eyes', 'Lids': 'lids', 'Brows': 'brows', 'EarL': 'ear_L', 'EarR': 'ear_R',
        'Pig_Tail': 'tail', 'LegFL': 'leg_FL', 'LegFR': 'leg_FR', 'LegBL': 'leg_BL', 'LegBR': 'leg_BR'}
out, names = {}, []
for q in p.parts:
    if q['name'] in removed or q['name'].startswith('Spark'): continue
    if q['name'] in repl:
        f, _, V, I = repl[q['name']]
        T = p.piv[q['parent']] @ (p.M(q['pos'], q['euler']) if f == 1 else np.eye(4))
    else:
        V, I = p.PRIM[q['type']]
        T = p.piv[q['parent']] @ p.M(q['pos'], q['euler'], q['scale'])
    W = (np.c_[V, np.ones(len(V))] @ T.T)[:, :3]
    # make every triangle face outward from the part's centre for the primitive shapes
    if q['name'] not in repl:
        a, b, c = W[I[:, 0]], W[I[:, 1]], W[I[:, 2]]
        bad = (np.cross(b - a, c - a) * ((a + b + c) / 3 - W.mean(0))).sum(1) < 0
        I = I.copy(); I[bad] = I[bad][:, [0, 2, 1]]
    bone = BONE[q['parent']]
    if q['name'] == 'MouthOpen': bone = 'mouth'
    if q['name'] == 'Pig_Jowls': bone = 'jowls'
    k = len(names); names.append(f"{q['name']}|{bone}|{q['mat']}")
    out[f'v{k}'] = W.astype('f4'); out[f'f{k}'] = I.astype('i4')
pn = [k for k in p.piv]
np.savez_compressed(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'wilbur_parts.npz'), names=names,
    pivots=np.array([p.piv[k][:3, 3] for k in pn]), pivot_names=np.array([BONE[k] for k in pn]),
    mats=np.array(list(p.mats)), colors=np.array(list(p.mats.values())), **out)
print(len(names), sum(len(v) for k, v in out.items() if k[0] == 'f'), 'tris', list(p.mats))
