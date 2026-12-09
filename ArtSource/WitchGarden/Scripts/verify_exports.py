import bpy,json,math,os
ROOT='E:/UnityProgram/VirtualView/ArtSource/WitchGarden'
manifest=json.load(open(ROOT+'/asset_manifest.json',encoding='utf-8'))
original=bpy.context.scene
check=bpy.data.scenes.new('FBX_VERIFICATION');bpy.context.window.scene=check
report=[]
for row in manifest:
    before=set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=ROOT+'/'+row['fbx'])
    added=set(bpy.data.objects)-before;meshes=[o for o in added if o.type=='MESH']
    nv=sum(len(o.data.vertices) for o in meshes);nt=0;bad=0
    for o in meshes:
        o.data.calc_loop_triangles();nt+=len(o.data.loop_triangles)
        bad+=sum(1 for v in o.data.vertices if not all(math.isfinite(x) for x in v.co))
    keys=[k.name for o in meshes if o.data.shape_keys for k in o.data.shape_keys.key_blocks]
    pivots=sum(o.type=='EMPTY' for o in added)
    passed=nv==row['vertices'] and nt==row['triangles'] and len(meshes)==row['objects'] and bad==0
    if row['asset']=='WG_05_Moonbell':passed=passed and 'WindSway' in keys
    if row['asset']=='WG_09_SunMirrorAltar':passed=passed and pivots>=3
    if row['asset']=='WG_12_BrassTelescope':passed=passed and pivots>=1
    report.append({'asset':row['asset'],'pass':passed,'vertices':nv,'triangles':nt,'meshes':len(meshes),'pivot_empties':pivots,'shape_keys':keys,'nonfinite_vertices':bad})
    for o in added:
        data=o.data;bpy.data.objects.remove(o,do_unlink=True)
        if isinstance(data,bpy.types.Mesh) and data.users==0:bpy.data.meshes.remove(data)
bpy.context.window.scene=original;bpy.data.scenes.remove(check)
with open(ROOT+'/verification.json','w',encoding='utf-8') as f:json.dump({'date':'2026-12-02','pass':all(r['pass'] for r in report),'assets':report},f,ensure_ascii=False,indent=2)
print(json.dumps({'pass':all(r['pass'] for r in report),'checked':len(report),'failures':[r for r in report if not r['pass']]},ensure_ascii=False))
