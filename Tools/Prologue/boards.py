import film as f
from film import B,T,R,crate,human,ink,steel,blue,ash,red,aqua,ice,amber,rust,pine,snow
from PIL import Image
import random
def room(index):
 B(0,-.16,0,12,.32,8,steel,6);B(0,2,-4,12,4,.26,ash)
 for j in range(5):
  B(0,.79*j,-3.86,12,.046,.035,ink)
 for x in range(-6,7,3):
  B(x,2,-3.77,.21,4,.37,steel);B(x,3.52,-3.43,2.72,.069,.15,aqua if index==5 else amber,4)
 for x in [-6,6]:
  B(x,2,0,.32,4,8,steel)
  for y in range(3):T((x*.96,2.63+y*.33,-4),(x*.96,2.63+y*.33,4),.09,rust if y==1 else ink)
 for z in [-3,2]:
  B(0,.011,z,11.4,.02,.055,rust,4)
 if index in (2,8):
  for x in (-3,0,3):
   B(x,2,-3.47,2.84,1.8,.14,ink)
   for j in range(8):
    B(x+random.uniform(-.5,.5),random.uniform(1.26,2.72),-3.36,random.uniform(.2,1.1),.049,.1,aqua if j%3 else amber,4)
   B(x,.52,-1.8,2.88,1.05,1,blue);B(x,1.1,-1.8,2.92,.12,1.17,steel)
   for j in range(4):B(x-.87+.54*j,1.22,-1.84,.47,.09,.66,snow)
  human(-2.86,-.63,3.2,0,0,.17,1);human(.32,-.5,3.15,0,0,0,3)
  if index==8:
   for i in [-1,1]:
    B(i*4.61,1.54,.72,1.15,3.08,1.21,ink)
    for j in range(13):B(i*4.61,.22+j*.21,1.33,.86,.061,.11,aqua if j%4 else amber,4)
   B(0,.54,1.61,4.82,1.08,1.72,steel);B(0,1.13,1.61,4.6,.099,1.5,aqua,4)
 elif index==3:
  for x in (-4.6,-1.7,1.7,4.6):
   for j in range(3):
    B(x,.14+j,-2.2,2.57,.11,1.22,steel)
    for h in [-1,1]:crate(x+h*.56,.213+j,-2.16)
   for h in [-1,1]:B(x+1.26*h,1.65,-2.2,.1,3.3,1.2,rust)
  for x in (0,1.3,2.6):crate(x,0,.51)
  human(-1.2,.8,2,1)
 elif index in (4,6):
  for x in (-3,1.8):
   for j in range(4):T((x-1+j*.61,0,-2.2),(x-1+j*.61,2.56,-2.2),.24,blue if j%2 else rust)
   T((x-1,2.54,-2.2),(x+1.33,2.54,-2.2),.18,steel)
   B(x,.57,0,3.91,1.14,1.65,steel)
   if index==6:
    T((x-1.34,1.29,0),(x+1.47,1.29,0),.84,rust)
    for j in range(9):T((x-1.27+j*.29,1.29,0),(x-1.19+j*.29,1.29,0),.886,ink)
   else:
    B(x,1.2,0,4,.14,1.82,rust)
    for j in range(12):B(x+random.uniform(-1.55,1.55),1.32,random.uniform(-.75,.75),.22,.08,.21,ink)
    B(x-1.4,1.58,0,.61,.9,.65,blue)
  human(1.36,1.61,3.24,1,0,.21,1)
 else:
  for x in [-4,-1.6,1.6,4]:
   for h in ([.65,2] if index==7 else [.8]):
    B(x,h,-1,1.74,.21,3.14,ink);B(x,h+.17,-1,1.63,.19,3.08,snow)
    B(x,h+.31,-.46,1.64,.13,1.84,pine if index==7 else blue)
    R(x,h+.3,-2,1.34,.27,.79,ash)
    for j in [-1,1]:
     for i in [-1,1]:T((x+j*.86,0,-1+i*1.53),(x+j*.86,h+.46,-1+i*1.53),.04,steel)
    if index==5:
     B(x,2.2,-3.46,1.61,1,.18,blue);B(x,2.2,-3.31,.17,.81,.1,ice,4);B(x,2.2,-3.31,.84,.17,.1,ice,4)
  human(0,.16,1.4,1,0,0,4 if index==5 else 3)
