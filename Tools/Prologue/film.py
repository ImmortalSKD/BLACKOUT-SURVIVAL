from pathlib import Path as P
import os,sys,math,random,moderngl as gl,numpy as np,json,subprocess,time
from pyglm import glm as g
from PIL import Image,ImageFont,ImageDraw
from math import sin,cos,pi
V=g.vec3
C=gl.create_standalone_context()
export='render' in sys.argv
W,H=(1280,720) if export or 'full' in sys.argv else (640,360)
S=json.loads(P('shots.json').read_text());keys=list(S)
noise="""
float hash(vec2 p){vec3 x=fract(p.xyx*vec3(.1031,.1030,.0973));x+=dot(x,x.yzx+33.33);return fract((x.x+x.y)*x.z);}
float n(vec2 p){vec2 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);
return mix(mix(hash(i),hash(i+vec2(1,0)),f.x),mix(hash(i+vec2(0,1)),hash(i+1.),f.x),f.y);}
uniform float t,phase,sun,grid,air,storm,heat;uniform vec3 eye;
vec3 daylight=vec3(.62,.75,.77);
vec3 haze(vec3 d){float r=pow(max(0.,dot(d,normalize(vec3(.31,.12,-1.)))),6.);
return mix(vec3(.037,.106,.189)+r*vec3(.16,.094,.09),daylight*.66+r*vec3(.74,.38,.16),sun);}
"""
geom=C.program(vertex_shader="""#version 330
in vec3 pos,norm; in mat4 mat; in vec4 tint; uniform mat4 vp;
out vec3 P,N,L; flat out vec4 color;
void main(){P=(mat*vec4(pos,1)).xyz;N=normalize(mat3(mat)*norm);L=pos*vec3(length(mat[0].xyz),length(mat[1].xyz),length(mat[2].xyz));color=tint;gl_Position=vp*vec4(P,1);}""",fragment_shader="""#version 330
in vec3 P,N,L;flat in vec4 color;out vec4 o;
"""+noise+"""
void main(){
vec3 d=P-eye;float dist=length(d);d/=dist;
vec3 nor=normalize(N),albedo=color.rgb;int id=int(color.a+.1);
float powered=1.-smoothstep(.0,.045,grid-.5-.003*P.x+.0015*P.z);
float facing=dot(nor,normalize(vec3(.52,.74,-.44)));
vec2 pl=abs(nor.y)>.6?P.xz:vec2(abs(nor.z)>.6?P.x:P.z,P.y);
float rough=n(pl*.96)*.16+n(pl*4.)*.11+hash(floor(pl*62.))*.09;
vec3 direct=(.21+nor.y*.12+rough)*mix(vec3(.34,.52,.78),vec3(.86,.97,1.),sun);
direct+=max(facing,0.)*mix(vec3(.37,.47,.60),vec3(1.45,1.16,.76),sun);
direct+=vec3(.42,.63,.76)*(.13+.23*sun)*pow(1.-abs(dot(d,nor)),4.);
vec3 col=albedo*direct*(.65+.35*smoothstep(.0,1.,P.y));
if(id==1 || id==2){
if(abs(nor.y)<.1){
vec2 uv=vec2((abs(nor.z)>.55?L.x:L.z)*.52,P.y*.31);
vec2 a=fract(uv);
float v=hash(floor(uv)+floor(P.xz*.04));
float mask=step(.12,a.x)*step(a.x,.88)*step(.14,a.y)*step(a.y,.76);
float row=hash(vec2(floor(uv.y),floor(P.x*.05)));
col*=.7+.3*mask;
if(id==1){
vec3 light=mix(vec3(.31,.86,1.55),vec3(2.5,1.43,.59),step(.66,v));
col+=mask*powered*light*step(.46,v+.24*row)*(.15+row*.34+step(.94,v)*1.1);
}else{col*=1.-mask*(.28+.65*v);col*=.32+.84*n(pl*vec2(.15,.035));}
col*=.21+.79*smoothstep(0.,25.,P.y);
}}
if(id==3)col=albedo*powered+col*.035;
if(id==4)col=albedo;
if(id==5)col=albedo*(.15+max(0.,sin(t*31.))*heat*4.);
if(id==6){col*=.59+.38*n(P.xz*vec2(.4,5.));col+=vec3(.09,.145,.17)*pow(1.-abs(d.y),6.)*(.25+.95*rough);}
if(id==7)col=albedo*max(.08,heat);
if(id==8)col=albedo*(.8+.33*sin(11.*t+P.y*5.));
if(id==9)col=albedo*(.1+step(.3,sin(6.*t)));
if(heat>.01)col+=vec3(1.,.38,.095)*albedo*heat*4./(.7+dot(P-vec3(0.,1.,0.),P-vec3(0.,1.,0.)));
float f=1.-exp(-dist*air*(1.45-.65*smoothstep(2.,60.,P.y)));
vec3 fog=haze(d);
col=mix(col,fog,f);
o=vec4(col,1.);
}
""")
quad="""#version 330
out vec2 uv;void main(){uv=vec2((gl_VertexID<<1)&2,gl_VertexID&2);gl_Position=vec4(uv*2.-1.,0,1);}"""
sky=C.program(vertex_shader=quad,fragment_shader="""#version 330
in vec2 uv;out vec4 o;uniform mat4 inv;
"""+noise+"""
void main(){
vec4 l=inv*vec4(uv*2.-1.,1.,1.);
vec3 d=normalize(l.xyz/l.w-eye);
float y=max(0.,d.y);
vec2 p=d.xz/(.18+y)*2.+t*.012;
float cloud=n(p)*.49+n(p*2.13)*.28+n(p*4.5)*.13+n(p*11.)*.075+n(p*23.)*.03;
float rad=distance(d,normalize(vec3(.31,.12,-1.)));
vec3 col=mix(haze(d)*1.35,mix(vec3(.005,.012,.043),vec3(.098,.176,.23),sun),smoothstep(-.05,.60,y));
col*=.7+cloud*.74;
col+=vec3(1.,.73,.4)*(sun*3.8+.54)*(1.-smoothstep(.021,.023,rad)+.33*exp(-14.*rad));
col+=.4*step(.9987,hash(floor(uv*vec2(700.,400.))))*(1.-sun)*smoothstep(.12,.6,y);
o=vec4(col,1.);
}""")
post=C.program(vertex_shader=quad,fragment_shader="""#version 330
in vec2 uv;out vec4 o;uniform sampler2D scene,letters;uniform float fade,logo,title,flash,speck;
"""+noise+"""
void main(){
vec2 q=uv-.5;
float vi=dot(q,q);
vec3 c=textureLod(scene,uv,0.).rgb;
vec3 bloom=textureLod(scene,uv,2.).rgb*.22+textureLod(scene,uv,4.).rgb*.24+textureLod(scene,uv,6.).rgb*.22;
c+=max(vec3(0.),bloom-.081)+flash*vec3(.31,.63,.99);
c*=1.28-vi*1.61;
c=pow(1.-exp(-c*1.28),vec3(.65));
c=max(vec3(0),c-.038);
float rain=0.;
for(int i=0;i<3;i++){
float k=float(i)+1.;
vec2 r=vec2(uv.x-uv.y*.092,uv.y)*vec2(185./k,12./k);
r.y+=t*10.+hash(vec2(floor(r.x),k))*20.;
float s=hash(floor(r)+k);
rain+=step(.87,s)*pow(max(0.,1.-abs(fract(r.x)-s*.69)*3.),7.)*sin(3.14*fract(r.y));
vec2 a=uv*vec2(44.,26.)/k+vec2(-t*.40,-t*.64);
float z=hash(floor(a));
float b=length(fract(a)-.5);
c+=speck*vec3(1.,.43,.11)*step(.87,z)*max(0.,1.-b*19.)*(.6+.4*sin(z*50.+t*3.));
}
c+=storm*rain*.16;
if(title>.5){c=vec3(.017,.034,.042)+speck*c*.2+vec3(.11,.064,.022)*exp(-vi*12.);}
vec4 v=texture(letters,vec2(.5)+(uv-.5)*(1.025-phase*.055));
c=mix(c,v.rgb,v.a*logo);
c+=(hash(gl_FragCoord.xy+t)-.5)*.022;
if(abs(q.y)>.406)c=vec3(0.);
o=vec4(c*fade,1.);}
""")
skyvao=C.vertex_array(sky,[]);postvao=C.vertex_array(post,[])
rtex=C.texture((W,H),4,dtype='f2');rtex.repeat_x=rtex.repeat_y=False
depth=C.depth_renderbuffer((W,H));frame=C.framebuffer(rtex,depth)
display=C.simple_framebuffer((W,H),components=4)
post['scene']=0;post['letters']=1
def make(kind):
 points=[]
 def tri(a,b,c):
  norm=g.normalize(g.cross(b-a,c-a))
  for v in (a,b,c):points.extend([*v,*(v if kind==2 else norm)])
 if kind==0:
  for i in range(3):
   for j in (-.5,.5):
    d=V(0);d[i]=j;u=V(0);u[(i+1)%3]=.5;v=g.cross(d,u)*2
    tri(d-u-v,d+u-v,d+u+v);tri(d-u-v,d+u+v,d-u+v)
 else:
  h=8 if kind==2 else 1
  for i in range(12):
   def at(u,v):
    r=pi*(v/h-.5);a=u*pi/6
    return V(cos(a)*(.5 if h==1 else cos(r)/2),sin(r)/2,sin(a)*(.5 if h==1 else cos(r)/2))
   for j in range(h):
    x,y,z,w=at(i,j),at(i,j+1),at(i+1,j+1),at(i+1,j)
    tri(x,y,z);tri(x,z,w)
    if h==1:tri(x,w,V(0,-.5,0));tri(y,V(0,.5,0),z)
 b=C.buffer(np.array(points,'f'));inst=C.buffer(reserve=80*40000)
 vao=C.vertex_array(geom,[(b,'3f 3f','pos','norm'),(inst,'16f 4f /i','mat','tint')])
 return vao,inst
