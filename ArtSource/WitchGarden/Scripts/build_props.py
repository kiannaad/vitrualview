exec(compile(open('E:/UnityProgram/VirtualView/ArtSource/WitchGarden/Scripts/garden_lib.py',encoding='utf-8-sig').read(),'garden_lib.py','exec'))
def crescent(name,center,r):
    # Gold crescent formed by two arcs meeting at the two horn tips.
    vs=[]
    for i in range(33):
        a=pi*.32+(pi*1.36)*i/32
        vs.append((center[0]+r*cos(a),center[1],center[2]+r*sin(a)))
    for i in range(1,32):
        a=pi*1.68-pi*1.36*i/32
        vs.append((center[0]+r*.46+r*.78*cos(a),center[1],center[2]+r*.78*sin(a)))
    ob=mesh(name,vs,[tuple(range(len(vs)))],gold);m=ob.modifiers.new('Raised badge','SOLIDIFY');m.thickness=.006;bevel(ob,.0015,2)
def floral_band(radius,z,count=12):
    for j in range(count):
        a=j*2*pi/count
        start=(radius*cos(a),radius*sin(a),z)
        end=((radius+.006)*cos(a+.1),(radius+.006)*sin(a+.1),z+.05)
        leaf('Embossed laurel',start,end,.014,gold)
collection('WG_08_MoonwaterCan')
lathe('Glass reservoir',[(0,.045),(.15,.045),(.19,.08),(.205,.17),(.19,.29),(.15,.36),(.145,.395)],glass)
lathe('Turquoise water',[(0,.05),(.145,.05),(.183,.09),(.194,.16),(.19,.205),(0,.205)],water)
lathe('Lower brass foot',[(0,0),(.18,0),(.185,.012),(.185,.034),(.174,.044),(.151,.044)],gold)
lathe('Collared neck',[(.147,.35),(.158,.36),(.159,.38),(.153,.39),(.153,.411),(.14,.418)],gold)
lathe('Domed lid',[(0,.457),(.035,.455),(.09,.442),(.14,.418),(.15,.414)],darkgold)
for j in range(8):
    a=j*pi/4
    tube('Reservoir cage rib',[(.17*cos(a),.17*sin(a),.04),(.205*cos(a),.205*sin(a),.16),(.19*cos(a),.19*sin(a),.28),(.147*cos(a),.147*sin(a),.36)],.006,gold)
    tube('Lid radial rib',[(.15*cos(a),.15*sin(a),.414),(.09*cos(a),.09*sin(a),.448),(.024*cos(a),.024*sin(a),.46)],.0035,gold)
floral_band(.181,.045,16)
ring('Shoulder piping',(0,0,.365),.158,.005,gold)
lathe('Crystal mount',[(0,.45),(.037,.45),(.043,.463),(.027,.475),(.027,.49)],gold)
crystal('Faceted aqua cap',(0,0,.48),.045,.11,water)
for j in range(6):
    a=j*pi/3;leaf('Cap prong',(.025*cos(a),.025*sin(a),.473),(.036*cos(a),.036*sin(a),.507),.009,gold)
tube('Curled handle',[(-.15,0,.36),(-.205,0,.435),(-.285,0,.43),(-.325,0,.36),(-.28,0,.22),(-.205,0,.08),(-.235,0,.065),(-.252,0,.095)],.015,gold)
tube('Handle inset',[(-.17,-.014,.36),(-.215,-.014,.41),(-.27,-.014,.405),(-.295,-.014,.36),(-.25,-.014,.22),(-.19,-.014,.095)],.004,darkgold)
tube('Rising tapered spout',[(.17,0,.13,1.5),(.235,0,.19,1.1),(.305,0,.29,.7),(.365,0,.385,.52)],.021,gold)
start=Vector((.365,0,.385));axis=Vector((.6,0,.8));q=axis.to_track_quat('Z','Y')
before=set(COL.objects)
lathe('Flared rose nozzle',[(.012,0),(.018,.018),(.053,.06),(.057,.069),(.052,.074),(.047,.069)],gold,n=48)
plate=cylinder('Perforated rose face',(0,0,.067),.049,.008,gold)
holes=[]
for j in range(19):
    if j==0:xx=yy=0
    else:
        rad=.017 if j<=6 else .035;cnt=6 if j<=6 else 12;idx=j-1 if j<=6 else j-7
        xx=rad*cos(idx*2*pi/cnt);yy=rad*sin(idx*2*pi/cnt)
    holes.append(cylinder('Nozzle bore cutter',(xx,yy,.068),.0028,.025,darkgold,12))
