exec(compile(open('E:/UnityProgram/VirtualView/ArtSource/WitchGarden/Scripts/garden_lib.py',encoding='utf-8-sig').read(),'garden_lib.py','exec'))
# Add small-scale costume features which remain separate editable geometry.
COL=bpy.data.collections['WG_14_FairyWitch']
if not any(o.name.startswith('Hat flower petal') for o in COL.objects):
    mat=material('hat flower pale lilac',(.7,.39,.73),0,.42)
    for j in range(5):
        a=j*2*pi/5;o=sphere('Hat flower petal',(-.12+.026*cos(a),-.114,1.217+.026*sin(a)),(.022,.009,.031),mat,20);o.rotation_euler.y=-a
    sphere('Hat flower centre',(-.12,-.127,1.217),(.012,.008,.012),lightmat)
    tube('Hat hanging floral sprig',[(-.12,-.116,1.2),(-.16,-.13,1.165),(-.19,-.14,1.13)],.003,green)
    for j in range(5):sphere('Hat sprig bud',(-.15-j*.01,-.136,1.18-j*.012),(.009,.006,.013),mat,16)
    # White shoulder capelet, fluted around the shoulder line.
    vs=[]
    for i in range(6):
        t=i/5;r=.04+.095*t
        for j in range(64):
            a=j*2*pi/64;vs.append((r*cos(a),r*sin(a),.874-.065*t+.006*cos(a*8)*t))
    fs=[(i*64+j,i*64+(j+1)%64,(i+1)*64+(j+1)%64,(i+1)*64+j) for i in range(5) for j in range(64)]
    ob=mesh('Ivory shoulder capelet',vs,fs,material('dress warm ivory',(.86,.76,.6)))
    so=ob.modifiers.new('Capelet cloth','SOLIDIFY');so.thickness=.003
    tube('Capelet gold hem',vs[-64:]+[vs[-64]],.003,gold)
# Fix overly dense Bezier sampling without modifying the editable control points.
for c in scene.collection.children:
    if not c.name.startswith('WG_'):continue
    for o in c.all_objects:
        if o.type=='CURVE':
            o.data.resolution_u=2 if max(len(s.bezier_points) for s in o.data.splines)>24 else 6
names=sorted(c.name for c in scene.collection.children if c.name.startswith('WG_') and c.name!='WG_Studio')
manifest=[]
for name in names:
    show(name,render=False)
    col=bpy.data.collections[name];lo,hi=bounds(col)
    stats=export_asset(name)
    stats.update({'asset':name,'dimensions_m':[round(float(x),4) for x in hi-lo], 'source_objects':len(col.all_objects),'fbx':'Exports/'+name+'.fbx'})
    manifest.append(stats)
with open(ROOT+'/asset_manifest.json','w',encoding='utf-8') as f:json.dump(manifest,f,ensure_ascii=False,indent=2)
show('WG_01_Greenhouse',render=False);save()
print(json.dumps(manifest,ensure_ascii=False))