def scene(i):
 f.setup('design')
 random.seed(i)
 if 2<=i<=8:room(i)
 elif i in (19,20,21):
  B(0,-.12,0,20,.24,20,steel)
  B(0,2,-5,40,7,.51,blue)
  for x in range(-10,11):B(x,2,-4.67,.05,6,.14,steel)
  for j,k in enumerate({19:[0,1,3],20:[2,2,2],21:[1,4,3]}[i]):human((j-1)*1.55,0,[.72,3.4,-1.34][j],0,0,.06,k)
 elif i in (1,10,17,14,11,9,26):
  f.skyline(True);B(0,-.14,0,80,.28,80,steel);f.rubble(220,11,9)
  if i in (1,17,26):
   for x in (-5,5):
    B(x,1.78,-2,6,3.56,5,ash);B(x,2.45,.58,4.81,.53,.13,ink);B(x,3.61,-2,6.4,.29,5.1,steel)
   B(0,3.6,-2,5,.33,4.72,steel);B(0,1.72,-2,4,3.44,.56,ink)
   for j in [-1,1]:B(.96*j,1.62,-1.47,1.81,3.24,.41,blue);B(1.88*j,1.72,-1.26,.07,3.22,.12,amber,4)
   if i!=1:
    for x in [-4,1,5]:
     for j in range(3):B(x,.23+j*.4,2.8,2.91,.38,.71,pine)
    human(-3,1.95,.14,0,0,0,2);human(3,2,.51,0,0,0,2)
    if i==26:
     human(-1.44,5.62,2.9,0,0,.43,1);human(1.62,5.16,3.4,0,0,.31,0)
     f.car(5.4,5.66,1.4,True)
  elif i in (11,14):
   for x in [-5.3,0,5.3]:
    B(x,4.3,-3,5,8.6,5,ash,2)
    for y in [1.48,4.28,7.09]:
     for j in [-1,1]:
      B(x+j*1.16,y,-.46,1.58,1.91,.21,ink)
      if i==11:B(x+j*1.16,y-.78,.01,1.98,.16,1.25,steel)
    if i==14:
     B(x,3,.06,4.89,.83,.34,rust,4);B(x,2.54,.36,5,.12,1.47,ash)
     for j in range(9):B(x-2.2+.55*j,2.96,.28,.29,.51,.11,snow)
   f.car(1,3,1.3,True)
  else:
   for x in ([-4,0,4] if i==10 else [0]):
    B(x,1.23,0,3.8,2.46,3.61,blue);B(x,2.56,0,4.18,.16,4,steel,0,.053)
    B(x,1,1.83,1.05,2,.13,ink);B(x+1.17,1.43,1.84,.83,.72,.14,amber if i==10 else ink,4)
    if i==10:
     for j in range(6):B(x-1.47+j*.58,2.91,0,.51,.12,3.15,blue,0,.1)
     crate(x-1.31,0,2.72)
   human(.55,2.87,3.16,0)
   if i==10:f.pylon(-11,-6)
 f.counts=[0,0,0]
 for j,(vao,vb) in enumerate(f.assets):
  f.counts[j]=len(f.pools[j])//20
  if f.pools[j]:vb.write(f.np.array(f.pools[j],'f'))
 k='people' if i in (19,20,21) else ('room' if 2<=i<=8 else 'exterior')
 return f.render(k,2,6)
for i in [1,2,3,4,5,6,7,8,9,10,11,14,17,19,20,21,26]:
 im=Image.frombytes('RGB',(f.W,f.H),scene(i),'raw','RGB',0,-1)
 im.save(f'b{i}.png')
