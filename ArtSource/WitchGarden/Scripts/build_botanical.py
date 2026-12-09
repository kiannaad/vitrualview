exec(compile(open('E:/UnityProgram/VirtualView/ArtSource/WitchGarden/Scripts/garden_lib.py',encoding='utf-8-sig').read(),'garden_lib.py','exec'))
pink=material('sakura blush',(.74,.23,.57),0,.4,.06)
lilac=material('wisteria lavender',(.42,.16,.65),0,.41,.06)
pale=material('sakura pearl',(.9,.52,.79),0,.36,.04)
bark=material('star tree violet bark',(.17,.075,.12),0,.65)
amber=material('living golden sap',(1,.37,.065),.2,.28,2)
sunpetal=material('sunlily ivory gold',(1,.63,.2),0,.38,.2)
def petal(name,origin,a,length,width,height,mat,down=False):
    o=Vector(origin);rad=Vector((cos(a),sin(a),0));side=Vector((-sin(a),cos(a),0));vs=[]
    for i in range(21):
        t=i/20;r=length*(.1*t+.9*sin(t*pi/2));z=height*sin(pi*t*.85)-height*.18*t**9
        if down:z=-length*t*.8
        for j in range(7):
            u=(j-3)/3;w=width*sin(pi*t)**.7
            vs.append(tuple(o+rad*r+side*w*u+Vector((0,0,z+.04*length*u*u*sin(pi*t)))))
    fs=[(i*7+j,i*7+j+1,i*7+j+8,i*7+j+7) for i in range(20) for j in range(6)]
    ob=mesh(name,vs,fs,mat);so=ob.modifiers.new('Petal membrane','SOLIDIFY');so.thickness=.0008;return ob
collection('WG_06_Sunlily')
tube('Sunlily stem',[(0,0,0,1),(.035,0,.2,.9),(-.025,.008,.45,.8),(.025,0,.69,.65),(.025,0,.79,.4)],.014,green)
for j in range(6):
    a=j*pi/3
    petal('Recurved lily petal',(.025,0,.77),a,.24,.065,.19,sunpetal)
    leaf('Lily green sepal',(.025,0,.735),(.025+.1*cos(a),.1*sin(a),.8),.021,green)
    end=(.025+.045*cos(a),.045*sin(a),.94+(j%2)*.025)
    tube('Lily stamen',[(.025,0,.78),(.025+.035*cos(a),.035*sin(a),.87),end],.002,lightmat)
    sphere('Lily pollen anther',end,(.005,.008,.014),gold,16)
tube('Lily pistil',[(.025,0,.78),(.012,.008,.98)],.003,green)
sphere('Lily stigma',(.012,.008,.98),(.01,.01,.006),lightmat,16)
for j in range(6):
    z=.13+j*.085;a=pi*(j%2)+j*.18
    st=(.015*cos(z*10),0,z)
    leaf('Lanceolate lily leaf',st,(st[0]+.22*cos(a),.22*sin(a),z+.075),.035,green)
tube('Bud pedicel',[(0,0,.57),(.11,.015,.7),(.15,.015,.79)],.006,green)
bud=sphere('Unopened lily bud',(.16,.015,.815),(.025,.022,.075),sunpetal);bud.rotation_euler.y=.5
for j in range(3):
    a=j*2*pi/3;leaf('Bud calyx',(.145,.015,.755),(.16+.025*cos(a),.015+.025*sin(a),.84),.01,green)
packref('06-金色星光百合')

collection('WG_07_Wisteria')
tube('Woody hanging branch',[(-.48,0,1.24,1),(-.2,.015,1.2,.85),(.13,-.025,1.14,.7),(.45,0,1.27,.4)],.035,wood)
for k,(x,length) in enumerate([(-.3,.7),(0,1.05),(.32,.62)]):
    top=1.17;tube('Raceme supporting stem',[(x,0,top),(x+.02,0,top-length*.5),(x-.01,.015,top-length)],.004,green)
    for j in range(17):
        t=j/17;z=top-.06-length*t;s=.045*(1-t*.67)
        for side in range(3):
            a=side*2*pi/3+j*.8
            pos=(x+.05*(1-t)*cos(a),.05*(1-t)*sin(a),z)
            petal('Wisteria standard petal',pos,a,s*1.6,s,.04*(1-t*.6),pale if j%3==0 else lilac,True)
            for da in [-.7,.7]:petal('Wisteria wing petal',pos,a+da,s,s*.65,.02,pink,True)
            sphere('Wisteria pale throat',pos,(.006,.006,.009),lightmat,12)
