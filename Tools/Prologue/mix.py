from pathlib import Path as P
import numpy as np, soundfile as sf, scipy.signal as sig,json,subprocess,math
sr=24000
rng=np.random.default_rng(207)
def pcm(i):
 y,r=sf.read(f'vo{i}.wav',dtype='float32')
 w=np.where(abs(y)>.007)[0]
 y=y[max(w[0]-1200,0):w[-1]+1800]
 y=sig.sosfilt(sig.butter(2,70,fs=sr,btype='high',output='sos'),y)
 y=np.tanh(.136*y/np.std(y))*.88
 y[-400:]*=np.linspace(1,0,400)
 return y
cues=[];start=.94;clips=[];shots={}
for i,l in enumerate(P('story.txt').read_text('utf8').splitlines()):
 shot,gap,words=l.split('|')
 if shot not in shots:shots[shot]=0 if i==0 else round(start-min(.46,float(prev)*.53),3)
 y=pcm(i);end=start+len(y)/sr
 clips.append((start,y))
 cues.append(dict(start=round(start,3),end=round(end+min(float(gap)*.8,.48),3),text=words))
 start=end+float(gap);prev=gap
 if i==17:
  radio=end+.35
  cues[-1]["end"]=round(radio-.05,3)
  cues.append(dict(start=round(radio,3),end=round(start-.1,3),text='[Radio]  All stations. Please, stand by.'))
d=math.ceil(start)
print(d,shots)
P('Opening.json').write_text(json.dumps(dict(duration=d,cues=cues),ensure_ascii=False,indent=1),'utf8')
P('shots.json').write_text(json.dumps({**shots,'out':d}),'utf8')
def tc(t):
 ms=round(t*1000)
 return f'00:{ms//60000:02}:{ms//1000%60:02},{ms%1000:03}'
import textwrap
P('Opening.srt').write_text('\n\n'.join(f"{i+1}\n{tc(c['start'])} --> {tc(c['end'])}\n{textwrap.fill(c['text'],47)}" for i,c in enumerate(cues))+'\n','utf8')
n=d*sr
vox=np.zeros(n,'f')
for t,y in clips:
 j=round(t*sr);vox[j:j+len(y)]=y
for ms,level in [(57,.059),(111,.045),(187,.03),(303,.022)]:vox[ms*24:]+=level*vox[:-ms*24]
music=np.zeros((n,2),'f')
fx=np.zeros_like(music)
pi=np.pi
def T(l):return np.arange(round(l*sr))/sr
def put(t,y,l,pan=0,buf=music):
 i=int(t*sr);h=min(len(y),n-i)
 if h<=0:return
 buf[i:i+h,0]+=y[:h]*l*(1-pan)**.5;buf[i:i+h,1]+=y[:h]*l*(1+pan)**.5
def noise(t,lo,hi):
 w=sig.sosfilt(sig.butter(2,[lo,hi],fs=sr,btype='bandpass',output='sos'),rng.normal(size=len(t)))
 return w/max(1e-5,np.std(w))
def env(t,a,r):return np.minimum(1,t/a)*np.minimum(1,(t[-1]-t)/r)
def freq(m):return 440*2**((m-69)/12)
def string(s,length,m,level,pan):
 t=T(length); f=freq(m);v=rng.uniform(0,6)
 a=t*(2*pi*f*rng.uniform(.998,1.002))+.006*f/5*np.sin(2*pi*(4.5+v/6)*t+v)
 y=sum(np.sin(a*j+v*j*j)*l for j,l in enumerate([0,1,.46,.26,.17,.15,.08,.045,.03]) if j)
 put(s,y*env(t,length*.41,length*.46)**1.25*(.76+.21*np.sin(1.9*t+v)),level,pan)
def bell(s,m,l,p):
 t=T(5);f=freq(m)
 y=sum(np.sin(2*pi*f*r*t)*np.exp(-t*(.98+r*.27))/r for r in (1,1.0023,2.003,3.01,5.04))
 put(s,y*env(t,.007,.8),l,p)
def hit(s,level):
 t=T(5)
 y=np.sin(2*pi*(32*t+3*(1-np.exp(-t*17))))*np.exp(-1.45*t)+noise(t,33,160)*.45*np.exp(-t*1.3)+noise(t,300,3800)*.18*np.exp(-22*t)
 put(s,y*env(t,.004,.4),level)
