import json,sys
from conv import ORDER,G,FEEL
import numpy as np
# slot: kind, options. vel = from,to,speed,height,mode(0 ground,1 fixed,2 rise)
def S(prop,mode,**k):
    d=dict(prop=prop,mode=mode,n=1,gap=6,ox=12,oy=9,vx=2.2,vy=0,grav=0,r=5,dmg=8,ang=361,bkb=40,kbg=60,life=70,size=1.0,fx='Plop',max=3);d.update(k);return d
U=lambda h=3.4,x=.7,a=10,b=30,**k:('U',dict(vel=[[a,b,x,h,2]],up=1,**k))
D={
'CurlyTail':dict(w='Heavy',p=1.08,wk=.86,rn=1.68,ar=1.04,j=32,m='MOMENTUM',mc='F5C445',c='F2B83B',tag='A boar in golden armor. He charges, he gores, he never apologizes',sfx=('n_axe','n_axehit','aw_bigroar'),crash='rush',word='TYRANT\'S EXECUTION!',
  s=[('S',dict(armor=(8,29),shield=14,slam=1,range=20)),('S',dict(vel=[[15,36,2.9,0,0]],armor=(12,34),range=66)),U(3.4,.7,10,30),('S',dict(pull=(8,22),armor=(20,36),slam=1,wide=1,range=22,k='W'))]),
'Necromouser':dict(w='Light',p=1.13,wk=.92,rn=1.78,ar=1.14,j=35,m='DEAD',mc='C881F1',c='B072FF',tag='A mouse with a skull on a stick. The dead do his chores',sfx=('aw_whip','n_backdraft','ck_whirl'),crash='storm',word='MASS NECROSIS!',rain='prop_bloat',
  s=[('Q',dict(shot=S('prop_miasma','Z',vx=.9,r=9,dmg=1.7,life=170,size=17,fx='Gas',max=1,limp=1),range=50)),('Q',dict(shot=S('prop_skeleton','M',ox=14,oy=0,vx=1.25,r=7,dmg=9,ang=50,bkb=44,kbg=60,life=170,size=15,fx='Slash',max=2),range=60)),U(3.3,1.0,14,32,inv=(12,26)),('Q',dict(shot=S('prop_bloat','F',ox=15,oy=0,vx=0,r=17,dmg=15,ang=60,bkb=52,kbg=80,life=46,size=15,fx='Gas',max=1),range=26))]),
'EmperorPenguin':dict(w='Heavy',p=1.10,wk=.84,rn=1.62,ar=1.0,j=31,m='COLD SHOULDER',mc='8FE3FF',c='BFE3F2',tag='King of the ice. Slides on his belly and makes it look noble',sfx=('aw_glide','aw_shatter','aw_freeze'),crash='storm',word='GLACIER AVALANCHE!',rain='prop_iceberg',
  s=[('Q',dict(shot=S('prop_snowball','R',ox=14,oy=5,vx=1.7,grav=.12,r=5,grow=.075,dmg=9,ang=40,bkb=50,kbg=62,life=95,size=10,fx='Ice',max=1,limp=1),range=70)),('S',dict(vel=[[12,38,2.8,0,0]],low=1,range=70)),U(3.5,.6,9,28),('S',dict(ring=1,wide=1,limp=1,k='W',range=20,also=S('prop_iceberg','V',n=2,ox=16,oy=6,vx=1.1,r=7,dmg=5,ang=60,bkb=50,kbg=40,life=22,size=13,fx='Ice',both=1)))]),
'Cockatrice':dict(w='Medium',p=1.06,wk=1.04,rn=2.1,ar=1.26,j=36,m='GIZZARD',mc='F96981',c='FF7A92',tag='Half rooster, half lizard, all bad ideas. Will eat your jewelry',sfx=('rr_wing','rr_bigpeck','rr_ultra'),crash='rush',word='GIZZARD DETONATION!',
  s=[('S',dict(ring=1,big=12,range=24)),('S',dict(vel=[[13,36,3.0,0,0]],range=72)),U(3.7,.8,10,30),('S',dict(heal=5,fill=34,wide=1,ring=1,k='E',range=16))]),
'ToadAlchemist':dict(w='Medium',p=1.08,wk=.88,rn=1.66,ar=1.18,j=37,m='BREW',mc='7BFF6A',c='A0F999',tag='Poison, mushrooms, a very big hat. Do not drink anything he gives you',sfx=('s_flop','ck_tinkle','n_splash'),crash='storm',word='CAULDRON OVERFLOW!',rain='prop_potion_flask',
  s=[('Q',dict(shot=S('prop_potion_flask','B',ox=11,oy=14,vx=1.75,vy=1.5,grav=.085,r=5,dmg=7,ang=55,bkb=40,kbg=50,life=90,size=7,fx='Gas',spin=9,poison=150,pool=1),range=50)),('S',dict(vel=[[10,16,2.3,1.9,1],[17,32,2.0,-.9,1]],poison=120,range=58)),U(3.8,.6,10,28),('Q',dict(shot=S('prop_mushroom','T',ox=10,oy=2,vx=0,r=8,dmg=10,ang=80,bkb=48,kbg=52,life=540,size=10,fx='Gas',max=2,poison=180),range=24))]),
'Pyromaniac':dict(w='Superlight',p=1.13,wk=1.12,rn=2.28,ar=1.36,j=37,m='CHARCOAL',mc='FF8A2A',c='FF9A3C',tag='A squirrel with matches. The forest was here a minute ago',sfx=('o_flame','n_backdraft','o_erupt'),crash='rush',word='FOREST INFERNO!',
  s=[('Q',dict(shot=S('prop_acorn_bomb','B',ox=11,oy=12,vx=2.1,vy=1.2,grav=.085,r=5,dmg=8,ang=55,bkb=46,kbg=60,life=90,size=6,fx='Fire',spin=12,burn=70,boom=11),range=54)),('S',dict(vel=[[11,30,3.4,0,0]],burn=80,trail=1,range=74)),U(3.9,.9,9,28,burn=60,trail=1),('Q',dict(shot=S('prop_oil_flask','T',ox=14,oy=2,vx=0,r=9,dmg=11,ang=75,bkb=52,kbg=62,life=480,size=7,fx='Fire',max=2,burn=100),range=26))]),
'BandOfTroublemakers':dict(w='Medium',p=1.08,wk=.96,rn=1.86,ar=1.2,j=36,m='COINS',mc='FDE76F',c='F2C94C',tag='Three tanukis, one drum, no adult supervision',sfx=('ck_whoosh','r_tom','r_titan'),crash='storm',word='GRAND FINALE DRUM!',rain='prop_coin_token',
  s=[('Q',dict(shot=S('prop_coin_token','P',n=3,gap=5,ox=12,oy=11,vx=2.7,r=4,dmg=3.6,ang=361,bkb=30,kbg=30,life=42,size=6,fx='Cash',spin=20,fan=.35,max=6),range=62)),('S',dict(vel=[[12,24,1.2,0,0]],ring=1,range=40,also=S('','V',ox=16,oy=9,vx=2.3,r=9,dmg=6,ang=361,bkb=44,kbg=60,life=24,size=0,fx='Drum'))),U(3.6,.9,11,30),('Q',dict(shot=S('prop_fallen_leaf','T',ox=11,oy=1,vx=0,r=8,dmg=5,ang=85,bkb=20,kbg=10,life=600,size=8,fx='Feather',max=3,stun=42),range=24))]),
'PlatyPope':dict(w='Medium',p=1.12,wk=.84,rn=1.58,ar=1.06,j=34,m='FAITH',mc='FFF3A0',c='FFE27A',tag='Holy, humble and extremely armed. Bring a donation',sfx=('ck_whoosh','k_flash','ck_dong'),crash='storm',word='DIVINE JUDGMENT!',rain='prop_holy_relic',
  s=[('S',dict(beam=74,range=66)),('Q',dict(shot=S('prop_crusader','M',ox=14,oy=0,vx=1.7,r=7,dmg=10,ang=45,bkb=50,kbg=64,life=95,size=15,fx='Slash',max=1),range=70)),U(2.9,.9,10,42),('S',dict(heal=4,ring=1,wide=1,inv=(12,30),k='E',range=16))]),
'CarnivorousQueen':dict(w='Light',p=1.05,wk=1.08,rn=2.16,ar=1.32,j=37,m='VORACITY',mc='9BE36A',c='B3EAA0',tag='She wraps you, she eats you, she grows. In that order',sfx=('s_slash1','s_slash2','aw_chomp'),crash='rush',word='EVOLUTION!',
  s=[('Q',dict(shot=S('prop_silk_cocoon','P',ox=12,oy=11,vx=2.3,r=5,dmg=6,ang=361,bkb=16,kbg=8,life=40,size=7,fx='Feather',spin=10,stun=34,max=1),range=60)),('S',dict(vel=[[9,15,3.0,1.2,1],[16,30,2.8,-.5,1]],range=66)),U(4.1,.8,9,30),('Q',dict(shot=S('prop_chrysalis','T',ox=10,oy=3,vx=0,r=8,dmg=9,ang=80,bkb=46,kbg=56,life=540,size=11,fx='Fang',max=1,leech=6),range=24))]),
'Consul':dict(w='Medium',p=1.10,wk=.94,rn=1.8,ar=1.14,j=35,m='VETERANS',mc='E2B44C',c='E2B44C',tag='A rooster of the Republic. He brought a legion, a shield and a cannon',sfx=('s_sword1','k_clang','n_horn'),crash='storm',word='IMPERIAL BOMBARDMENT!',rain='prop_bombard_ball',
  s=[('Q',dict(shot=S('arrow','P',n=3,gap=4,ox=12,oy=12,vx=3.5,vy=.25,grav=.022,r=4,dmg=3.8,ang=361,bkb=28,kbg=34,life=46,size=9,fx='Slash',fan=.3,max=6),range=80)),('Q',dict(shot=S('prop_bombard_ball','B',ox=14,oy=12,vx=1.9,vy=1.9,grav=.09,r=6,dmg=14,ang=50,bkb=54,kbg=78,life=100,size=8,fx='Blast',spin=8,boom=13,max=1),range=60)),U(3.6,.8,10,30),('C',dict(win=(4,24),range=22))]),
'KingOfTheMillions':dict(w='Heavy',p=1.10,wk=.88,rn=1.7,ar=1.06,j=36,m='SWARM',mc='F5E6D3',c='F5D9B8',tag='One king. Several million rabbits. You do the math',sfx=('ck_boing1','ck_bump','ck_trumpets'),crash='storm',word='ROYAL CATAPULT!',rain='prop_millions_rabbit',
  s=[('Q',dict(shot=S('prop_millions_rabbit','M',ox=13,oy=0,vx=2.0,r=6,dmg=7,ang=50,bkb=38,kbg=52,life=85,size=8,fx='Fang',hop=1,max=3),range=74)),('Q',dict(shot=S('prop_millions_rabbit','B',n=3,gap=4,ox=8,oy=16,vx=1.9,vy=2.1,grav=.085,r=5,dmg=5,ang=60,bkb=38,kbg=46,life=100,size=7,fx='Fang',spin=14,fan=-.28,max=6),range=62)),U(3.5,.6,11,30,inv=(8,18)),('S',dict(slam=1,wide=1,k='W',range=20,also=S('prop_millions_rabbit','M',n=2,ox=12,oy=0,vx=1.7,r=6,dmg=5,ang=60,bkb=36,kbg=40,life=40,size=8,fx='Fang',hop=1,both=1)))]),
'CapybaraTrader':dict(w='Ultraheavy',p=1.12,wk=.76,rn=1.46,ar=.96,j=31,m='CALM',mc='81DDF6',c='81DDF6',tag='He is fine. Everything is fine. Would you like to buy something?',sfx=('s_whif','s_bigstep','n_waves_loop'),crash='rush',word='DELUGE OF TRANQUILITY!',
  s=[('Q',dict(shot=S('prop_trade_goods','G',ox=13,oy=13,vx=1.7,vy=1.6,grav=.085,r=5.5,dmg=10,ang=50,bkb=46,kbg=58,life=90,size=8,fx='Tin',spin=9),range=48)),('S',dict(vel=[[13,34,2.1,0,0]],push=1,range=54,also=S('prop_water_wave','V',ox=16,oy=6,vx=2.5,r=9,dmg=5,ang=30,bkb=66,kbg=40,life=30,size=16,fx='Water'))),U(3.3,.6,11,32),('C',dict(win=(4,24),range=22))]),
'BloomingBriar':dict(w='Heavy',p=1.13,wk=.72,rn=1.38,ar=1.0,j=33,m='THORNS',mc='FF5A9A',c='FF6FA5',tag='Pretty flower. Terrible neighbor',sfx=('s_whip','aw_nip','aw_bite'),crash='storm',word='LAST GASP!',rain='prop_thorn_spike',
  s=[('Q',dict(shot=S('prop_thorn_spike','P',ox=12,oy=13,vx=3.6,r=4.5,dmg=9,ang=361,bkb=36,kbg=56,life=42,size=9,fx='Fang',point=1),range=90)),('S',dict(reach=36,range=38)),U(3.5,.9,11,30,inv=(9,16)),('Q',dict(shot=S('prop_thorn_seed','T',ox=12,oy=2,vx=0,r=9,dmg=12,ang=82,bkb=54,kbg=56,life=600,size=7,fx='Fang',max=2),range=26))]),
'Faust':dict(w='Light',p=1.12,wk=.9,rn=1.72,ar=1.14,j=35,m='PURGATORY',mc='FF5A4A',c='F66F81',tag='A goat with a book. The book is looking back at you',sfx=('ck_whirl','n_backdraft','aw_bigroar'),crash='storm',word='THE HORNED BEAST!',rain='prop_summon_circle',
  s=[('Q',dict(shot=S('hex','H',ox=12,oy=13,vx=1.7,r=5,dmg=9,ang=361,bkb=40,kbg=60,life=80,size=6,fx='Fire',max=2),range=70)),('S',dict(big=13,ox=22,ring=1,range=32)),U(3.6,.9,12,30,inv=(10,24)),('Q',dict(shot=S('prop_summon_circle','F',ox=18,oy=0,vx=0,r=15,dmg=14,ang=86,bkb=56,kbg=72,life=52,size=20,fx='Fire',flat=1,max=1),range=30))]),
'MoleAndShrew':dict(w='Medium',p=1.08,wk=1.0,rn=1.92,ar=1.2,j=35,m='BOUNTY',mc='D9B26A',c='D9B26A',tag='Two business partners. You have already signed',sfx=('s_whif','ck_smash','ck_steal'),crash='rush',word='HOSTILE BUYOUT!',
  s=[('Q',dict(shot=S('prop_briefcase','P',ox=12,oy=11,vx=2.5,r=5,dmg=8,ang=361,bkb=36,kbg=52,life=46,size=8,fx='Cash',spin=11,weak=240),range=66)),('S',dict(vel=[[8,30,2.7,0,0]],inv=(9,26),dig=1,range=66)),U(3.7,.7,12,30,inv=(6,16),dig=1),('Q',dict(shot=S('prop_dirt_mound','T',ox=13,oy=1,vx=0,r=9,dmg=11,ang=84,bkb=56,kbg=54,life=540,size=12,fx='Stone',max=2),range=26))]),
'Surveyor':dict(w='Heavy',series='RoR2 Mods',p=1.10,wk=.84,rn=1.62,ar=1.02,j=33,m='SPOOL',mc='7FE9FF',c='7FE9FF',tag='Blind. Armored. Something follows',sfx=('s_whif','n_spkboom','k_charge'),crash='storm',word='LIDAR OVERDRIVE!',rain='prop_lance_beam',
  s=[('Q',dict(shot=S('tracer','P',n=8,gap=3,ox=15,oy=11,vx=4.4,r=3.6,dmg=1.7,ang=361,bkb=20,kbg=14,life=26,size=5,fx='Lead',max=12,point=1),range=96)),('S',dict(beam=106,range=100)),U(3.3,.7,10,32,trail=1),('S',dict(wide=1,ring=1,limp=1,k='W',range=20))]),
'RubberDucky':dict(w='Ultraheavy',series='G.H.O.S.T',p=1.12,wk=.74,rn=1.44,ar=1.0,j=32,m='STATIC',mc='FF6FA5',c='FFD83A',tag='It was in the hallway. It is behind you now. Quack',sfx=('s_whip','ck_boom0','aw_bigroar'),crash='storm',word='HAZARD LEVEL 4!',rain='prop_mini_ducky',
  s=[('Q',dict(shot=S('prop_static_rift','V',ox=13,oy=10,vx=2.0,r=10,dmg=11,ang=361,bkb=44,kbg=66,life=30,size=14,fx='Volt',spin=14,weak=200),range=60)),('S',dict(vel=[[13,19,7.0,0,0],[20,30,1.2,0,0]],inv=(10,21),range=58)),U(3.4,.6,10,30),('S',dict(wide=1,ring=1,limp=1,k='W',range=20,also=S('prop_mini_ducky','T',ox=-10,oy=2,vx=0,r=8,dmg=8,ang=80,bkb=46,kbg=50,life=480,size=7,fx='Volt',max=1)))]),
}
import os
PW=json.load(open('power.json')) if os.path.exists('power.json') else {}
BASE={'Jab1':('Ground',0,5.2,361,24,20,'Punch',(11,8)),'Jab2':('Ground',0,5.4,361,24,20,'Punch',(11.5,8)),'Jab3':('Ground',0,6.8,361,56,76,'Punch',(13,8)),'ForwardTilt':('Ground',0,6.8,361,42,82,'Kick',(14,9)),'UpTilt':('Ground',0,7.6,88,48,70,'Punch',(5,16)),'DownTilt':('Ground',0,6.2,76,46,44,'Kick',(12,3.5)),'DashAttack':('Ground',0,8.2,52,64,66,'Slam',(8,8)),
'ForwardSmash':('Smash',0,9,361,44,92,'Slam',(15,9)),'UpSmash':('Smash',0,9.8,89,42,91,'Slam',(1,19)),'DownSmash':('Smash',0,8.8,33,44,86,'Slam',(11,4)),'NeutralAir':('Air',9,11.8,361,42,76,'Kick',(0,9)),'ForwardAir':('Air',13,7.6,361,42,88,'Punch',(12,8)),'BackAir':('Air',12,7.6,361,42,92,'Kick',(-12,8)),'UpAir':('Air',11,8.4,84,44,82,'Kick',(3,18)),'DownAir':('Air',18,7.8,270,32,82,'Kick',(0,1))}
f=lambda x:(('%.3f'%x).rstrip('0').rstrip('.') or '0').replace('-0f','0f')+'f'
def hit(a,b,x,y,r,d,ang,bk,kg,fx,id=0,ex=''):return f'new Hit {{ f0 = {a}, f1 = {b}, id = {id}, ox = {f(x)}, oy = {f(y)}, r = {f(r)}, dmg = {f(d)}, ang = {f(ang)}, bkb = {f(bk)}, kbg = {f(kg)}, fx = Fx.{fx}{ex} }}'
def shot(s,at):
    o=[f'f = {at}'];
    for k,v in s.items():
        if k in('prop',):o.append(f'prop = "{v}"')
        elif k=='mode':o.append(f"mode = '{v}'")
        elif k=='fx':o.append(f'fx = Fx.{v}')
        elif k in('n','gap','life','max','stun','burn','limp','weak','poison','leech'):o.append(f'{k} = {int(v)}')
        elif k in('both','pool','hop','flat','point'):o.append(f'{k} = true')
        else:o.append(f'{k} = {f(v)}')
    return 'new Shot { '+', '.join(o)+' }'
