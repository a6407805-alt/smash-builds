import ctypes,numpy as np,soundfile as sf,espeakng_loader as L,subprocess,os
from scipy.signal import butter,lfilter
lib=ctypes.CDLL(L.get_library_path());SR=lib.espeak_Initialize(2,0,L.get_data_path().encode(),0);assert SR>0
buf=[];CB=ctypes.CFUNCTYPE(ctypes.c_int,ctypes.POINTER(ctypes.c_short),ctypes.c_int,ctypes.c_void_p)
@CB
def cb(w,n,e):
    if w and n>0:buf.append(np.ctypeslib.as_array(w,(n,)).copy())
    return 0
lib.espeak_SetSynthCallback(cb)
def say(t,rate=150,pitch=20,v=b'en-us'):
    buf.clear();lib.espeak_SetVoiceByName(v);lib.espeak_SetParameter(1,rate,0);lib.espeak_SetParameter(3,pitch,0);b=t.encode();lib.espeak_Synth(b,len(b)+1,0,0,0,1,None,None);lib.espeak_Synchronize();return np.concatenate(buf).astype(float)/32768
def robot(x,ring=55,low=.8,big=0):
    n=len(x);t=np.arange(n)/SR;y=x*(.55+.45*np.sign(np.sin(2*np.pi*ring*t)))
    for d,g in((.011,.6),(.019,.45)):k=int(d*SR);z=np.zeros(n);z[k:]=y[:-k];y=y+g*z
    if big:
        i=np.arange(n)*.82;i=i[i<n-1];s=np.interp(i,np.arange(n),x);m=min(len(s),n);y[:m]+=low*s[:m]
    y=np.concatenate([y,np.zeros(int(.12*SR))])
    if big:
        for d,g in((.09,.35),(.17,.2)):k=int(d*SR);z=np.zeros(len(y));z[k:]=y[:-k];y=y+g*z
    y=np.tanh(y*2.2);b,a=butter(2,[110/(SR/2),6500/(SR/2)],'band');y=lfilter(b,a,y);return y/np.abs(y).max()*.85
def grunt(f0,f1,d,seed,noise=.35):
    r=np.random.default_rng(seed);n=int(d*SR);t=np.arange(n)/n;f=f0*(f1/f0)**t;p=2*np.pi*np.cumsum(f)/SR
    y=np.sign(np.sin(p))*.5+np.sin(p*.5)*.5+.4*np.sin(p*2.01)+noise*r.normal(size=n);e=np.minimum(t*30,1)*(1-t)**1.3
    b,a=butter(2,[180/(SR/2),2600/(SR/2)],'band');return robot(lfilter(b,a,y*e),90)
S={}
for i,(a,b) in enumerate([(170,110),(190,130),(150,90),(210,120),(160,140)]):S[f'IF_atk{i+1}']=grunt(a,b,.22,i)
for i,(a,b) in enumerate([(260,120),(300,140),(240,90),(280,160),(320,110)]):S[f'IF_hurt{i+1}']=grunt(a,b,.3,20+i,.6)
S['IF_ko']=grunt(340,45,1.1,40,.5);S['IF_grab']=grunt(120,180,.25,41);S['IF_meteor']=grunt(120,300,.4,42)
T=dict(IF_smash1='power strike!',IF_smash2='launch!',IF_smash3='sweep!',IF_spawn='fighter online.',IF_win='Dojo wins.',IF_win2='Opponent scrapped.',IF_win3='Respect.',IF_taunt1='I bow to you.',IF_crash1='Iron overdrive!')
for k,t in T.items():S[k]=robot(say(t,165,18),50)
S['A_ironfauna']=robot(say('IRON FAUNA!',118,14),46,big=1)
for i,m in enumerate('Ironclad,Bastion,Overclock,Rip jaw,Afterburn,Voltaic,Salvo,Goliath,Mantis,Eejis'.split(',')):S[f'IF_m{i+1}']=robot(say(m+'!',130,16),46,big=1)
os.makedirs('pak/Audio',exist_ok=True)
for k,y in S.items():
    sf.write('/tmp/s.wav',y,SR);subprocess.run(['ffmpeg','-y','-loglevel','error','-i','/tmp/s.wav','-ar','44100','-ac','1','-c:a','libvorbis','-q:a','4',f'pak/Audio/{k}.ogg'],check=True)
print(len(S),SR)
