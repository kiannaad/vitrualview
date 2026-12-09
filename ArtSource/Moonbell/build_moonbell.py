import bpy, math, random, os
from mathutils import Vector
from math import sin, cos, pi
OUT='E:/UnityProgram/VirtualView/ArtSource/Moonbell'
random.seed(19)
# Keep the initial scene recoverable; model and studio have separate collections.
for col in list(bpy.data.collections):
    if col.name.startswith(('Moonbell_', 'Presentation')):
        for ob in list(col.objects): bpy.data.objects.remove(ob, do_unlink=True)
        bpy.data.collections.remove(col)
for ob in list(bpy.context.scene.objects):
    ob.hide_render=True
    ob.hide_set(True)
asset=bpy.data.collections.new('Moonbell_EDITABLE'); bpy.context.scene.collection.children.link(asset)
studio=bpy.data.collections.new('Presentation'); bpy.context.scene.collection.children.link(studio)
def move(ob,col=asset):
    for c in list(ob.users_collection): c.objects.unlink(ob)
    col.objects.link(ob)
    return ob
def mat(name,color,rough=.4,metal=0,emission=0):
    m=bpy.data.materials.new(name); m.diffuse_color=(*color,1); m.use_nodes=True
    p=next(n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED'); p.inputs['Base Color'].default_value=(*color,1)
    p.inputs['Roughness'].default_value=rough; p.inputs['Metallic'].default_value=metal
    p.inputs['Emission Color'].default_value=(*color,1); p.inputs['Emission Strength'].default_value=emission
    return m
stemmat=mat('Stem jade olive',(.16,.28,.055),.38)
leafmat=mat('Leaf satin green',(.22,.37,.065),.43)
veinmat=mat('Veins pale chartreuse',(.4,.53,.13),.48)
rootmat=mat('Root warm umber',(.23,.105,.04),.7)
glow=mat('Rim moonlight emission',(.27,.68,1),.28,0,1.2)
pollen=mat('Pollen warm starlight',(1,.71,.23),.3,0,1.6)
petal=mat('Petal blue violet gradient',(.22,.23,.8),.32)
n=petal.node_tree.nodes; l=petal.node_tree.links; p=next(v for v in n if v.type=='BSDF_PRINCIPLED')
p.inputs['Subsurface Weight'].default_value=.12
p.inputs['Coat Weight'].default_value=.22
attr=n.new('ShaderNodeAttribute'); attr.attribute_name='PetalTint'
l.new(attr.outputs['Color'],p.inputs['Base Color'])
l.new(attr.outputs['Color'],p.inputs['Emission Color']); p.inputs['Emission Strength'].default_value=.16
def mesh(name,verts,faces,material):
    me=bpy.data.meshes.new(name); me.from_pydata(verts,[],faces); me.update()
    ob=bpy.data.objects.new(name,me); asset.objects.link(ob); me.materials.append(material)
    for f in me.polygons:f.use_smooth=True
    return ob
def curve(name,points,radius,material):
    cu=bpy.data.curves.new(name,'CURVE'); cu.dimensions='3D'; cu.resolution_u=8
    cu.bevel_depth=radius; cu.bevel_resolution=2
    sp=cu.splines.new('BEZIER'); sp.bezier_points.add(len(points)-1)
    for b,pt in zip(sp.bezier_points,points):
        b.co=pt[:3]; b.radius=pt[3] if len(pt)>3 else 1
        b.handle_left_type='AUTO'; b.handle_right_type='AUTO'
    ob=bpy.data.objects.new(name,cu); asset.objects.link(ob); cu.materials.append(material); return ob
def ellipsoid(name,loc,scale,material):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=20,ring_count=12,location=loc)
    ob=move(bpy.context.object); ob.name=name; ob.scale=scale; ob.data.materials.append(material)
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    for f in ob.data.polygons:f.use_smooth=True
    return ob