out=['// made by for_vincent/critters: the 15 leaders of Critters of Calamity','using System.Collections.Generic;','','namespace SMASH;','','public static partial class CtDex','{','	public static readonly Critter[] All = new Critter[17]','	{']
for n in ORDER:
    d=D[n];d['p']=PW.get(n,d['p']);mj=json.load(open(f'{G}{n}/moves.json'));mv={x['anim']:x for x in mj['moves']};I=json.load(open(f'info_{n}.json'));sz=np.fromfile(f'pak/Clips/{n}.clips','<u1',0);big=json.load(open('size.json'))[n]
    tall=max(.72,min(1.1,big[1]/1.75));girth=max(1.0,min(1.45,(big[0]+big[2])/2/1.05))
    sp=FEEL[n][0];q=[f'id = "{n}"',f'series = "{d.get("series","Critters")}"',f'name = "{mj["name"]}"',f'role = "{mj["role"]}"',f'tag = "{d["tag"]}"',f'weight = Weight.{d["w"]}',f'power = {f(d["p"])}',f'walk = {f(d["wk"])}',f'run = {f(d["rn"])}',f'air = {f(d["ar"])}',f'jump = {f(d["j"])}',f'girth = {f(girth)}',f'tall = {f(tall)}',f'meter = "{d["m"]}"',f'meterCol = "{d["mc"]}"',f'color = "{d["c"]}"',f'swing = "{d["sfx"][0]}"',f'smash = "{d["sfx"][1]}"',f'roar = "{d["sfx"][2]}"',f'storm = {"true" if d["crash"]=="storm" else "false"}',f'word = "{d["word"]}"',f'rain = "{d.get("rain","")}"']
    H=[]
    for a,(kind,land,r,ang,bk,kg,fx,(mx,my)) in BASE.items():
        src=I[a];N=src[-1];hs=src[:-1];o=[]
        for i,h in enumerate(hs[:2]):
            x,y=h['far']*9 if a not in('BackAir','NeutralAir') else h['at'][0]*9,h['at'][1]*9
            if a in('NeutralAir','UpSmash','DownAir','UpTilt','UpAir'):x=mx;y=(max(my,min(24,y)) if a!='NeutralAir' and a!='DownAir' else my)
            elif a=='BackAir':x=-max(11,min(18,-x if x<0 else 12));y=max(5,min(13,y))
            elif a=='DownSmash':x=(mx if i==0 else -mx);y=my
            else:x=max(mx,min(19,x));y=max(my*.6,min(14,y))
            dm=h['damage'];g=ang
            if a in('DownSmash',) and len(hs)==1:o.append(hit(h['f0'],h['f1'],-mx,my,r,dm,g,bk,kg,fx))
            e=', meteor = true' if a=='DownAir' else ''
            if a in('NeutralAir','UpSmash','DownAir','UpTilt','UpAir') and i:continue
            f1=h['f1'];
            if a=='NeutralAir':o.append(hit(h['f0'],h['f0']+7,x,y,r,dm,g,bk,kg,fx));o.append(hit(h['f0']+8,f1,x,y,r-1,dm*.65,g,38,64,fx));continue
            o.append(hit(h['f0'],f1,x,y,r+(.8 if h['radius']>.55 else 0),dm,g,bk,kg,fx,0,e))
        H.append(f'			["{a}"] = ({N}, {land}, new Hit[] {{ {", ".join(o)} }})')
    G0=[]
    for i,(an,(k,o)) in enumerate(zip(('SpecialNeutral','SpecialSide','SpecialUp','SpecialDown'),d['s'])):
        src=I[an];N=src[-1];hs=[h for h in src[:-1] if h['damage']>0];m=mv[an];p=[f'id = "ct_{n}{i}"',f'name = "{m["name"]}"',f'style = "{mj["name"]}"',f'slot = {i}',f"kind = '{o.get('k',k)}'",f'end = {N}',f'desc = "{m["desc"].replace(chr(34),chr(39))}"',f'range = {f(o.get("range",13))}'];hh=[];ex=''
        if 'stun' in o:ex+=f', stun = {o["stun"]}'
        if 'burn' in o:ex+=f', burn = {o["burn"]}'
        for z in('poison','limp'):
            if z in o:ex+=f', {z} = {o[z]}'
        if 'shield' in o:ex+=f', shield = {f(o["shield"])}'
        h0,h1=hs[0]['f0'],hs[0]['f1'];dm=max(h['damage'] for h in hs);fx=(o.get('also') or {}).get('fx') or {'Pyromaniac':'Fire','EmperorPenguin':'Ice','ToadAlchemist':'Gas','Faust':'Fire','PlatyPope':'Volt','CarnivorousQueen':'Slash'}.get(n,'Slam')
        if k=='U':
            a,b=o['vel'][0][:2];hh=[hit(min(h0,a),max(h1,b),5,12,9.2,dm,76,56,58,fx,0,ex)]
        elif k=='C':
            c0=h0;p+=[f'win0 = {o["win"][0]}',f'win1 = {o["win"][1]}',f'strike = {max(o["win"][1]+2,c0-3)}'];c0=max(o['win'][1]+3,c0);hh=[hit(c0,max(h1,c0+6),13,9,11,dm*1.25,40,56,86,fx,0,ex)]
        elif k=='S':
            r=o.get('big',9);x=o.get('ox',max(11,min(16,hs[0]['far']*9)))
            if o.get('beam'):hh=[hit(h0,h1,10+13*z,11,6,dm*.75,361,40,60,'Volt') for z in range(int(o['beam']/12.3))]
            elif o.get('reach'):hh=[hit(h0,h1,x0,9,6.4,dm*(1 if x0>28 else .8),361,44,76,'Slash') for x0 in(12,21,30,37)]
            elif o.get('push'):hh=[hit(h0,h1,x,8,9.5,dm*.7,28,72,44,fx)]
            elif o.get('wide'):hh=[hit(h0,h1,0,8,16 if n!='CurlyTail' else 17,dm*(.7 if o.get('heal') else .9),62,54,68,fx)]
            else:hh=[hit(h0,max(h1,int(o['vel'][-1][1]) if 'vel' in o else h1),x,max(6,min(12,hs[0]['at'][1]*9)),r,dm*(1.12 if not 'vel' in o else 1),361 if not 'vel' in o else 45,46 if 'vel' not in o else 54,88 if 'vel' not in o else 72,fx,0,ex)]
        if hh:p.append('hits = new Hit[] { '+', '.join(hh)+' }')
        if 'vel' in o:p.append('vel = new float[][] { '+', '.join('new float[] { '+', '.join(f(z) for z in v)+' }' for v in o['vel'])+' }')
        if o.get('up'):p.append('up = true')
        if o.get('low'):p.append('low = true')
        if 'armor' in o:p+=[f'armor0 = {o["armor"][0]}',f'armor1 = {o["armor"][1]}']
        if 'inv' in o:p+=[f'inv0 = {o["inv"][0]}',f'inv1 = {o["inv"][1]}']
        if o.get('ring'):p.append(f'ring = {h0}')
        if o.get('slam'):p.append(f'slam = {h0+1}')
        if o.get('trail'):p+=[f'jet0 = {int(o["vel"][0][0])}',f'jet1 = {int(o["vel"][0][1])}']
        if o.get('dig'):p.append('dig = true')
        for z in('heal','fill'):
            if z in o:p.append(f'{z} = {f(o[z])}')
        for z in('poison','limp'):
            if z in o:p.append(f'{z} = {o[z]}')
        if o.get('beam'):p.append(f'beam = {f(o["beam"])}')
        if 'pull' in o:p+=[f'pull0 = {o["pull"][0]}',f'pull1 = {o["pull"][1]}']
        sh=o.get('shot') or o.get('also')
        if sh:p.append('shot = '+shot(sh,h0))
        G0.append('				new FaunaMove { '+', '.join(p)+' }')
    out.append('		new Critter\n		{\n			'+',\n			'.join(q)+',\n			hits = new Dictionary<string, (int, int, Hit[])>\n			{\n	'+',\n	'.join(H)+'\n			},\n			moves = new FaunaMove[4]\n			{\n'+',\n'.join(G0)+'\n			}\n		},')
out+=['	};','}']
open('/home/claude/smashgame/src2/SMASH/CritterData.cs','w').write('\n'.join(out)+'\n');print(len('\n'.join(out)))