for j in range(13):
    x=-.48+j*.075;s=1 if j%2==0 else -1
    leaf('Wisteria leaf',(x,0,1.22),(x+.1,s*.16,1.2),.06,green)
    tube('Leaf petiole',[(x,0,1.22),(x+.04,s*.07,1.21)],.003,green)
for s in [-1,1]:tube('Curled wisteria tendril',[(s*.35,0,1.2),(s*.55,0,.99),(s*.57,.01,.84),(s*.48,.02,.86),(s*.5,.01,.91)],.003,green)
packref('07-紫藤模块')

collection('WG_02_StarTree')
# Three intertwined, tapering trunk strands form the asymmetrical trunk silhouette.
for strand in range(3):
    pts=[]
    for i in range(13):
        t=i/12;a=t*4+strand*2*pi/3;r=.17+.08*(1-t)
        pts.append((r*cos(a)+.22*sin(t*3),r*sin(a),t*3.2,.95-.65*t))
    tube('Twisted trunk strand',pts,.32,bark)
for j in range(17):
    a=j*2*pi/11
    tube('Exposed buttress root',[(.2*cos(a),.2*sin(a),.6,1),(.55*cos(a+.1),.55*sin(a+.1),.18,.7),(1.1*cos(a),1.1*sin(a),.035,.35),(1.5*cos(a+.12),1.5*sin(a+.12),0,.03)],.19,bark)
ends=[]
for j in range(10):
    a=j*2*pi/10+.15;base=Vector((.15,.02,1.8+j%3*.2))
    b=Vector((1.5*cos(a),1.5*sin(a),3.3+(j%3)*.35));c=Vector((2.7*cos(a+.12),2.7*sin(a+.12),4.1+(j%3)*.45))
    tube('Primary bough',[(*base,1),(*b,.65),(*c,.24)],.21,bark)
    for k in range(3):
        aa=a+(k-1)*.38;d=Vector(((3.05+.3*(k%2))*cos(aa),(3.05+.3*(k%2))*sin(aa),4.55+(j%3)*.47+.12*k))
        tube('Secondary bough',[(*b.lerp(c,.5),1),(*c.lerp(d,.45),.55),(*d,.12)],.085,bark)
        for m in range(3):
            ae=aa+(m-1)*.19;end=d+Vector((.55*cos(ae),.55*sin(ae),.1+.17*m))
            tube('Blossom bearing twig',[(*c.lerp(d,.75),1),(*d,.65),(*end,.06)],.024,bark);ends.append(end)
for j in range(8):
    a=j*pi/4
    tip=Vector((1.4*cos(a),1.4*sin(a),5.75+.25*sin(j*2)))
    tube('Upright crown leader',[(.15,0,2.9,1),(.4*cos(a),.4*sin(a),4.4,.5),(*tip,.05)],.105,bark)
    for k in range(3):ends.append(tip+Vector((.35*cos(a+k),.35*sin(a+k),k*.12)))
# Hand-shaped flower geometry is aggregated into three material meshes, preserving individual petals.
batch=[([],[]) for _ in range(3)]
for end in ends:
    for k in range(140):
        p=end.copy()
        if k%3==0:
            p.x*=random.uniform(.6,.9);p.y*=random.uniform(.6,.9);p.z+=random.uniform(.0,.4)
        p+=Vector((random.uniform(-.6,.6),random.uniform(-.55,.55),random.uniform(-.3,.4)))
        size=random.uniform(.095,.14);vs,fs=batch[k%3];q=Vector((random.uniform(-.5,.5),random.uniform(-.5,.5),1)).to_track_quat('Z','Y')
        for pet in range(5):
            a=pet*2*pi/5;idx=len(vs)
            for r,ang,z in [(0,a,0),(.7,a-.37,.12),(1,a-.2,.2),(1.08,a,.16),(1,a+.2,.2),(.7,a+.37,.12)]:vs.append(tuple(p+q@Vector((size*r*cos(ang),size*r*sin(ang),size*z))))
            fs.append(tuple(idx+i for i in range(6)))