curve('Main stem',[(0,0,.015,1.15),(.025,0,.17,1),(-.025,.008,.34,.9),(.025,.015,.53,.76),(.015,.025,.72,.5)],.012,stemmat)
heads=[((-.19,.005,.76),.92),((.025,-.065,.73),1.08),((.185,.035,.82),.85)]
for k,(neck,sc) in enumerate(heads):
    x,y,z=neck
    curve('Arching pedicel %d'%k,[(.005,.02,.65,.8),(x*.48,y,.83+(z-.76),.68),(x*.9,y,z+.055,.5),(x,y,z,.44)],.009,stemmat)
    # Continuous open bell: softly ribbed wall and six independently projecting lobes.
    nr,ns=30,96; vs=[]; fs=[]; tint=[]
    for i in range(nr+1):
        t=i/nr
        for j in range(ns):
            a=2*pi*j/ns; lob=(.5+.5*cos(6*a))
            r=(.018+.062*sin(t*pi*.73)+.039*t**6*lob)*sc
            r*=1+.055*cos(6*a)*sin(pi*t)
            zz=z-sc*(.158*t+.033*t**7*lob-.016*t**12*lob)
            vs.append((x+r*cos(a),y+r*sin(a),zz))
            rib=(.5+.5*cos(6*a))**8
            tint.append((.065+.11*t+.07*rib,.045+.16*t+.09*rib,.48+.24*t,1))
    for i in range(nr):
        for j in range(ns):
            a=i*ns+j; b=i*ns+(j+1)%ns; fs.append((a,b,b+ns,a+ns))
    ob=mesh('Bell %02d continuous six lobes'%k,vs,fs,petal)
    ca=ob.data.color_attributes.new(name='PetalTint',type='FLOAT_COLOR',domain='POINT')
    for d,c in zip(ca.data,tint): d.color=c
    sol=ob.modifiers.new('Thin petal wall','SOLIDIFY'); sol.thickness=.0009; sol.offset=0
    # A delicate luminous rim follows the actual silhouette.
    rim=[(*vs[nr*ns+j],1) for j in range(ns)]+[(*vs[nr*ns],1)]
    curve('Luminous scalloped edge %d'%k,rim,.00075,glow)
    for j in range(6):
        a=2*pi*j/6
        pts=[(*vs[i*ns+int(j*ns/6)],1) for i in range(2,nr+1,3)]
        curve('Petal fine rib %d %d'%(k,j),pts,.00038,glow)
        # Curved lanceolate calyx lobes cover the connection.
        v=[]; f=[]
        for i in range(13):
            t=i/12; rr=(.012+.037*t)*sc; w=.014*sin(pi*t)**.75*sc
            for q in [-1,0,1]:
                v.append((x+rr*cos(a)-q*w*sin(a),y+rr*sin(a)+q*w*cos(a),z+.008-.027*sin(pi*t*.8)*sc+(.004 if q==0 else 0)))
        for i in range(12):
            for q in range(2):
                b=i*3+q; f.append((b,b+1,b+4,b+3))
        cal=mesh('Sepal %d %d'%(k,j),v,f,leafmat)
        so=cal.modifiers.new('Sepal thickness','SOLIDIFY');so.thickness=.001
    for j in range(3):
        a=2*pi*j/3+.3; r=.024*sc
        end=(x+r*cos(a),y+r*sin(a),z-(.219+.008*(j%2))*sc)
        curve('Stamen filament %d %d'%(k,j),[(x,y,z-.055*sc),end],.0013,pollen)
        ellipsoid('Pollen drop %d %d'%(k,j),end,(.005*sc,.005*sc,.009*sc),pollen)
# Folded, curved leaves with true surface curvature and branching veins.
def leaf(name,start,direction,length,width,lift):
    start=Vector(start); d=Vector((cos(direction),sin(direction),0)); side=Vector((-sin(direction),cos(direction),0))
    def pos(t,u):
        center=start+d*(length*t)+Vector((0,0,lift*sin(pi*t*.7)+.025*t))
        w=width*sin(pi*t)**.85
        return center+side*(w*u)+Vector((0,0,.014*sin(pi*t)*(1-u*u)-.008*abs(u)*sin(pi*t)))
    v=[tuple(pos(i/24,j/4)) for i in range(25) for j in range(-4,5)]
    f=[]
    for i in range(24):
        for j in range(8):
            b=i*9+j;f.append((b,b+1,b+10,b+9))
    ob=mesh(name,v,f,leafmat); so=ob.modifiers.new('Leaf thickness','SOLIDIFY');so.thickness=.001
    curve(name+' midrib',[tuple(pos(i/12,0)+Vector((0,0,.0015))) for i in range(13)],.0015,veinmat)
    for t in [.2,.34,.48,.62,.74]:
        for sign in [-1,1]:
            curve(name+' side vein',[tuple(pos(t+u*.12,sign*u)+Vector((0,0,.001))) for u in [0,.3,.6,.9]],.00045,veinmat)