assets=[make(i) for i in range(3)]
def item(kind,pos,sz,col,flag=0,rot=None):
 m=g.translate(base,V(pos))
 if rot is not None:m=m*rot
 m=g.scale(m,V(sz))
 pools[kind].extend((*m[0],*m[1],*m[2],*m[3],*col,flag))
def B(x,y,z,w,h,d,c,flag=0,angle=0):
 item(0,(x,y,z),(w,h,d),c,flag,g.rotate(angle,V(0,0,1)) if angle else None)
def R(x,y,z,w,h,d,c,flag=0):item(2,(x,y,z),(w,h,d),c,flag)
def T(a,b,r,c,flag=0):
 a,b=V(a),V(b);v=b-a
 if g.length(v)<.001:return
 item(1,(a+b)/2,(r*2,g.length(v),r*2),c,flag,g.mat4_cast(g.quat(V(0,1,0),g.normalize(v))))
def group(x,y,z,rot=0,roll=0,scale=1):
 global base
 origin=base;base=base*g.translate(V(x,y,z))*g.rotate(rot,V(0,1,0))*g.rotate(roll,V(0,0,1))*g.scale(V(scale))
 return origin
def end(b):
 global base
 base=b
U=random.uniform;pick=random.choice
ink=(.032,.047,.058);steel=(.16,.21,.23);ash=(.36,.39,.36);rust=(.45,.18,.073);snow=(.74,.75,.66);blue=(.074,.18,.23);pine=(.14,.20,.13)
aqua=(.3,2.2,3.1);amber=(3.7,1.56,.28);red=(4,.099,.013);ice=(1.7,2.1,2.2)
def skyline(dead=False):
 random.seed(93)
 for i in range(-10,11):
  for j in range(7):
   x=i*24+U(-5,5);z=-j*32-27+U(-6,5)
   if abs(x)<17 and j<4:continue
   h=U(25,116)*(1 if j>0 else .7);w=U(11,21);d=U(14,21)
   if i==1 and j==2:h=147
   c=pick([ink,blue,steel,(.23,.27,.3)])
   B(x,h/2,z,w,h,d,c,2 if dead else 1)
   B(x,h+.5,z,w+.4,1,d+.4,ink)
   B(x,h+2.5,z,w*.55,4,d*.7,c)
   for s in (-1,1):
    B(x+(w/2-.28)*s,h/2,z,.69,h,d+.3,steel)
    if not dead:B(x+(w/2-.28)*s,h*.77,z+d*.5+.21,.24,h*.43,.26,pick([amber,aqua]),3)
   if i%3==0 or h>110:
    T((x,h,z),(x,h+17,z),.23,steel)
    B(x,h+17,z,.6,.72,.6,red,9 if not dead else 0)
   if dead:
    for k in range(5):
     xx=x+U(-w*.45,w*.45)
     B(xx,h+U(0,3),z,U(.4,4),U(1,12),d*.84,c,0,U(-.4,.4))
     T((xx,h,z),(xx+U(-3,3),h+U(6,12),z),.091,ink)
 if not dead:
  for x in [-4,4]:
   B(x,11,-80,5,1.4,240,steel)
   for side in [-1,1]:B(x+side*2.5,11.2,-80,.1,.16,240,amber,3)
   for z in range(-140,40,16):B(x,5.5,z,1,11,2,ink)