chords=[(38,45,53,64,69),(34,41,53,60,65),(29,41,48,57,64),(36,43,52,62,67),(31,38,50,57,58),(33,40,49,55,64)]
for first,end,prog,vol in [('city','fault',[0,1,2,3],1),('fault','dark',[0,4,1,5,0,5],1.1),('ruin','tunnel',[0,1,2,3,4,5],.85),('tunnel','power',[1,0,4,3,1],1),('power','title',[2,4,5,0],1.18),('title',None,[1,0],1.24)]:
 a=shots[first];b=shots[end] if end else d-1
 step=(b-a)/len(prog)
 for i,idx in enumerate(prog):
  s=a+step*i;c=chords[idx]
  for j,m in enumerate(c):
   for p in [-.45,.45]:string(s,step+2,m,vol*[.033,.018,.013,.009,.006][j],p)
  if first in ('city','ruin','tunnel','title'):
   for j in range(4):
    if (j+i)%3!=1:bell(s+j*step/4,c[[2,4,3,1][j]]+12,.012 if j else .021,(-1)**j*.38)
  if first in ('fault','power','tunnel'):
   for j in range(6):hit(s+j*step/6,.058 if j%3==0 else .022)
for shot in ('night','plantoff','wave','ruin','deadplant','power','title'):hit(shots[shot]+.18,.116)
for k in (0,1):
 t=T(d);wind=noise(t,90,480)*.008+noise(t,1200,7400)*.0018
 fx[:,k]+=wind*(.85+.4*np.sin(.76*t+k)+.19*np.cos(.1*t))
def effect(s,y,l,p=0):put(s,y,l,p,fx)
for shot in ('avenue','stop','plant','plantoff','fault','ward','radio','tunnel','door','power'):
 t=T(5)
 effect(shots[shot],env(t,.12,.44)*(np.sin(2*pi*50*t)+.34*np.sin(2*pi*100*t)+.17*np.sin(2*pi*350*t)),.025)
for name in ('wave','radio','dark','ruin'):
 t=T(8);q=2*pi*(577*t-94*np.cos(1.34*t))
 effect(shots[name],(np.sin(q)+.19*np.sin(2*q))*env(t,2,5),.009 if name!='ruin' else .004,-.5)
for name in ('fault','ward','wave','door','power','plantoff','title'):
 for off in (.26,.39,1.9,2.28,2.34):
  t=T(.58);buzz=noise(t,220,6000)*np.exp(-10*t)*(1+np.sin(2*pi*100*t))
  effect(shots[name]+off,buzz,.035,rng.uniform(-.8,.8))
for s in [shots['avenue'],shots['stop']]:
 t=T(4)
 effect(s,(noise(t,82,900)+np.sin(2*pi*230*t-24*t*t))*(np.sin(pi*t/4)**4),.026)
t=T(3);y=sig.sosfilt(sig.butter(5,[515,3020],fs=sr,btype='bandpass',output='sos'),pcm(47))
effect(radio-.16,noise(t,500,4600)*env(t,.03,.37)*(.24+.68*np.cos(t*4)**18),.037)
effect(radio,np.tanh(14*y[:int(sr*2.54)]),.101,.12)
for name in ('road','wreck','hospital','search','hostile','campwide','hostile2'):
 t=T(6);effect(shots[name],noise(t,500,9400)*env(t,.8,1.95),.0065)
for name in ('search','camp','campwide','alone'):
 for j in range(5):
  t=T(.26);effect(shots[name]+j*.68+.23,noise(t,80,1440)*np.exp(-19*t),.037,(-1)**j*.26)
for j in range(2):
 y=music[:,j]
 for lag,fac in [(2771,.19),(5029,.13),(8400,.09),(12577,.067)]: y[lag:]+=fac*y[:-lag]
at=int((shots['ruin']-3.5)*sr);music[at:at+24000]*=np.linspace(1,0,24000)[:,None]
music[at+sr:int(shots['ruin']*sr)]=0
fx[at:at+sr]*=np.linspace(1,0,sr)[:,None];fx[at+sr:int(shots['ruin']*sr)]=0
score=(music*.90+fx)*env(T(d),1,2.3)[:,None]
for name,y in [('Narration',vox),('Atmosphere',score),('Mix',score+vox[:,None])]:
 print(name,abs(y).max(),np.std(y))
 sf.write(name+'.wav',np.clip(y,-.99,.99),sr)
 if name!='Mix':subprocess.run(['ffmpeg','-loglevel','error','-y','-i',name+'.wav','-c:a','libvorbis','-q:a','5',name+'.ogg'],check=True)