bpy.ops.object.select_all(action='DESELECT')
for ob in holes:ob.select_set(True)
bpy.context.view_layer.objects.active=holes[0];bpy.ops.object.join();cut=bpy.context.object
mod=plate.modifiers.new('True sprinkler holes','BOOLEAN');mod.operation='DIFFERENCE';mod.object=cut
bpy.context.view_layer.objects.active=plate;bpy.ops.object.modifier_apply(modifier=mod.name);bpy.data.objects.remove(cut,do_unlink=True)
for ob in set(COL.objects)-before:
    ob.location=start+q@ob.location;ob.rotation_euler=q.to_euler()
crescent('Lunar badge',(0,-.203,.235),.053)
star('Water star',(.08,-.184,.2),.021,gold)
packref('08-魔法浇水壶')

collection('WG_09_SunMirrorAltar')
lathe('Altar stepped plinth',[(0,0),(.68,0),(.7,.045),(.7,.085),(.64,.1),(.64,.38),(.7,.4),(.7,.455),(.65,.47),(0,.47)],darkgold)
for z in [.045,.1,.4,.455]:ring('Altar gold molding',(0,0,z),.68 if z in [.045,.455] else .65,.018,gold)
for j in range(16):
    a=j*2*pi/16
    bar('Altar vertical strap',(.647*cos(a),.647*sin(a),.12),(.647*cos(a),.647*sin(a),.38),.009,gold)
    sphere('Altar rivet',(.664*cos(a),.664*sin(a),.425),(.012,.012,.012),gold,12)
    if j%2==0:star('Altar sun badge',(.65*cos(a),.65*sin(a),.25),.065,gold,(cos(a),sin(a),0),8)
for j,(x,y,h,tilt) in enumerate([(-.41,.08,1.02,.32),(.41,.08,1.02,-.25),(0,.07,.68,.9)]):
    lathe('Mirror pedestal %d'%j,[(0,0),(.095,0),(.095,.035),(.062,.06),(.043,.12),(.043,h-.3),(.07,h-.27),(.07,h-.23)],gold,(x,y,.47),48)
    center=Vector((x,y,.47+h));before=set(COL.objects)
    # local mirror normal -Y; tilt about X after assembly.
    disc=cylinder('Mirror polished silver %d'%j,(0,0,0),.225,.018,material('silver mirror',(.63,.8,.77),.95,.07));disc.rotation_euler.x=pi/2
    ring('Mirror brass bezel',(0,0,0),.238,.018,gold,(0,-1,0))
    for k in range(12):
        a=k*pi/6;sphere('Bezel pin',(.237*cos(a),-.017,.237*sin(a)),(.006,.004,.006),darkgold,12)
    star('Sun crest',(0,0,.283),.057,gold,(0,-1,0),8)
    pivot=parent_group('Mirror_%d_TILT'%j,list(set(COL.objects)-before))
    pivot.location=center;pivot.rotation_euler.x=tilt
    tube('Mirror support yoke',[(x-.27,y,.47+h),(x-.24,y,.47+h-.2),(x,y,.47+h-.3),(x+.24,y,.47+h-.2),(x+.27,y,.47+h)],.017,gold)
    for s in [-1,1]:bar('Mirror axle',(x+s*.225,y,.47+h),(x+s*.295,y,.47+h),.029,gold)
crystal('Altar focus crystal',(0,-.29,.49),.072,.22,water)
ring('Focus crystal socket',(0,-.29,.52),.083,.016,gold)
packref('09-光镜机关')

