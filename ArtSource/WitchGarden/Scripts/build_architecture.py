exec(compile(open('E:/UnityProgram/VirtualView/ArtSource/WitchGarden/Scripts/garden_lib.py',encoding='utf-8-sig').read(),'garden_lib.py','exec'))
banner_mat=material('plum velvet',(.24,.075,.32),0,.65)
def banner(name,center,w,h):
    x,y,z=center
    vs=[(x-w/2,y,z),(x+w/2,y,z),(x+w/2,y-.025,z-h*.72),(x,y-.04,z-h),(x-w/2,y-.025,z-h*.72)]
    ob=mesh(name,vs,[(0,1,2,3,4)],banner_mat);s=ob.modifiers.new('Woven thickness','SOLIDIFY');s.thickness=.008
    tube(name+' gold hem',vs+[vs[0]],.008,gold)
    tube(name+' golden stem',[(x,y-.048,z-h*.74),(x,y-.048,z-h*.32),(x+.015,y-.048,z-h*.18)],.006,gold)
    for j in range(3):
        zz=z-h*(.33+j*.12)
        for sign in [-1,1]:leaf('Banner embroidered leaf',(x,y-.052,zz-.025),(x+sign*w*.22,y-.052,zz+.05),w*.065,gold)
    return ob
def dome(name,r,z,height,mat,radial=48,rows=16,top=.0):
    vs=[]
    for i in range(rows+1):
        t=i/rows;rr=top+(r-top)*cos(t*pi/2)
        for j in range(radial):
            a=j*2*pi/radial;vs.append((rr*cos(a),rr*sin(a),z+height*sin(t*pi/2)))
    fs=[(i*radial+j,i*radial+(j+1)%radial,(i+1)*radial+(j+1)%radial,(i+1)*radial+j) for i in range(rows) for j in range(radial)]
    ob=mesh(name,vs,fs,mat);so=ob.modifiers.new('Glass wall thickness','SOLIDIFY');so.thickness=.015;return ob
def finial(x,y,z,scale=1):
    lathe('Turned acorn finial',[(0,0),(.07,0),(.07,.035),(.04,.05),(.07,.12),(.055,.17),(0,.25)],gold,(x,y,z),24)
    star('Finial star',(x,y,z+.29),.075*scale,gold)
def arch_pts(a,b,z,height,count=20):
    a,b=Vector(a),Vector(b)
    return [tuple(a.lerp(b,i/count)+Vector((0,0,z+height*sin(pi*i/count)))) for i in range(count+1)]
collection('WG_01_Greenhouse')
# Modular stonework foundation and unobstructed central floor.
cylinder('Circular conservatory floor',(0,0,.12),3.15,.24,stone,96)
for row in range(2):
    for j in range(32):
        a=(j+(row%2)*.5)*2*pi/32
        o=box('Foundation ashlar', (3.02*cos(a),3.02*sin(a),.18+row*.19),(.585,.22,.18),stone,.018);o.rotation_euler.z=a+pi/2
for j in range(4):box('Entry step',(0,-3.13-j*.24,.26-j*.06),(2.25,.5,.12),stone,.015)
for z in [.45,.6,2.9,3.03]:ring('Sage circular sill',(0,0,z),3,.05,sage)
n=20
for j in range(n):
    a=j*2*pi/n;b=(j+1)*2*pi/n;mid=(a+b)/2
    # Two bays at the south are deliberately absent for a 1.85 m doorway.
    doorway=sin(mid)<-.94
    x,y=3*cos(a),3*sin(a)
    if not (sin(a)<-.99):
        bar('Wall mullion',(x,y,.45),(x,y,3.04),.048,sage)
        for z in [.52,2.87,3.05]:sphere('Mullion brass collar',(x,y,z),(.061,.061,.04),gold,16)
    if doorway:continue
    vs=[(3*cos(aa),3*sin(aa),z) for z in [.64,2.9] for aa in [a+.012,b-.012]]
    mesh('Individual wall glass',vs,[(0,1,3,2)],glass)
    base=box('Enamel lower panel',(2.98*cos(mid),2.98*sin(mid),.52),(.88,.06,.23),sage,.012);base.rotation_euler.z=mid+pi/2
    for z in [1.32,2.03]:
        tube('Transom rail',[(3*cos(a),3*sin(a),z),(3*cos(b),3*sin(b),z)],.022,sage)
    aa=Vector((3*cos(a),3*sin(a),0));bb=Vector((3*cos(b),3*sin(b),0))
    tube('Pointed botanical window arch',arch_pts(aa,bb,2.2,.56),.022,sage)
    for half in [0,1]:
        tube('Window lower trefoil',arch_pts(aa.lerp(bb,half*.5),aa.lerp(bb,(half+1)*.5),2.14,.28),.015,gold)
