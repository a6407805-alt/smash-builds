import moves
fx={'Punch','Slam','Kick','Blast','Fire','Stone'}
f=lambda v:('%g'%v)+'f'
def hit(h,o):
    f0,f1,b,r,d,ang,bkb,kbg,x,i=h;bone=isinstance(b,int)
    s=f"f0 = {f0}, f1 = {f1}, id = {i}, "+(f"a = {b}, b = {b}, " if bone else f"ox = {f(b[0])}, oy = {f(b[1])}, ")+f"r = {f(r)}, dmg = {f(d)}, ang = {f(ang)}, bkb = {f(bkb)}, kbg = {f(kbg)}, fx = Fx.{x}"
    if ang==270:s+=", meteor = true"
    if o.get('stun'):s+=f", stun = {o['stun']}"
    if o.get('shield'):s+=f", shield = {f(o['shield'])}"
    if d<3:s+=", lag = 0.35f"
    return "new Hit { "+s+" }"
o=["// made by for_vincent/ironfauna/gen.py: the 60 special moves of Iron Fauna","using System.Collections.Generic;","","namespace SMASH;","","public static partial class FaunaDex","{","\tpublic static readonly FaunaMove[] All = new FaunaMove["+str(len(moves.M))+"]","\t{"]
for m in moves.M.values():
    p=[f'id = "{m["id"]}"',f'name = "{m["name"]}"',f'style = "{m["style"]}"',f'slot = {m["slot"]}',f"kind = '{m['kind']}'",f"end = {m['end']}",f'desc = "{m["desc"]}"']
    if m.get('kind2')=='U':p.append('up = true')
    if m['kind']=='U':p.append('up = true')
    if m.get('reach')=='air':p.append('leap = true')
    rng=0
    if m['hits']:
        p.append("hits = new Hit[] { "+", ".join(hit(h,m) for h in m['hits'])+" }");h=m['hits'][0]
        rng=9+max(0,sum(max(0,min(b,h[1])-a+1)*v for a,b,v,_ in m['vel']))
    if m['vel']:p.append("vel = new float[][] { "+", ".join("new float[] { %d, %d, %s, %s, %d }"%(a,b,f(v),f(y[1]) if isinstance(y,tuple) else f(y or 0),2 if isinstance(y,tuple) else (1 if y is not None else 0)) for a,b,v,y in m['vel'])+" }")
    if m['kind']=='G':
        rng=16;p.append("path = new float[][] { "+", ".join("new float[] { %s }"%", ".join(f(x) for x in q) for q in m['path'])+" }");p.append(f"rel = {m['rel']}")
        d,a,b,k,dr=m['hit'];p.append(f"last = new Hit {{ dmg = {f(d)}, ang = {f(a)}, bkb = {f(b)}, kbg = {f(k)}, fx = Fx.Slam, id = 85 }}, back = {str(dr<0).lower()}")
        if m['ticks']:p.append("ticks = new float[][] { "+", ".join("new float[] { %d, %s }"%(a,f(b)) for a,b in m['ticks'])+" }")
    if 'orbit' in m:p.append("orbit = new float[] { %s }"%", ".join(f(x) for x in m['orbit']))
    if 'armor' in m:p.append(f"armor0 = {m['armor'][0]}, armor1 = {m['armor'][1]}")
    if 'inv' in m:p.append(f"inv0 = {m['inv'][0]}, inv1 = {m['inv'][1]}")
    if 'jet' in m:p.append(f"jet0 = {m['jet'][0]}, jet1 = {m['jet'][1]}")
    if 'window' in m:p.append(f"inv0 = -1, win0 = {m['window'][0]}, win1 = {m['window'][1]}, strike = {m['strike']}")
    if 'dive' in m:p.append("dive = new float[] { %s }"%", ".join(f(x) for x in m['dive']));p.append("blast = new float[] { %s }"%", ".join(f(x) for x in m['blast']));rng=20+26*m['dive'][4]
    for k in('ring','slam','rope','lame','weak'):
        if m.get(k):p.append(f"{k} = {m[k]}")
    for k in('drive','low','quick'):
        if m.get(k):p.append(f"{k} = true")
    if 'run' in m:p.append(f"run = {f(m['run'][0])}")
    p.append(f"range = {f(min(75,rng))}")
    o.append("\t\tnew FaunaMove { "+", ".join(p)+" },")
o+=["\t};","}",""]
open('/home/claude/smashgame/src2/SMASH/FaunaMoves.cs','w').write("\n".join(o))