def car(x,z,rot,damaged=False):
 col=pick([ash,snow,rust,blue,steel])
 b=group(x,.38 if damaged else 0,z,rot,-.29 if damaged else 0)
 B(0,.6,0,1.92,.68,4.45,col)
 B(0,1.15,-.18,1.68,.75,2.42,ink)
 B(0,1.54,-.18,1.76,.105,2.35,col)
 B(0,.45,2.24,1.94,.17,.12,steel)
 for s in [-1,1]:
  B(.89*s,1.2,0,.057,.66,.095,col)
  B(.63*s,.76,2.24,.52,.2,.07,ice if not damaged else steel,3 if not damaged else 0)
  B(.63*s,.76,-2.24,.5,.17,.07,red if not damaged else rust,3 if not damaged else 0)
  for f in [-1,1]:
   T((s*.7,.39,f*1.46),(s*1.023,.39,f*1.46),.395,ink)
   T((s*1.025,.39,f*1.46),(s*1.04,.39,f*1.46),.183,steel)
 if damaged:B(0,1.23,1.83,1.84,.07,1.13,steel,0,.44)
 end(b)
def rubble(count=320,x=13,z=23):
 for _ in range(count):
  a,b=U(-x,x),U(-z,z);h=U(.02,.31)
  B(a,h*.27,b,h*U(.38,2),h*.58,h*1.3,pick([ink,ash,steel,rust]),0,U(-.69,.69))
