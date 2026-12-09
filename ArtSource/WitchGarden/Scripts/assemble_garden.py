import bpy,math,random
from mathutils import Vector
from math import sin,cos,pi
ROOT='E:/UnityProgram/VirtualView/ArtSource/WitchGarden'
random.seed(53)
library=bpy.data.scenes['WitchGardenLibrary']
old=bpy.data.scenes.get('WitchGarden_Assembled')
if old:
    for ob in list(old.objects):bpy.data.objects.remove(ob,do_unlink=True)
    bpy.data.scenes.remove(old)
scene=bpy.data.scenes.new('WitchGarden_Assembled');bpy.context.window.scene=scene
scene.unit_settings.system='METRIC'
for c in library.collection.children:
    if c.name.startswith('WG_'):
        c.hide_render=False;c.hide_viewport=False
        lc=library.view_layers[0].layer_collection.children.get(c.name)
        if lc:lc.exclude=c.name not in ['WG_01_Greenhouse','WG_Studio']
def inst(asset,loc,scale=1,rot=0,name=None):
    ob=bpy.data.objects.new(name or asset,None);scene.collection.objects.link(ob)
    ob.instance_type='COLLECTION';ob.instance_collection=bpy.data.collections[asset]
    ob.location=loc;ob.scale=(scale,)*3 if isinstance(scale,(int,float)) else scale;ob.rotation_euler.z=rot;return ob
for x,y in [(-9,0),(9,0),(9,18)]:inst('WG_04_FloatingIsland',(x,y,0))
inst('WG_01_Greenhouse',(-9,0,.065))
inst('WG_02_StarTree',(9,0,.075))
inst('WG_03_VineBridge',(0,0,.06))
inst('WG_03_VineBridge',(9,9,.06),rot=pi/2)
inst('WG_11_ObservatoryGazebo',(9,18,.065))
inst('WG_12_BrassTelescope',(9,17.6,.34),.95,rot=-.35)
inst('WG_09_SunMirrorAltar',(-9,-.4,.31),.9)
inst('WG_08_MoonwaterCan',(-10.8,-2.9,.15),1.1,rot=.3)
inst('WG_14_FairyWitch',(-6.8,-2.2,1.2),.65,rot=.15)
for cx,cy in [(-9,0),(9,0),(9,18)]:
    for j in range(20):
        a=j*2*pi/20
        # Keep bridge entrances, greenhouse doorway and pavilion entrance clear.
        if abs(sin(a))<.13 or (sin(a)<-.85 and cx==-9):continue
        r=random.uniform(3.75,4.35)
        for k in range(3):
            x=cx+r*cos(a)+random.uniform(-.2,.2);y=cy+r*sin(a)+random.uniform(-.2,.2)
            inst('WG_05_Moonbell' if j%2==0 else 'WG_06_Sunlily',(x,y,.1),random.uniform(.55,.95),random.uniform(0,2*pi))
        if j%4==0:inst('WG_10_StarLantern',(cx+4.5*cos(a),cy+4.5*sin(a),.15),.7)
        if j%3==0:inst('WG_07_Wisteria',(cx+4.9*cos(a),cy+4.9*sin(a),-.98),.85,rot=a+pi/2)
for x in [-2.7,0,2.7]:
    for sign in [-1,1]:inst('WG_07_Wisteria',(x,sign*.94,-.25),.5,rot=0)
# Stone kit modules placed individually rather than leaving the kit's inspection layout in the scene.
source=bpy.data.collections['WG_13_StoneKit']
pillar_objects=[o for o in source.objects if o.name.startswith(('Boundary pillar','Finial star','Turned acorn','Pillar gold'))]
for px,py in [(-10.25,-3.8),(-7.75,-3.8)]:
    for ob in pillar_objects:
        cp=ob.copy();cp.data=ob.data;scene.collection.objects.link(cp)
        cp.location=ob.location+Vector((px+1.1,py-2.05,.1))
world=bpy.data.worlds.new('Garden dusk lilac');world.use_nodes=True
bg=next(n for n in world.node_tree.nodes if n.type=='BACKGROUND');bg.inputs[0].default_value=(.24,.18,.36,1);bg.inputs[1].default_value=.5;scene.world=world
for name,loc,energy,size,col in [('Garden golden key',(-10,-15,25),3800,18,(1,.77,.55)),('Garden cool fill',(15,-12,12),2200,15,(.58,.72,1)),('Garden sunset rim',(0,25,20),4300,20,(1,.47,.35))]:
    bpy.ops.object.light_add(type='AREA',location=loc);o=bpy.context.object;o.name=name;o.data.energy=energy;o.data.size=size;o.data.color=col;o.rotation_euler=(Vector((0,7,0))-o.location).to_track_quat('-Z','Y').to_euler()
bpy.ops.object.light_add(type='SUN',location=(0,0,20));sun=bpy.context.object;sun.name='Soft sunset';sun.rotation_euler=(.45,-.35,-.4);sun.data.energy=1.6;sun.data.angle=.2;sun.data.color=(1,.83,.69)
bpy.ops.object.camera_add(location=(34,-42,30));cam=bpy.context.object;cam.name='Garden overview';cam.rotation_euler=(Vector((0,7,.5))-cam.location).to_track_quat('-Z','Y').to_euler();cam.data.type='ORTHO';cam.data.ortho_scale=43;scene.camera=cam
scene.render.engine='BLENDER_EEVEE';scene.render.resolution_x=2200;scene.render.resolution_y=1300;scene.render.resolution_percentage=100;scene.view_settings.view_transform='AgX'
bpy.context.view_layer.update()
coords=[]
for ob in scene.objects:
    if ob.instance_type=='COLLECTION' and ob.instance_collection:
        for src in ob.instance_collection.all_objects:
            if src.type in {'MESH','CURVE'}:coords.extend(cam.matrix_world.inverted()@ob.matrix_world@src.matrix_world@Vector(v) for v in src.bound_box)
    elif ob.type=='MESH':coords.extend(cam.matrix_world.inverted()@ob.matrix_world@Vector(v) for v in ob.bound_box)
x0,x1=min(p.x for p in coords),max(p.x for p in coords);y0,y1=min(p.y for p in coords),max(p.y for p in coords)
cam.location+=cam.matrix_world.to_quaternion()@Vector(((x0+x1)/2,(y0+y1)/2,0))
cam.data.ortho_scale=max(x1-x0,(y1-y0)*2200/1300)*1.1
scene.render.filepath=ROOT+'/Previews/Garden_Assembled.png'
for screen in bpy.data.screens:
    for area in screen.areas:
        if area.type=='VIEW_3D':area.spaces.active.region_3d.view_perspective='CAMERA';area.spaces.active.shading.type='MATERIAL'
bpy.ops.wm.save_as_mainfile(filepath=ROOT+'/WitchGarden_Library.blend')
bpy.ops.render.render(write_still=True)
print('ASSEMBLED',len(scene.objects),'scene objects')
