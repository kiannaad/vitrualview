"""Editable botanical fantasy asset construction. Blender 5.x, metres."""
import bpy, math, os, json, random
from math import sin, cos, pi
from mathutils import Vector, Matrix
ROOT='E:/UnityProgram/VirtualView/ArtSource/WitchGarden'
REF='D:/大肥鱼/Media/场景概念/资产拆解-20261202/三视图'
random.seed(42)
scene=bpy.context.scene
if scene.name!='WitchGardenLibrary':
    scene=bpy.data.scenes.get('WitchGardenLibrary') or bpy.data.scenes.new('WitchGardenLibrary')
    bpy.context.window.scene=scene
scene.unit_settings.system='METRIC';scene.unit_settings.scale_length=1
COL=None
def material(name,color,metal=0,rough=.4,emit=0,transmission=0):
    m=bpy.data.materials.get('WG '+name)
    if m:return m
    m=bpy.data.materials.new('WG '+name);m.use_nodes=True;m.diffuse_color=(*color,1)
    p=next(n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED')
    for key,value in {'Base Color':(*color,1),'Metallic':metal,'Roughness':rough,'Emission Color':(*color,1),'Emission Strength':emit,'Transmission Weight':transmission}.items():p.inputs[key].default_value=value
    return m
gold=material('brushed champagne brass',(.64,.36,.095),.78,.27)
darkgold=material('antique recess brass',(.24,.12,.037),.7,.42)
sage=material('sage enamel',(.23,.42,.32),.28,.32)
wood=material('warm walnut',(.19,.065,.025),0,.48)
stone=material('ivory limestone',(.57,.51,.39),0,.72)
glass=material('aqua glass',(.33,.69,.68),.08,.15,0,.8)
water=material('enchanted turquoise',(.025,.48,.43),.1,.17,.35,.3)
purple=material('violet lens',(.15,.065,.34),.4,.15,.1,.25)
lightmat=material('warm luminous amber',(1,.52,.13),0,.24,1.7)
green=material('botanical green',(.14,.27,.06),0,.48)
def collection(name):
    global COL
    old=bpy.data.collections.get(name)
    if old:
        for ob in list(old.all_objects):bpy.data.objects.remove(ob,do_unlink=True)
        bpy.data.collections.remove(old)
    COL=bpy.data.collections.new(name);scene.collection.children.link(COL);return COL
def link(ob,name,mat=None):
    ob.name=name
    for c in list(ob.users_collection):c.objects.unlink(ob)
    COL.objects.link(ob)
    if mat:ob.data.materials.append(mat)
    return ob
def smooth(ob):
    if ob.type=='MESH':
        for p in ob.data.polygons:p.use_smooth=True
    return ob
def mesh(name,vs,fs,mat):
    me=bpy.data.meshes.new(name);me.from_pydata(vs,[],fs);me.update()
    ob=bpy.data.objects.new(name,me);COL.objects.link(ob);me.materials.append(mat);return smooth(ob)
def bevel(ob,w=.01,segments=3):
    mod=ob.modifiers.new('Soft manufactured edge','BEVEL');mod.width=w;mod.segments=segments
    mod=ob.modifiers.new('Weighted corner normals','WEIGHTED_NORMAL');return ob
def box(name,loc,size,mat,edge=.008):
    bpy.ops.mesh.primitive_cube_add(size=1,location=loc);o=link(bpy.context.object,name,mat);o.scale=size
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    if edge:bevel(o,edge)
    return o
def sphere(name,loc,scale,mat,segments=24):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segments,ring_count=12,location=loc)
    o=link(bpy.context.object,name,mat);o.scale=scale;bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);return smooth(o)
def cylinder(name,loc,r,depth,mat,vertices=48,r2=None):
    if r2 is None:bpy.ops.mesh.primitive_cylinder_add(vertices=vertices,radius=r,depth=depth,location=loc)
    else:bpy.ops.mesh.primitive_cone_add(vertices=vertices,radius1=r,radius2=r2,depth=depth,location=loc)
    o=link(bpy.context.object,name,mat);return smooth(o)
def bar(name,a,b,r,mat,r2=None):
    a,b=Vector(a),Vector(b);o=cylinder(name,(a+b)/2,r,(b-a).length,mat,24,r2)
    o.rotation_euler=(b-a).to_track_quat('Z','Y').to_euler();return o