def street(dead):
 skyline(dead)
 B(0,-.23,0,360,.42,420,steel,6)
 for s in (-1,1):
  B(s*12,0,-36,10,.28,127,ash)
  for z in range(-90,35,7):B(.14*s,.002,z,.08,.02,4,snow)
  for z in range(-88,35,14):
   T((s*7,0,z),(s*7,8,z),.09,ink);T((s*7,8,z),(s*5,8,z),.093,ink)
   B(s*5,7.91,z,1.6,.13,.34,steel if dead else amber,0 if dead else 3)
  for z in range(-14,30,15):
   B(s*17,23,z,13,46,13,ash if dead else steel,2 if dead else 1)
   for k in range(4):
    B(s*10.31,2,z+3*k-5,.38,4,2.6,ink)
    B(s*10.12,4.4,z+3*k-5,.34,.5,2.7,rust if dead else amber,0 if dead else 3)
 if dead:
  for x,z in [(-3,2),(4,-2),(-4,-12),(2,-19),(5,-28),(1,-33),(-5,11),(1,-40)]:car(x,z,U(-1.6,1.6),True)
  rubble(730,10,41)
  for s in (-1,1):
   for k in range(48):B(s*U(5.5,10),U(-.5,.75),U(-37,13),U(.35,3),U(.2,2),U(1,5),pick([steel,ash,ink]),0,U(-1.4,1.4))
  T((3,0,-7),(7,6,-7),.18,steel);T((7,6,-7),(-.8,4,-7),.13,steel)
  for j in range(3):
   B(.35+j*1.28,4.1+j*.3,-7,.88,1.33,.41,ink,0,.24)
   for i in range(3):R(.35+j*1.28,3.75+j*.3+i*.35,-6.78,.23,.23,.1,rust if i==2 else steel)
def cable(a,b,r,sag):
 old=V(a)
 for i in range(1,13):
  v=g.mix(V(a),V(b),i/12)-V(0,sag*sin(i*pi/12),0)
  T(old,v,r,ink);old=v
def pylon(x,z,damaged=False):
 b=group(x,0,z,0,-.38 if damaged else 0)
 for k in range(7):
  w,h=4-.48*k,4*k
  for s in (-1,1):
   for f in (-1,1):
    T((s*w,h,f*w),(s*(w-.48),h+4,f*(w-.48)),.128,steel)
    T((s*w,h,f*w),(-s*(w-.48),h+4,f*(w-.48)),.069,steel)
    T((s*w,h,f*w),(s*(w-.48),h+4,-f*(w-.48)),.069,steel)
    T((s*w,h,f*w),(-s*w,h,f*w),.08,ink)
 for h in [17,22,27]:
  for s in (-1,1):
   T((s*1.2,h,0),(s*7,h,0),.18,steel);T((s*1.2,h+2.2,0),(s*7,h,0),.128,steel)
   T((s*7,h,0),(s*7,h-1.46,0),.27,ink)
 end(b)
def plant(dead=False):
 B(0,-.4,0,500,.77,500,steel,6)
 for x,z in [(-31,-50),(-64,-67),(41,-84)]:
  for h in range(0,66,2):T((x,h,z),(x,h+2,z),9+((h-40)/15)**2,ash if h<60 else steel)
  for i in range(38):
   a=i*pi/19
   T((x+cos(a)*17,0,z+sin(a)*17),(x+cos(a+.24)*15,10,z+sin(a+.24)*15),.62,steel)
 for i in range(4):
  x=i*7+6
  for j in range(10 if not dead else 5+i):T((x,j*7,-64),(x,j*7+7,-64),2-j*.09,rust if j%2 else ash)
  if not dead:B(x,70,-64,.91,.69,.89,red,9)
 for z in (-41,-28,-18):
  B(0,7,z,73,14,8,steel,2 if dead else 1)
  for k in range(-18,19):B(k*2,7,z+4,.36,15,.45,ash)
  for k in range(-6,7):T((k*5,14,z),(k*5,17,z),1.21,ink)
 for x in (-18,21):
  for z in (-90,-45,0,45):
   pylon(x,z,dead and z==0)
   if z==45:continue
   for y in [15.5,20.5,25.5]:
    for s in (-1,1):cable((x+s*7,y,z),(x+s*7,y,z+45),.065,3.7 if not dead else 9)
 for i in range(-5,6):
  for j in [-10,2,14]:
   B(i*5,2.3,j,4,4.6,3,blue)
   for k in (-1,0,1):
    T((i*5+k,4.6,j),(i*5+k,7,j),.21,ink)
    for h in range(5):T((i*5+k,4.9+h*.42,j),(i*5+k,5+h*.42,j),.39,steel)
    B(i*5+k,3.81,j+1.52,.6,.21,.12,amber if not dead else rust,3 if not dead else 0)