dome('Curved glass roof',3,3.03,1.42,glass,80,20,.68)
for j in range(20):
    a=j*2*pi/20
    pts=[((.68+2.32*cos(t*pi/2))*cos(a),(.68+2.32*cos(t*pi/2))*sin(a),3.03+1.42*sin(t*pi/2)) for t in [i/24 for i in range(25)]]
    tube('Roof meridian rib',pts,.035,sage)
    if j%2==0:finial(3*cos(a),3*sin(a),3.06,.7)
for t in [.25,.5,.75]:ring('Roof latitude trim',(0,0,3.03+1.42*sin(t*pi/2)),.68+2.32*cos(t*pi/2),.02,gold)
for z in [4.44,4.52,5.02]:ring('Lantern cupola rim',(0,0,z),.7,.038,sage)
for j in range(12):
    a=j*pi/6;b=(j+1)*pi/6
    bar('Cupola upright',(.7*cos(a),.7*sin(a),4.5),(.7*cos(a),.7*sin(a),5.02),.023,sage)
    mesh('Cupola pane',[(.7*cos(aa),.7*sin(aa),zz) for zz in [4.52,5] for aa in [a,b]],[(0,1,3,2)],glass)
dome('Cupola cap',.72,5.03,.48,glass,48,12)
for j in range(8):
    a=j*pi/4;tube('Cupola gold rib',[(.72*cos(t*pi/2)*cos(a),.72*cos(t*pi/2)*sin(a),5.03+.48*sin(t*pi/2)) for t in [i/16 for i in range(17)]],.018,gold)
finial(0,0,5.51)
# Door arch, true open passage, rose ornament above it.
for s in [-1,1]:
    bar('Entry jamb',(s*.94,-2.87,.32),(s*.94,-2.87,2.45),.073,sage)
    banner('Entry botanical pennant',(s*1.45,-2.68,2.62),.46,1.12)
tube('Entry arch',arch_pts((-.94,-2.87,0),(.94,-2.87,0),2.45,.92),.075,sage)
tube('Entry gold lining',arch_pts((-.88,-2.9,0),(.88,-2.9,0),2.45,.84),.017,gold)
ring('Rose window outer',(0,-2.77,3.27),.35,.026,gold,(0,-1,0))
for j in range(6):
    a=j*pi/3;ring('Rose window petal',(.16*cos(a),-2.78,3.27+.16*sin(a)),.15,.014,gold,(0,-1,0),32)
sphere('Rose window heart',(0,-2.79,3.27),(.07,.025,.07),lightmat)
for ob in COL.objects:
    if ob.name.startswith('Rose window'):ob.location.y-=.33;ob.location.z+=.16
tube('Entry pointed gable',[(-1.12,-3.05,2.78),(0,-3.05,3.98),(1.12,-3.05,2.78)],.055,sage)
tube('Entry gable gold ridge',[(-1.08,-3.08,2.78),(0,-3.08,3.91),(1.08,-3.08,2.78)],.012,gold)
packref('01-温室')

collection('WG_03_VineBridge')
def sag(x):return -.55*(1-(x/4)**2)
for j in range(40):
    x=-3.9+j*.2;z=sag(x)
    o=box('Individual bridge deck plank',(x,0,z),(.188,1.72,.12),wood,.014)
    o.rotation_euler.y=-math.atan(.06875*x)
    for y in [-.65,.65]:sphere('Deck pin',(x,y,z+.063),(.012,.012,.005),darkgold,12)