for i,(vs,fs) in enumerate(batch):
    ob=mesh('Individual five petal blossoms %d'%i,vs,fs,[pink,lilac,pale][i]);so=ob.modifiers.new('Two sided petal','SOLIDIFY');so.thickness=.0007
for strand in range(2):
    tube('Spiralling luminous sap',[(.55*cos(i/40*4*pi+strand*pi),.55*sin(i/40*4*pi+strand*pi),.12+i/40*2.6) for i in range(41)],.018,amber)
for j in range(7):
    a=j*2*pi/7;r=2.4;z=3.9+(j%3)*.2
    tube('Star pendant suspension',[(r*cos(a),r*sin(a),z), (r*cos(a),r*sin(a),z-.45)],.008,gold)
    crystal('Hanging violet star crystal',(r*cos(a),r*sin(a),z-.68),.075,.23,lilac)
    ring('Pendant gold girdle',(r*cos(a),r*sin(a),z-.58),.075,.006,gold)
packref('02-星辉树')

collection('WG_04_FloatingIsland')
rock=material('floating amethyst shale',(.23,.19,.28),0,.83)
grass=material('island moss',(.18,.25,.065),0,.85)
n=48;levels=[(5,0),(5.06,-.28),(4.45,-1),(3.35,-2.1),(2.1,-3.2),(.8,-4.2),(.06,-4.8)]
vs=[]
for row,(r,z) in enumerate(levels):
    for j in range(n):
        a=j*2*pi/n;rr=r*(1+(.045 if row>0 else .012)*sin(j*2.7+row*1.4));zz=z+(0 if row==0 else .17*sin(j*3.1+row))
        vs.append((rr*cos(a),rr*sin(a),zz))
fs=[]
for row in range(len(levels)-1):
    for j in range(n):
        a=row*n+j;b=row*n+(j+1)%n;fs.extend([(a,b,a+n),(b,b+n,a+n)])
island=mesh('Fractured tapering island bedrock',vs,fs,rock)
for p in island.data.polygons:p.use_smooth=False
cylinder('Planar moss walking surface',(0,0,-.025),4.98,.05,grass,96)
# Flat, separated hexagonal paving, usable as a navigation surface.
for row in range(-5,6):
    for col in range(-6,7):
        x=col*.7+(row%2)*.35;y=row*.61
        if x*x+y*y<4.5**2:
            o=cylinder('Individual island paving stone',(x,y,.015+random.uniform(0,.006)),.39,.055,stone,6);bevel(o,.022,2)
for j in range(48):
    a=j*2*pi/48;o=box('Island perimeter coping',(4.96*cos(a),4.96*sin(a),.045),(.63,.24,.21),stone,.025);o.rotation_euler.z=a+pi/2
for j in range(22):
    a=j*2*pi/22;r=4.92;length=random.uniform(.8,2.5)
    pts=[((r-.08*t)*cos(a+.035*sin(t*6)),(r-.08*t)*sin(a+.035*sin(t*6)),-length*t) for t in [i/8 for i in range(9)]]
    tube('Trailing cliff ivy',pts,.022,green)
    for k in range(8):
        t=k/8;start=Vector(pts[k]);end=start+Vector((.18*cos(a+(k%2-.5)),.18*sin(a+(k%2-.5)),-.2))
        leaf('Hanging ivy blade',start,end,.1,green)
packref('04-浮岛')
# Bring the existing detailed moonbell into the shared library without regenerating it.
if not bpy.data.collections.get('WG_05_Moonbell'):
    col=bpy.data.collections.new('WG_05_Moonbell');scene.collection.children.link(col)
    src=bpy.data.objects.get('Moonbell_Game_Sway')
    if src is None:
        with bpy.data.libraries.load('E:/UnityProgram/VirtualView/ArtSource/Moonbell/Moonbell_v01.blend',link=False) as (available,loaded):loaded.objects=['Moonbell_Game_Sway']
        src=loaded.objects[0]
    if src:
        cp=src.copy();cp.data=src.data.copy();col.objects.link(cp);cp.hide_set(False);cp.hide_render=False
show('WG_02_StarTree',render=False);save();print('BOTANICAL AND ISLAND BUILT')