def hall(hospital,dead):
 B(0,-.13,-10,10,.26,48,ash if hospital else steel,6);B(0,4.4,-10,10,.38,48,steel)
 for z in range(-28,11,4):
  B(0,4.17,z,2.24,.08,.66,(.43,.51,.52) if dead else ice,0 if dead else (3 if hospital else 4))
  B(0,3.95,z-1.86,9,.41,.36,ink)
  for side in [-1,1]:
   B(side*4.2,2,z,.42,5,4.12,ash if hospital else steel)
   B(side*3.97,1.2,z,.14,.38,4.1,blue if hospital else rust)
   B(side*3.88,1.46,z,.24,2.93,1.8,ink)
   B(side*3.73,1.46,z,.1,2.7,1.54,blue if hospital else steel)
   B(side*3.67,1.9,z,.05,.82,1.15,ink)
   if not hospital:
    B(side*3.38,2,z-1.86,.62,4,.49,ink);B(side*3.01,2,z-1.86,.16,2.3,.12,amber,4)
    for j in range(3):T((side*(2+j*.4),3.6,z-2),(side*(2+j*.4),3.6,z+2),.146,rust if j==0 else steel)
 if hospital:
  B(0,2,-23,9,4,.5,blue)
  for z,x,angle in [(1,-1.65,.57),(-6,2,.24),(-13,-2.51,.1)]:
   b=group(x,0,z,angle)
   for side in [-1,1]:
    for f in (-1,1):
     T((side*.43,.16,f*.85),(side*.43,.88,f*.85),.04,steel);R(side*.43,.12,f*.85,.14,.25,.25,ink)
     T((side*.48,.82,f*1.06),(side*.48,1.23,f*1.06),.03,steel)
    T((side*.48,1.23,-1.06),(side*.48,1.23,1.06),.03,steel)
   B(0,.88,0,.98,.16,2.21,steel);B(0,1,0,.91,.17,2.1,snow);R(0,1.13,-.76,.65,.17,.44,ash)
   T((.54,0,-1),(.54,2.32,-1),.023,steel);B(.47,2.03,-1,.22,.33,.13,snow)
   end(b)
  B(.2,3.36,-3,2.93,.8,.3,blue)
  B(.2,3.36,-2.83,.19,.69,.04,ice,3 if not dead else 4);B(.2,3.36,-2.82,.69,.19,.04,ice,3 if not dead else 4)
  if dead:
   rubble(300,4,16)
   for i in range(90):B(U(-3,3),.014,U(-12,6),.26,.021,.31,snow)
   B(-1,3.48,-6,3,.18,.8,steel,0,-.47)
   for z in (-10,-3,5):B(0,4.12,z,1,.13,.18,red,9)
 else:
  B(0,2,-9,9,6,1,ink)
  for j in range(6):
   r=2.08-j*.19
   T((0,2.08,-8.52+j*.14),(0,2.08,-8.39+j*.14),r,steel if j%2==0 else ink)
  for i in range(12):
   a=i*pi/6
   B(1.78*cos(a),2.08+1.78*sin(a),-7.64,.17,.43,.29,amber if i%3==0 else ash,4 if i%3==0 else 0,a)
  B(0,2.08,-7.53,.09,2.92,.03,aqua,4);B(0,3.97,-7.53,.42,.18,.21,red,9)
  B(0,2,-32,10,5,.4,ink)
def human(x,z,rot,t,walk=0,lean=0,kind=0,y=0):
 global base
 b=group(x,y,z,rot);coat=[pine,rust,ink,blue,snow][kind];skin=(.43,.23,.145)
 sway=.021*sin(t*5)*walk
 for s in [-1,1]:
  h=s*sin(t*4)*walk
  ankle=(s*.117,.117+.12*max(0,-s*cos(t*4))*walk,h*.31)
  knee=(s*.122,.507+sway,.06+.162*h+.088*lean)
  hip=(s*.097,.918+sway,0)
  T(hip,knee,.104,ink);T(knee,ankle,.084,steel if kind==1 else ink)
  R(*knee,.207,.223,.2,ink);R(ankle[0],ankle[1]-.049,ankle[2]+.048,.206,.15,.315,ink)
 base=base*g.translate(V(0,.9+sway,0))*g.rotate(lean+.013*sin(t*2),V(1,0,0))
 R(0,.297,0,.493,.719,.36,coat);R(0,.072,0,.449,.31,.353,coat)
 B(0,.07,0,.465,.082,.35,ink);R(0,.53,0,.533,.24,.334,coat)
 for s in [-1,1]:
  h=-s*sin(t*4)*walk
  shoulder=(s*.234,.512,0);elbow=(s*.297,.226,.063+h*.14);wrist=(s*.23,-.03,.13+h*.22+lean*.335)
  T(shoulder,elbow,.1,coat);R(*shoulder,.211,.207,.217,coat);R(*elbow,.182,.206,.188,coat)
  T(elbow,wrist,.077,coat);R(*wrist,.135,.161,.122,ink)
  T((s*.145,.61,.04),(s*.154,.19,.147),.036,ink)
 R(0,.735,.053,.29,.344,.279,skin);R(0,.762,-.029,.344,.377,.331,ink if kind==2 else coat)
 R(0,.6,.035,.39,.178,.39,ink);B(0,.767,.179,.222,.061,.039,ink)
 B(0,.31,-.228,.402,.50,.207,ink);B(0,.31,-.319,.34,.375,.124,steel if kind!=1 else rust)
 for j in [-.11,.11]:B(j,.31,-.389,.047,.441,.029,ink)
 B(0,.35,-.41,.115,.052,.035,amber if kind!=2 else steel,4 if kind!=2 else 0)
 end(b)