for s in [-1,1]:
    tube('Underdeck bearer',[(x,s*.68,sag(x)-.1) for x in [-4,-3,-2,-1,0,1,2,3,4]],.055,wood)
    for x in [-4,-2.66,-1.33,0,1.33,2.66,4]:
        z=sag(x);bar('Bridge railing post',(x,s*.9,z-.13),(x,s*.9,z+1.08),.055,wood)
        for zz in [z+.08,z+1.02]:cylinder('Post brass ferrule',(x,s*.9,zz),.063,.05,gold,24)
        if abs(x)==4:
            box('Entrance pillar base',(x,s*.9,z+.07),(.26,.26,.3),stone,.02)
            finial(x,s*.9,z+1.08)
            banner('Bridge entrance pennant',(x,s*.9-.07,z+.98),.17,.6)
    for height,thick in [(1,.035),(.58,.022)]:
        for strand in range(2):
            pts=[]
            for i in range(97):
                x=-4+8*i/96;a=x*12+strand*pi
                pts.append((x,s*.9+.018*cos(a),sag(x)+height+.018*sin(a)))
            tube('Twined living vine handrail',pts,thick,green if strand==0 else wood)
        for j in range(25):
            x=-3.9+j*.32;z=sag(x)+height
            leaf('Railing ivy leaf',(x,s*.9,z),(x+.12,s*(1.03+(j%2)*.07),z-.15),.075,green)
packref('03-藤蔓桥')

collection('WG_11_ObservatoryGazebo')
cylinder('Octagonal platform',(0,0,.1),2.15,.2,stone,8)
cylinder('Inset octagonal floor',(0,0,.22),1.98,.08,stone,8)
for j in range(8):
    a=j*pi/4;x,y=1.78*cos(a),1.78*sin(a)
    box('Column square plinth',(x,y,.4),(.31,.31,.35),stone,.025)
    lathe('Turned pavilion column',[(.14,.55),(.14,.61),(.09,.65),(.075,.74),(.075,2.48),(.11,2.54),(.13,2.59),(.13,2.66)],stone,(x,y,0),32)
    for z in [.63,2.54,2.65]:ring('Column capital gold',(x,y,z),.12,.014,gold)
    b=a+pi/4;xx,yy=1.78*cos(b),1.78*sin(b)
    tube('Pavilion open arch',arch_pts((x,y,0),(xx,yy,0),2.35,.43),.038,gold)
    tube('Upper lace arch',arch_pts((x,y,0),(xx,yy,0),2.52,.3),.018,gold)
    # Leave south facing bay open; all other bays have turned balustrades.
    if sin((a+b)/2)<-.85:continue
    for zz in [.37,.98]:bar('Balustrade rail',(x,y,zz),(xx,yy,zz),.045,stone)
    for k in range(1,6):
        t=k/6;px=x*(1-t)+xx*t;py=y*(1-t)+yy*t
        lathe('Turned stone baluster',[(.04,.41),(.045,.46),(.025,.51),(.022,.6),(.048,.7),(.025,.82),(.023,.9),(.04,.95)],stone,(px,py,0),20)
ring('Pavilion eave',(0,0,2.79),1.93,.065,gold,n=8)
roofmat=material('lilac roof glass',(.31,.22,.49),.15,.2,0,.25)
dome('Lilac glass pavilion dome',1.98,2.8,1.02,roofmat,64,20)
for j in range(8):
    a=j*pi/4;tube('Pavilion dome rib',[(1.98*cos(t*pi/2)*cos(a),1.98*cos(t*pi/2)*sin(a),2.8+1.02*sin(t*pi/2)) for t in [i/24 for i in range(25)]],.025,gold)
finial(0,0,3.83)
for x in [-1.18,1.18]:banner('Pavilion pennant',(x,-1.15,2.7),.38,.92)
tube('Pendant chain',[(0,0,2.9),(0,0,2.4)],.012,gold)
crystal('Hanging amber pendant',(0,0,2.08),.16,.35,lightmat)
packref('11-观景亭')

collection('WG_13_StoneKit')
# Separated reusable modules, arranged for inspection rather than a single welded prop.
for i in range(3):
    box('Walkway tile %d'%i,(-1.1+i*.64,0,.07),(.6,.9,.14),stone,.035)
for i in range(3):
    box('Edging block %d'%i,(-1.1+i*.64,1.1,.18),(.6,.26,.36),stone,.035)
for j in range(3):
    h=.18+j*.16
    box('Stair module',(1.45,.35+j*.27,h/2),(.95,.55,h),stone,.018)
box('Boundary pillar base',(-1.1,2.05,.15),(.5,.5,.3),stone,.025)
box('Boundary pillar shaft',(-1.1,2.05,.65),(.34,.34,.78),stone,.022)
box('Boundary pillar cap',(-1.1,2.05,1.08),(.48,.48,.14),stone,.022)
finial(-1.1,2.05,1.15)
star('Pillar gold inlay',(-1.1,1.867,.7),.12,gold)
packref('13-石作模块')
show('WG_01_Greenhouse',render=False);save();print('ARCHITECTURE BUILT')