def tube(name,pts,r,mat,cyclic=False):
    cu=bpy.data.curves.new(name,'CURVE');cu.dimensions='3D';cu.resolution_u=10;cu.bevel_depth=r;cu.bevel_resolution=2
    sp=cu.splines.new('BEZIER');sp.bezier_points.add(len(pts)-1);sp.use_cyclic_u=cyclic
    for b,p in zip(sp.bezier_points,pts):
        b.co=p[:3];b.radius=p[3] if len(p)>3 else 1;b.handle_left_type='AUTO';b.handle_right_type='AUTO'
    ob=bpy.data.objects.new(name,cu);COL.objects.link(ob);cu.materials.append(mat);return ob
def ring(name,center,radius,thickness,mat,normal=(0,0,1),n=64):
    q=Vector(normal).to_track_quat('Z','Y'); c=Vector(center)
    cu=bpy.data.curves.new(name,'CURVE');cu.dimensions='3D';cu.bevel_depth=thickness;cu.bevel_resolution=2
    sp=cu.splines.new('POLY');sp.points.add(n-1);sp.use_cyclic_u=True
    for i,p in enumerate(sp.points):p.co=(*tuple(c+q@Vector((radius*cos(i*2*pi/n),radius*sin(i*2*pi/n),0))),1)
    ob=bpy.data.objects.new(name,cu);COL.objects.link(ob);cu.materials.append(mat);return ob
def lathe(name,profile,mat,loc=(0,0,0),n=64):
    vs=[(loc[0]+r*cos(j*2*pi/n),loc[1]+r*sin(j*2*pi/n),loc[2]+z) for r,z in profile for j in range(n)]
    fs=[]
    for i in range(len(profile)-1):
        for j in range(n):
            a=i*n+j;b=i*n+(j+1)%n;fs.append((a,b,b+n,a+n))
    return mesh(name,vs,fs,mat)
def crystal(name,loc,r,h,mat):
    vs=[(loc[0]+r*cos(j*pi/3),loc[1]+r*sin(j*pi/3),loc[2]+h*.42) for j in range(6)]
    vs+=[(loc[0],loc[1],loc[2]),(loc[0],loc[1],loc[2]+h)]
    return mesh(name,vs,[(6,(j+1)%6,j) for j in range(6)]+[(j,(j+1)%6,7) for j in range(6)],mat)
def leaf(name,start,end,width,mat=green):
    a,b=Vector(start),Vector(end);d=b-a; side=d.cross(Vector((0,0,1)))
    if side.length<.001:side=Vector((1,0,0))
    side.normalize();vs=[]
    for i in range(13):
        t=i/12;c=a+d*t+Vector((0,0,.15*d.length*sin(pi*t)))
        for u in [-1,0,1]:vs.append(tuple(c+side*(u*width*sin(pi*t)) +Vector((0,0,.025*d.length*(1-u*u)*sin(pi*t)))))
    fs=[(i*3+j,i*3+j+1,i*3+j+4,i*3+j+3) for i in range(12) for j in range(2)]
    o=mesh(name,vs,fs,mat);m=o.modifiers.new('Leaf thin wall','SOLIDIFY');m.thickness=.0015;return o
def star(name,center,r,mat,normal=(0,-1,0),points=4):
    q=Vector(normal).to_track_quat('Z','Y');c=Vector(center)
    vs=[tuple(c+q@Vector((r*(1 if i%2==0 else .3)*sin(i*pi/points),r*(1 if i%2==0 else .3)*cos(i*pi/points),0))) for i in range(points*2)]
    vs.append(tuple(c+Vector(normal)*r*.18));fs=[(i,(i+1)%(points*2),points*2) for i in range(points*2)]
    return mesh(name,vs,fs,mat)
def parent_group(name,objects,pivot=(0,0,0)):
    root=bpy.data.objects.new(name,None);COL.objects.link(root);root.location=pivot
    for o in objects:
        mw=o.matrix_world.copy();o.parent=root;o.matrix_world=mw
    return root
def packref(filename):
    path=REF+'/'+filename+'.png'
    im=bpy.data.images.load(path,check_existing=True);im.pack()
def bounds(col):
    coords=[o.matrix_world@Vector(p) for o in col.all_objects if o.type in {'MESH','CURVE'} for p in o.bound_box]
    lo=Vector([min(v[i] for v in coords) for i in range(3)]);hi=Vector([max(v[i] for v in coords) for i in range(3)])
    return lo,hi
