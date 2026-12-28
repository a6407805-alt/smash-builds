import re,subprocess,os,json,numpy as np,soundfile as sf
from scipy.signal import butter,lfilter
src=open('/home/claude/fauna/snd.py').read();exec(src[:src.index('def robot')])
from conv import ORDER,G
def ann(t):
    x=say(t,128,10);n=len(x);i=np.arange(int(n/.84))*.84;i=i[i<n-1];x=np.interp(i,np.arange(n),x);y=np.concatenate([x,np.zeros(int(.35*SR))])
    for d,g in((.06,.4),(.13,.25),(.21,.15)):k=int(d*SR);z=np.zeros(len(y));z[k:]=y[:-k];y=y+g*z
    b,a=butter(2,[90/(SR/2),7000/(SR/2)],'band');y=np.tanh(lfilter(b,a,y)*2.6);return y/np.abs(y).max()*.85
NM=['CURLY TAIL','NECRO MOUSER','EMPEROR PENGUIN','COCKA TRICE','TOAD ALCHEMIST','PYRO MANIAC','THE TROUBLE MAKERS','PLATTY POPE','CARNIVOROUS QUEEN','THE CONSUL','KING OF THE MILLIONS','CAPYBARA TRADER','BLOOMING BRIAR','FOWST','MOLE AND SHREW','THE SURVEYOR','THE RUBBER DUCKY']
def out(x,o):subprocess.run(['ffmpeg','-y','-loglevel','error','-i',x,'-ar','44100','-ac','1','-c:a','libvorbis','-q:a','4',f'pak/Audio/{o}.ogg'],check=True)
for i,n in enumerate(ORDER):
    s=f'{G}{n}/sounds/';fs=set(os.listdir(s));m={'atk1':'atk1','atk2':'atk2','atk3':'atk3','atk4':'atk4','atk5':'atk2','smash1':'atk4','smash2':'atk3','smash3':'atk4','hurt1':'hurt1','hurt2':'hurt2','hurt3':'hurt3','hurt4':'hurt1','hurt5':'hurt2','ko':'ko','taunt1':'taunt','spawn':'taunt','win':'win','win2':'win','win3':'win','crash':'crash','crash1':'crash','grab':'atk1','meteor':'atk4','neutral':'special_neutral','side':'special_side','up':'special_up','down':'special_down'}
    for a,b in m.items():
        assert b+'.wav' in fs,(n,b);out(s+b+'.wav',f'CT{i}_{a}')
    sf.write('/tmp/s.wav',ann(NM[i]+'!'),SR);out('/tmp/s.wav',f'A_ct{i}')
print(len(os.listdir('pak/Audio')))