def crate(x,y,z,size=1):
 b=group(x,y,z,0,0,size)
 B(0,.36,0,1,.72,.73,pine)
 for j in (-1,1):
  B(j*.31,.38,0,.069,.78,.77,ink);B(0,.36+j*.31,0,1.04,.107,.81,steel)
 B(0,.37,.384,.37,.205,.012,snow);end(b)
def basecamp():
 skyline(True);B(0,-.2,0,250,.4,220,steel,6);rubble(180,9,8)
 for x,z,h in [(-4,-4,1),(4,-3,-1),(-7,2,1)]:
  b=group(x,0,z,h*.33)
  B(0,1.25,0,4,2.5,3,blue);B(0,2.64,0,4.53,.15,3.61,steel,0,.044*h)
  for i in range(24):B(-1.96+i*.169,1.22,1.52,.08,2.45,.08,steel)
  B(0,1,1.58,1.34,2,.17,ink);B(.13,1.33,1.68,.85,.54,.1,amber,4);end(b)
 cable((-5,4,-4),(5,4,-4),.026,1.23)
 for x in [-5,5]:T((x,0,-4),(x,4,-4),.059,steel)
 for x in range(-5,6):R(x,3.9-1.23*sin((x+5)*pi/10),-4,.105,.169,.1,amber,4)
 for z in [0,.8,1.6]:crate(-2.9,0,z)
 crate(-2.9,.79,.79)
 for j in range(8):T((0,j*.103,0),(0,j*.103+.103,0),.413 if j%3==1 else .39,ink if j%3 else rust)
 for i in range(5):
  x=1.75+i*.24
  T((x,.012,1.32),(x,.42,1.32),.091,blue if i<3 else ash);T((x,.42,1.32),(x,.475,1.32),.05,snow)
 crate(2.4,0,.25,1.28);crate(3.72,0,.44)
def panel():
 B(0,1.82,-.27,10,5,.3,ink)
 for x in range(-4,5):
  B(x,1.5,0,.95,3.81,.27,steel)
  for i in range(15):
   y=.22+.18*i;B(x,y,.16,.883,.161,.09,ink)
   for j in range(7):B(x-.372+j*.108,y,.218,.054,.029,.03,pick([aqua,red,amber,steel]),pick([3,3,5,0]))
  for j in range(3):cable((x-.3+j*.24,2.86,.34),(x+.46,1.24+j*.36,.49),.017,.41)
def receiver():
 B(0,-.1,0,9,.2,8,steel)
 B(0,.43,0,1.74,.84,.53,pine);B(0,.44,.26,1.62,.73,.08,ink)
 for j in range(18):B(-.405,.134+j*.035,.31,.665,.019,.035,steel)
 B(.357,.596,.311,.756,.244,.03,amber,4)
 for j in range(31):B(.012+j*.023,.633,.33,.005,.021 if j%5 else .066,.02,ink)
 for x in [.12,.344,.6]:
  T((x,.257,.28),(x,.257,.4),.089,steel);B(x,.29,.41,.014,.082,.01,snow)
 T((.56,.76,0),(1.27,2.22,0),.014,ash)
 B(.46,.609,.34,.017,.23,.02,red,4);R(-.11,.773,.32,.036,.036,.035,red,9)
 for x in [-.6,.6]:T((x,.82,0),(x,1.04,0),.035,ink)
 T((-.6,1.04,0),(.6,1.04,0),.04,ink)
 for i in range(30):
  B(U(-5,5),1.5,U(-6,-3),U(.3,2),U(2,8),.4,ink)
  B(U(-5,5),U(.05,2),-2.9,.05,.05,.05,red,9)
def letters(k):
 im=Image.new('RGBA',(1920,1080));draw=ImageDraw.Draw(im)
 def line(txt,x,y,size,font='arialbd',c='#f4f2e8',align='mm'):
  draw.text((x,y),txt,font=ImageFont.truetype('C:/Windows/Fonts/'+font+'.ttf',size),fill=c,anchor=align,stroke_width=1,stroke_fill='#282f33')
 if k=='title':
  line('BLACKOUT',960,495,318,'impact')
  draw.rectangle((355,678,1565,685),fill='#e78843')
  line('S U R V I V A L     /     S T R A T E G Y',960,746,31,c='#efa058')
  random.seed(222)
  for i in range(3500):
   x=random.randint(336,1570);y=random.randint(346,646)
   draw.rectangle((x,y,x+random.randint(1,5),y+random.randint(0,2)),fill=(0,0,0,0))
 elif k in ('city','ruin'):
  line('2049' if k=='city' else '2051',175,651,188,'impact',align='lm')
  draw.rectangle((181,771,560,777),fill='#f29646')
  line('R E L A Y    W A R D' if k=='city' else 'T W O   Y E A R S   L A T E R',181,821,27,align='lm')
 elif k=='radio':line('E M E R G E N C Y    /    0 9',166,218,29,c='#f29b54',align='lm')
 elif k=='tunnel':line('R E L A Y    /    0 9',167,791,34,align='lm')
 tex=C.texture(im.size,4,im.tobytes('raw','RGBA',0,-1));tex.build_mipmaps();return tex
