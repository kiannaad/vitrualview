import bpy,bmesh,math,json,os
from mathutils import Matrix,Vector
ROOT='E:/UnityProgram/VirtualView/ArtSource/WitchGarden'
OUT=ROOT+'/UnityExports';os.makedirs(OUT,exist_ok=True)
scene=bpy.data.scenes['WitchGardenLibrary'];bpy.context.window.scene=scene
for c in scene.collection.children:
    c.hide_viewport=False;c.hide_render=False
    lc=scene.view_layers[0].layer_collection.children.get(c.name)
    if lc:lc.exclude=False
bpy.context.view_layer.update();dg=bpy.context.evaluated_depsgraph_get()
palette=[]
for m in bpy.data.materials:
    if not m.use_nodes:continue
    p=next((n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED'),None)
    if p:
        palette.append({'name':m.name,'color':list(p.inputs['Base Color'].default_value),'metallic':p.inputs['Metallic'].default_value,'roughness':p.inputs['Roughness'].default_value,'emission':p.inputs['Emission Strength'].default_value,'transmission':p.inputs['Transmission Weight'].default_value})
json.dump({'materials':palette},open(OUT+'/palette.json','w',encoding='utf-8'),ensure_ascii=False,indent=2)
report=[]
for col in sorted([c for c in scene.collection.children if c.name.startswith('WG_') and c.name!='WG_Studio'],key=lambda c:c.name):
    stage=bpy.data.collections.new('UNITY_TEMP');scene.collection.children.link(stage)
    groups={};pivots={}
    for source in list(col.all_objects):
        if source.type not in {'MESH','CURVE'}:continue
        parent=source.parent
        pivot=None
        while parent:
            if 'TILT' in parent.name or 'ALTITUDE' in parent.name:pivot=parent;break
            parent=parent.parent
        key=pivot.name if pivot else 'Static';pivots[key]=pivot.matrix_world.copy() if pivot else Matrix.Identity(4)
        # Whole blossoms are sampled, rather than arbitrarily tearing individual petals.
        if source.name.startswith('Individual five petal blossoms'):
            source_me=source.data;selected=[]
            for idx,poly in enumerate(source_me.polygons):
                if (idx//5)%3==0:selected.append(list(poly.vertices))
            used=sorted({v for face in selected for v in face});mapping={v:i for i,v in enumerate(used)}
            me=bpy.data.meshes.new('Canopy sampled petals');me.from_pydata([source_me.vertices[v].co for v in used],[],[[mapping[v] for v in face] for face in selected]);me.materials.append(source_me.materials[0]);me.update()
        else:me=bpy.data.meshes.new_from_object(source.evaluated_get(dg),depsgraph=dg)
        mat=source.data.materials[0] if len(source.data.materials) else None
        # Each source usually has one material; Moonbell is split by material before merging.
        for mi in range(max(1,len(me.materials))):
            indices=[p for p in me.polygons if p.material_index==mi]
            if not indices:continue
            used=sorted({v for p in indices for v in p.vertices});mapping={v:i for i,v in enumerate(used)}
            matrix=pivots[key].inverted()@source.matrix_world
            bucket=groups.setdefault((key,me.materials[mi].name if len(me.materials)>mi else 'Default'),{'v':[],'f':[],'mat':me.materials[mi] if len(me.materials)>mi else mat})
            offset=len(bucket['v']);bucket['v'].extend(tuple(matrix@me.vertices[v].co) for v in used)
            bucket['f'].extend(tuple(offset+mapping[v] for v in p.vertices) for p in indices)
        bpy.data.meshes.remove(me)
    bpy.ops.object.select_all(action='DESELECT');parents={};vertices=tris=0
    for key,mw in pivots.items():
        root=bpy.data.objects.new(key,None);stage.objects.link(root);root.matrix_world=mw;parents[key]=root;root.select_set(True)
    for (key,matname),data in groups.items():
        me=bpy.data.meshes.new(matname);me.from_pydata(data['v'],[],data['f']);me.update()
        bm=bmesh.new();bm.from_mesh(me);bmesh.ops.remove_doubles(bm,verts=list(bm.verts),dist=.000005);bmesh.ops.dissolve_degenerate(bm,edges=list(bm.edges),dist=.000001);bm.to_mesh(me);bm.free()
        ob=bpy.data.objects.new(matname,me);stage.objects.link(ob);ob.parent=parents[key]
        if data['mat']:me.materials.append(data['mat'])
        bpy.context.view_layer.objects.active=ob
        # Keep manufactured edges; simplify the very dense organic source copies only.
        ratio=.18 if col.name.startswith('WG_05') else .3 if col.name.startswith('WG_07') else 1
        if ratio<1 and len(me.polygons)>500:
            mod=ob.modifiers.new('Game mesh simplification','DECIMATE');mod.ratio=ratio;bpy.ops.object.modifier_apply(modifier=mod.name)
        for p in ob.data.polygons:p.use_smooth=not ('shale' in matname)
        ob.data.calc_loop_triangles();vertices+=len(ob.data.vertices);tris+=len(ob.data.loop_triangles);ob.select_set(True)
    bpy.ops.export_scene.fbx(filepath=OUT+'/'+col.name+'.fbx',use_selection=True,object_types={'MESH','EMPTY'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,bake_anim=False,use_mesh_modifiers=True)
    report.append({'asset':col.name,'mesh_groups':len(groups),'vertices':vertices,'triangles':tris})
    for ob in list(stage.objects):
        me=ob.data;bpy.data.objects.remove(ob,do_unlink=True)
        if isinstance(me,bpy.types.Mesh) and me.users==0:bpy.data.meshes.remove(me)
    bpy.data.collections.remove(stage)
json.dump({'assets':report},open(OUT+'/game_mesh_report.json','w',encoding='utf-8'),ensure_ascii=False,indent=2)
print(json.dumps(report,ensure_ascii=False))
# This operation does not overwrite the detailed source blend.