leaf('Lower leaf',(.016,0,.22),3.3,.26,.055,.095)
leaf('Upper leaf',(-.005,.01,.43),.3,.235,.05,.11)
leaf('Back leaf',(.01,.01,.32),1.8,.16,.038,.07)
ellipsoid('Root crown',(0,0,.009),(.019,.017,.025),rootmat)
for j in range(7):
    a=j*2*pi/7
    curve('Root %d'%j,[(0,0,.008,1),(.025*cos(a),.025*sin(a),-.02,.7),(.06*cos(a+.2),.06*sin(a+.2),-.045,.35),(.075*cos(a),.075*sin(a),-.075,.05)],.005,rootmat)
# All source curves remain editable. The game copy converts surfaces and uses a single shape key.
game=bpy.data.collections.new('Moonbell_GAME'); bpy.context.scene.collection.children.link(game)
copies=[]
for ob in list(asset.objects):
    cp=ob.copy();cp.data=ob.data.copy();game.objects.link(cp);copies.append(cp)
bpy.ops.object.select_all(action='DESELECT')
for ob in copies:ob.select_set(True)
bpy.context.view_layer.objects.active=copies[0]
bpy.ops.object.convert(target='MESH'); bpy.ops.object.join()
g=bpy.context.object;g.name='Moonbell_Game_Sway'
bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
g.shape_key_add(name='Basis'); key=g.shape_key_add(name='WindSway')
for pt in key.data:
    z=max(0,pt.co.z); pt.co.x+=.065*(z/.9)**2;pt.co.y+=.018*(z/.9)**2
key.slider_min=-1;key.slider_max=1
for frame,value in [(1,0),(25,.85),(49,0),(73,-.65),(97,0)]:
    key.value=value; key.keyframe_insert('value',frame=frame)
key.slider_min=-1;key.slider_max=1;key.value=0
# Hide the editable master only for presentation to avoid doubled geometry.
asset.hide_render=True;asset.hide_viewport=True
scene=bpy.context.scene;scene.frame_end=97;scene.render.fps=24;scene.frame_set(1)
floor=mat('Studio slate',(.018,.033,.047),.72)
bpy.ops.mesh.primitive_plane_add(size=200,location=(0,0,-.087)); ob=move(bpy.context.object,studio);ob.name='Studio ground';ob.data.materials.append(floor)
def aim(ob,target):ob.rotation_euler=(Vector(target)-ob.location).to_track_quat('-Z','Y').to_euler()
bpy.ops.object.camera_add(location=(1.35,-2.7,1.12)); cam=move(bpy.context.object,studio);cam.name='Beauty Camera';aim(cam,(0,0,.39));cam.data.type='ORTHO';cam.data.ortho_scale=1.15;scene.camera=cam
for name,loc,power,size,col in [('Key',(-1,-1.5,2),100,1.5,(.8,.87,1)),('Warm rim',(1,.7,1.5),140,1,(1,.65,.35)),('Soft fill',(0,-.6,.5),12,1,(.45,.7,1))]:
    bpy.ops.object.light_add(type='AREA',location=loc);o=move(bpy.context.object,studio);o.name=name;o.data.energy=power;o.data.shape='DISK';o.data.size=size;o.data.color=col;aim(o,(0,0,.45))
scene.world.color=(.09,.09,.09);scene.render.engine='BLENDER_EEVEE'
scene.render.resolution_x=1200;scene.render.resolution_y=1400;scene.render.resolution_percentage=100
scene.view_settings.view_transform='AgX'
# Packed reference remains accessible in the file, off the presentation camera.
ref=bpy.data.images.load('D:/大肥鱼/Media/场景概念/资产拆解-20261202/三视图/05-蓝色月光铃花.png');ref.pack()
g['design_height_m']=.9;g['interaction']='WindSway blendshape: ambient wind / damped touch response. Emission material for glow.'
g['status']='First detailed sample; Unity integration and texture baking pending.'
bpy.ops.object.select_all(action='DESELECT');g.select_set(True);bpy.context.view_layer.objects.active=g
bpy.ops.wm.save_as_mainfile(filepath=OUT+'/Moonbell_v01.blend')
print('BUILT',len(g.data.vertices),'vertices',len(g.data.polygons),'faces')