def studio():
    global COL
    collection('WG_Studio')
    scene.world=bpy.data.worlds.new('WG Night blue');scene.world.use_nodes=True
    bg=next(n for n in scene.world.node_tree.nodes if n.type=='BACKGROUND');bg.inputs[0].default_value=(.09,.13,.19,1);bg.inputs[1].default_value=.5
    floor=material('studio ground',(.026,.043,.06),0,.63)
    box('Studio floor',(0,0,-.1),(200,200,.1),floor,.0)
    bpy.ops.object.camera_add(location=(3,-5,3));cam=link(bpy.context.object,'WG Camera');cam.data.type='ORTHO';scene.camera=cam
    for name,loc,power,size,color in [('Key',(-3,-4,6),650,5,(.72,.86,1)),('Rim',(3,2,4),850,4,(1,.67,.36)),('Fill',(0,-2,2),65,3,(.55,.8,1))]:
        bpy.ops.object.light_add(type='AREA',location=loc);o=link(bpy.context.object,name);o.data.energy=power;o.data.shape='DISK';o.data.size=size;o.data.color=color;o.rotation_euler=(Vector((0,0,1))-o.location).to_track_quat('-Z','Y').to_euler()
    scene.render.engine='BLENDER_EEVEE';scene.render.resolution_x=1100;scene.render.resolution_y=1100;scene.render.resolution_percentage=100;scene.view_settings.view_transform='AgX'
def show(name,view='Beauty',render=True):
    col=bpy.data.collections[name]
    for c in scene.collection.children:
        if c.name.startswith('WG_'):c.hide_render=c.name not in [name,'WG_Studio'];c.hide_viewport=c.hide_render
    bpy.context.view_layer.update();lo,hi=bounds(col);center=(lo+hi)/2;extent=max(hi-lo)
    floor=bpy.data.objects.get('Studio floor')
    if floor:floor.location.z=lo.z-.075
    for lname,offset,power in [('Key',(-1.2,-1.5,2),650),('Rim',(1.1,1.0,1.2),850),('Fill',(0,-1.3,.3),100)]:
        light=next((o for o in bpy.data.collections['WG_Studio'].objects if o.type=='LIGHT' and o.name.split('.')[0]==lname),None)
        if light and light.type=='LIGHT':
            light.location=center+Vector(offset)*extent
            light.rotation_euler=(center-light.location).to_track_quat('-Z','Y').to_euler()
            light.data.energy=power*(extent/2)**2;light.data.size=extent*1.3
    cam=scene.camera;cam.data.ortho_scale=extent*1.35
    offset={'Beauty':Vector((1.4,-2.5,1.15)),'Front':Vector((0,-3,0)),'Side':Vector((3,0,0)),'Back':Vector((0,3,0))}[view]
    cam.location=center+offset*extent;cam.rotation_euler=(center-cam.location).to_track_quat('-Z','Y').to_euler()
    if render:
        scene.render.filepath=ROOT+'/Previews/'+name+'_'+view+'.png';bpy.ops.render.render(write_still=True)
def export_asset(name):
    source=bpy.data.collections[name];temp=bpy.data.collections.new('ExportTemp');scene.collection.children.link(temp)
    bpy.ops.object.select_all(action='DESELECT');dg=bpy.context.evaluated_depsgraph_get();stats={'objects':0,'vertices':0,'triangles':0}
    mapped={}
    for ob in source.all_objects:
        if ob.type=='EMPTY':
            cp=bpy.data.objects.new(ob.name,None);temp.objects.link(cp);cp.matrix_world=ob.matrix_world;cp.select_set(True);mapped[ob]=cp;continue
        if ob.type not in {'MESH','CURVE'}:continue
        if ob.type=='MESH' and ob.data.shape_keys:me=ob.data.copy()
        else:
            ev=ob.evaluated_get(dg);me=bpy.data.meshes.new_from_object(ev,depsgraph=dg)
        cp=bpy.data.objects.new(ob.name,me);temp.objects.link(cp);cp.matrix_world=ob.matrix_world;mapped[ob]=cp
        cp.select_set(True);stats['objects']+=1;stats['vertices']+=len(me.vertices);me.calc_loop_triangles();stats['triangles']+=len(me.loop_triangles)
    for ob,cp in mapped.items():
        if ob.parent in mapped:
            mw=cp.matrix_world.copy();cp.parent=mapped[ob.parent];cp.matrix_world=mw
    bpy.ops.export_scene.fbx(filepath=ROOT+'/Exports/'+name+'.fbx',use_selection=True,object_types={'MESH','EMPTY'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,bake_anim=False,use_mesh_modifiers=False)
    for ob in list(temp.objects):bpy.data.objects.remove(ob,do_unlink=True)
    bpy.data.collections.remove(temp)
    return stats
def save():bpy.ops.wm.save_as_mainfile(filepath=ROOT+'/WitchGarden_Library.blend')