fonts={k:letters(k) for k in ['title','city','ruin','radio','tunnel','none']}
def setup(k):
 global pools,base,counts
 pools=[[],[],[]];base=g.mat4(1);random.seed(12)
 if k in ('city','night','wave','dark','ruin','alone'):
  skyline(k in ('ruin','alone'));B(0,-.1,0,600,.2,600,ink,6)
  if k=='alone':
   B(0,34.8,0,18,.4,10,steel);B(-4,35.31,-4,4,.62,.54,ash)
   for i in range(70):B(U(-5,5),35,U(-4,4),U(.04,.29),U(.05,.22),.17,ash,0,U(-1,1))
 elif k in ('avenue','stop','road','wreck','hostile','hostile2'):street(k not in ('avenue','stop'))
 elif k in ('plant','plantoff','deadplant'):plant(k=='deadplant')
 elif k in ('ward','hospital','tunnel','door'):hall(k in ('ward','hospital'),k=='hospital')
 elif k in ('fault','power'):panel()
 elif k=='radio':receiver()
 elif k in ('camp','campwide','search'):basecamp()
 counts=[]
 for i,(vao,vb) in enumerate(assets):
  counts.append(len(pools[i])//20)
  if pools[i]:vb.write(np.array(pools[i],'f'))
def render(k,sec,length):
 global pools,base
 pools=[[],[],[]];base=g.mat4(1);random.seed(21)
 t=sec;p=t/length;q=1-p
 sun=0;grid=-1;air=.006;rain=heat=speck=flash=0;fov=48
 eye=(0,1,8);aim=(0,1,0);fade=min(1,t*4,(length-t)*4);logo=min(1,t*.95,(length-t)*1.7)
 if k=='room':eye=(2.3,4.3,10);aim=(0,1.36,-.6);sun=.46;air=.021;heat=.25
 elif k=='people':eye=(.11,1.27,3.89);aim=(0,.91,0);sun=.78;heat=.32
 elif k=='exterior':eye=(5,4,14);aim=(0,1.7,0);sun=.63;air=.019
 elif k in ('city','wave','ruin','dark','night'):
  eye=(-17+30*p,58+12*p,58-30*p);aim=(7,53,-88);air=.0049
  if k=='city':fade=min(fade,t*.7);sun=.063;logo=min(logo,max(0,5-t))
  if k=='night':eye=(21-p*11,40-p*8,45-p*25);aim=(0,51,-71)
  if k=='wave':grid=p*1.55-.21
  if k=='dark':grid=3;eye=(-13+p*8,27,39-p*11);aim=(0,44,-30);fade=min(fade,max(0,(length-t-1.4)/1.77));rain=.52
  if k=='ruin':sun=.8;rain=.41;air=.0049;fade=min(fade,t*.84);logo=min(logo,max(0,5.6-t))
 elif k in ('avenue','stop','road','wreck','hostile','hostile2'):
  eye=(-1.1+p*2,1.6+2*p,17-p*10);aim=(0,5,-17)
  if k in ('avenue','stop'):
   if k=='stop':grid=p*2;eye=(2,1,18-p*1.5);aim=(-1,2,-4)
   for i in range(10):
    off=t*11 if k=='avenue' else 8*(1-math.exp(-2*t))
    car(2,((i*12+off)%120)-90,0);car(-2,((i*12-off)%120)-90,pi)
  else:
   sun=.71;rain=1;air=.021
   if k=='road':eye=(1.4-p,1.2+p,12-p*6);aim=(-.5,2.6,-8)
   if k=='wreck':eye=(-.17,p+.55,5.54);aim=(-3,.87,2)
   if 'hostile' in k:
    sun=.17;eye=(1-.66*p,1.12,8.25-1.5*p);aim=(0,1.24,0);fov=39
    for x in [-1,0,1.3]:human(x,-abs(x)*1.8+t*.5,.0,t+x,.72,.071,2)
    if k=='hostile2':human(-.8,3.5,pi,t,0,0,0)
 elif k in ('plant','plantoff','deadplant'):
  eye=(-7+p*16,9+10*p,38-p*13);aim=(-1,24,-25);air=.0061
  if k=='plant':sun=.18
  if k=='plantoff':grid=p*1.7;eye=(4,9,28-p*5);aim=(16,20,-25)
  if k=='deadplant':sun=.87;eye=(-30+9*p,18,35-p*6);aim=(0,19,-20);rain=.59
 elif k in ('fault','power'):
  eye=(1.1-p*.77,1.33,1.29+p*.8);aim=(0,1.56,.21);air=.033;heat=.14
  if k=='fault':
   grid=p*1.7-.48;fl=max(0,sin(t*4.1))**12;flash=fl*.33;heat+=fl*.23;speck=1
   for j in range(35):
    u=(t*2+j*.27)%1
    B(.23+u*U(-.98,.99),1.91+u*U(-1.1,.8)-u*u,.58+u*.41,.007,.068,.008,amber,4,U(-2,2))
  else:grid=1-p*1.1
 elif k in ('ward','hospital'):
  eye=(.49-.82*p,1.47,7-p*3.5);aim=(-.21,1.74,-4);air=.036
  if k=='ward':grid=p*1.16
  else:sun=.28;heat=.33
 elif k=='radio':eye=(-1.32+p*.91,.81,1.89-p*.24);aim=(0,.49,0);heat=.43;air=.015
 elif k in ('door','tunnel'):
  eye=(0,1.49,8-6*p if k=='tunnel' else 1-5.5*p);aim=(0,2,-8);air=.029;fov=54
  if k=='door':fade=min(fade,max(0,length-t-.31))
 elif k in ('search','camp','campwide'):
  eye=(-1+2*p,2.1,5);aim=(0,1,0);heat=1.2+.13*sin(t*8);air=.033;speck=.5
  human(-1.14,0,1.49,t,0,.07,1);human(.91,-.43,-1.32,t,0,.1,3)
  human(2.3,1.89,pi,t,0,.69+.27*sin(t*1.81),0)
  if k=='search':eye=(4.3+p*.42,1.66,3.47-p*.77);aim=(2.13,.83,1.34);sun=.61;rain=.54;speck=0
  if k=='campwide':eye=(7-4*p,4+p,10-p);aim=(0,1,0)
  for j in range(12):
   a=j*pi/6;R(.18*cos(a),.9,.18*sin(a),.19,.46+.32*sin(t*8+j*4),.19,amber,8)
 elif k=='alone':
  human(0,-2,pi-.11,t,0,0,0,35);eye=(-.94+1.82*p,36.07+.31*p,2.7-.89*p);aim=(0,36.21,-2);sun=.64;air=.0075;rain=.51
 elif k=='title':
  logo=min(1,t*1.74);speck=1;fade=min(fade,(length-t)*.69)
 vp=g.perspective(g.radians(fov),W/H,.05,900.)*g.lookAt(V(eye),V(aim),V(0,1,0))
 uniforms=dict(t=t,phase=p,sun=sun,grid=grid,air=air,eye=eye,storm=rain,heat=heat,flash=flash,fade=fade,logo=logo,title=float(k=='title'),speck=speck)
 for prog in [geom,sky,post]:
  for name,value in uniforms.items():
   if name in prog:prog[name].value=value
 geom['vp'].write(vp);sky['inv'].write(g.inverse(vp))
 frame.use();frame.clear();C.disable(gl.DEPTH_TEST);skyvao.render(vertices=3);C.enable(gl.DEPTH_TEST)
 for i,(vao,vb) in enumerate(assets):
  count=counts[i]+len(pools[i])//20
  if pools[i]:vb.write(np.array(pools[i],'f'),offset=counts[i]*80)
  if count:vao.render(instances=count)
 C.disable(gl.DEPTH_TEST);display.use();rtex.build_mipmaps(max_level=6);rtex.use(0);fonts.get(k,fonts['none']).use(1)
 postvao.render(vertices=3)
 return display.read(components=3,alignment=1)
if __name__=='__main__':
 st=time.time()
 if export:ff=subprocess.Popen('ffmpeg -loglevel error -y -f rawvideo -pix_fmt rgb24 -video_size 1280x720 -framerate 24 -i - -vf vflip,scale=out_color_matrix=bt709 -colorspace bt709 -color_primaries bt709 -color_trc bt709 -an -c:v libx264 -threads 5 -preset veryfast -profile:v baseline -level:v 3.1 -pix_fmt yuv420p -crf 19 -maxrate 3600k -bufsize 4800k -g 48 -movflags +faststart PrologueCompat.mp4'.split(),stdin=subprocess.PIPE)
 for k,nxt in zip(keys,keys[1:]):
  if len(sys.argv)>1 and not export and 'all' not in sys.argv and k not in sys.argv:continue
  setup(k);length=S[nxt]-S[k]
  if export:
   for frameid in range(round(S[k]*24),round(S[nxt]*24)):ff.stdin.write(render(k,max(0,frameid/24-S[k]),length))
  else:Image.frombytes('RGB',(W,H),render(k,length*.43,length),'raw','RGB',0,-1).save(k+'.png')
  print(k,round(time.time()-st,2),flush=True)
 if export:ff.stdin.close();assert ff.wait()==0