collection('WG_10_StarLantern')
for z,r,h in [(.025,.19,.05),(.085,.16,.06),(.14,.177,.025),(.51,.177,.025)]:cylinder('Hexagonal cornice',(0,0,z),r,h,gold,6)
lathe('Hexagonal tapered roof',[(.205,.535),(.205,.56),(.075,.69),(.065,.72),(0,.73)],darkgold,n=6)
for j in range(6):
    a=j*pi/3
    bar('Lantern corner post',(.16*cos(a),.16*sin(a),.14),(.16*cos(a),.16*sin(a),.51),.012,gold)
    bar('Roof hip rib',(.204*cos(a),.204*sin(a),.557),(.066*cos(a),.066*sin(a),.705),.008,gold)
    b=a+pi/3
    v=[(.153*cos(ang),.153*sin(ang),z) for z in [.155,.495] for ang in [a,b]]
    mesh('Amber glass pane',v,[(0,1,3,2)],material('lantern amber glass',(.72,.3,.055),0,.25,.7,.25))
    aa=Vector(v[0]);bb=Vector(v[1]);cc=Vector(v[2]);dd=Vector(v[3])
    bar('Pane crossed tracery',aa,dd,.0035,gold);bar('Pane crossed tracery',bb,cc,.0035,gold)
    center=(aa+bb+cc+dd)/4;normal=Vector((cos(a+pi/6),sin(a+pi/6),0))
    star('Pane star seal',center+normal*.005,.036,gold,normal)
    tube('Gothic pane crown',[tuple(cc*.75+dd*.25-Vector((0,0,.04))),tuple((cc+dd)/2+Vector((0,0,-.012))),tuple(cc*.25+dd*.75-Vector((0,0,.04)))],.005,gold)
cylinder('Candle pedestal',(0,0,.19),.043,.06,darkgold)
sphere('Glowing core',(0,0,.33),(.04,.04,.11),lightmat)
sphere('Finial',(0,0,.74),(.03,.03,.035),gold)
ring('Carry ring',(0,0,.81),.064,.009,gold,(0,-1,0))
packref('10-灯笼')

collection('WG_12_BrassTelescope')
for j in range(3):
    a=j*2*pi/3+pi/6;top=Vector((.13*cos(a),.13*sin(a),.88));foot=Vector((.46*cos(a),.46*sin(a),.035));d=foot-top
    bar('Tripod walnut leg',top,foot,.027,wood,.018)
    for t in [.035,.75,.95]:bar('Leg brass ferrule',top+d*t,top+d*(t+.045),.034,gold,.03)
    sphere('Tripod foot',foot,(.04,.04,.023),gold)
    bar('Tripod triangular brace',top+d*.63,(0,0,.34),.009,gold)
lathe('Telescope turned mount',[(0,.84),(.14,.84),(.15,.89),(.105,.92),(.09,1.02),(.06,1.06),(.06,1.13),(.1,1.16)],gold)
tube('Altitude yoke',[(-.16,0,1.3),(-.14,0,1.16),(0,0,1.12),(.14,0,1.16),(.16,0,1.3)],.019,gold)
before=set(COL.objects)
# Barrel modelled along local Z then rotated to a slightly raised viewing angle.
lathe('Stepped telescope barrel',[(.048,-.49),(.048,-.4),(.063,-.38),(.065,-.31),(.086,-.28),(.086,.13),(.11,.15),(.11,.4),(.128,.42),(.128,.46),(.108,.47)],gold)
for z,r in [(-.42,.052),(-.31,.071),(-.26,.09),(.14,.112),(.38,.115),(.44,.13)]:ring('Barrel collar',(0,0,z),r,.009,darkgold)
lathe('Objective lens',[(0,.458),(.05,.465),(.1,.46),(.109,.45)],purple)
lathe('Eyepiece black rubber',[(.039,-.49),(.039,-.56),(.048,-.565)],material('eyepiece soft charcoal',(.025,.018,.04),0,.6))
lathe('Eyepiece lens',[(0,-.568),(.035,-.565),(.04,-.56)],purple)
for j in range(12):
    a=j*pi/6
    leaf('Barrel laurel',(.113*cos(a),.113*sin(a),.22),(.114*cos(a+.15),.114*sin(a+.15),.31),.012,gold)
    star('Barrel star',(.088*cos(a),.088*sin(a),-.05),.028,darkgold,(cos(a),sin(a),0))
barrel=parent_group('Telescope_ALTITUDE',list(set(COL.objects)-before));barrel.location=(0,0,1.3);barrel.rotation_euler=(pi/2-.25,0,.25)
for s in [-1,1]:bar('Altitude axle',(s*.12,0,1.3),(s*.2,0,1.3),.04,gold)
tube('Star charm chain',[(.18,0,1.28),(.19,0,1.16),(.2,0,1.11)],.003,gold)
star('Hanging star charm',(.2,0,1.075),.042,gold)
packref('12-望远镜')
studio();show('WG_08_MoonwaterCan',render=False);save()
print('FOUR PROPS BUILT')
