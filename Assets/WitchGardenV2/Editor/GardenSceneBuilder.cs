using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

namespace WitchGarden.V2.Editor
{
    public static class GardenSceneBuilder
    {
        const string Root="Assets/WitchGardenV2";
        public const string ScenePath=Root+"/Scenes/StardewGardenV2.unity";
        static Transform environment,gameplay;
        static Material brass,stone,wood,magic,dew,pink,cloth,skin;
        static GardenGame game;
        static int modelCount;
        static readonly string[] Models={"WG_01_Greenhouse","WG_02_StarTree","WG_03_VineBridge","WG_04_FloatingIsland","WG_05_Moonbell","WG_06_Sunlily","WG_07_Wisteria","WG_08_MoonwaterCan","WG_09_SunMirrorAltar","WG_10_StarLantern","WG_11_ObservatoryGazebo","WG_12_BrassTelescope","WG_13_StoneKit","WG_14_FairyWitch"};
        [MenuItem("Witch Garden/V2/3 - Build Playable Scene")]
        public static void Build()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode before building the scene.");
            var active=EditorSceneManager.GetActiveScene();
            if(active.isDirty && !string.IsNullOrEmpty(active.path))EditorSceneManager.SaveScene(active);
            Directory.CreateDirectory(Root+"/Scenes");Directory.CreateDirectory(Root+"/Generated");Directory.CreateDirectory(Root+"/Prefabs");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            environment=new GameObject("01 · Floating Garden Models").transform;
            gameplay=new GameObject("02 · Gameplay and Wayfinding").transform;
            game=new GameObject("Garden Experience").AddComponent<GardenGame>();game.Sounds=game.gameObject.AddComponent<GardenSound>();
            brass=Mat("Game Brass",new Color(.9f,.68f,.32f),.65f);
            stone=Mat("Game Ivory",new Color(.83f,.77f,.67f));wood=Mat("Game Wood",new Color(.31f,.17f,.13f));
            magic=Mat("Gold Starlight",new Color(1,.76f,.3f),.1f,1.7f);dew=Mat("Moonlight",new Color(.38f,.76f,1),.1f,1.4f);pink=Mat("Rose Starlight",new Color(1,.56f,.79f),.1f,1.5f);
            cloth=Mat("Visitor Sage Sleeves",new Color(.25f,.44f,.39f));skin=Mat("Visitor Hands",new Color(.88f,.63f,.47f));
            var particles=Mat("Dew Particles",Color.white);particles.shader=Shader.Find("Particles/Standard Unlit");particles.SetFloat("_Mode",2);particles.SetInt("_SrcBlend",(int)BlendMode.SrcAlpha);particles.SetInt("_DstBlend",(int)BlendMode.One);particles.SetInt("_ZWrite",0);particles.renderQueue=3000;particles.SetTexture("_MainTex",ParticleTexture());particles.EnableKeyword("_ALPHABLEND_ON");game.ParticleMaterial=particles;
            game.BeamMaterial=magic;
            modelCount=0;
            foreach(var pos in new[]{new Vector3(-9,0,0),new Vector3(9,0,0),new Vector3(9,0,-18)})
            {
                Place(3,pos);IslandCollision(pos);
            }
            var greenhouse=Place(0,new Vector3(-9,.065f,0),1,180);GreenhouseCollision(greenhouse.transform);
            var tree=Place(1,new Vector3(9,.075f,0));game.TreeVisual=tree.AddComponent<GardenVisual>();game.TreeVisual.MagicColor=new Color(.55f,.22f,.33f);
            var trunk=tree.AddComponent<CapsuleCollider>();trunk.center=new Vector3(0,1.5f,0);trunk.height=3;trunk.radius=.48f;
            Place(2,new Vector3(0,.065f,0));BridgeCollision(new Vector3(0,.065f,0),0);
            Place(2,new Vector3(9,.065f,-9),1,90);BridgeCollision(new Vector3(9,.065f,-9),90);
            var gazebo=Place(10,new Vector3(9,.065f,-18),1,180);GazeboCollision(gazebo.transform);
            var telescope=Place(11,new Vector3(9,.34f,-18),.9f,180);
            game.Telescope=Interact(telescope,GardenAction.Telescope,"星海望远镜",new Vector3(0,.95f,0),new Vector3(1.05f,1.5f,1.05f));
            var mirror=Place(8,new Vector3(-9,.32f,-.25f),1,180);
            game.Mirror=Interact(mirror,GardenAction.SunMirror,"温室光镜",new Vector3(0,1.05f,0),new Vector3(1.5f,1.8f,1.4f));
            game.Mirror.MovingParts=mirror.GetComponentsInChildren<Transform>().Where(t=>t.name.Contains("TILT")).OrderBy(t=>t.name).ToArray();
            ColliderBox("Mirror altar body",new Vector3(-9,.57f,-.25f),new Vector3(1.35f,.6f,1.1f));
            var can=Place(7,new Vector3(-11.15f,.94f,2.75f),.82f,180);
            game.Can=Interact(can,GardenAction.WateringCan,"月光浇水壶",new Vector3(0,.22f,0),new Vector3(1.1f,.65f,.8f));
            Cylinder("Can pedestal",new Vector3(-11.15f,.5f,2.75f),.46f,.85f,stone,true);
            Ring("Pedestal piping",new Vector3(-11.15f,.925f,2.75f),.45f,brass);
            var flowerRoot=new GameObject("Interactive Moonbell Bed");flowerRoot.transform.SetParent(gameplay);flowerRoot.transform.position=new Vector3(-7.25f,.12f,3.05f);
            var flowers=new List<GardenVisual>();
            for(int i=0;i<5;i++)
            {
                float a=i*Mathf.PI*2/5;var flower=Place(4,flowerRoot.transform.position+new Vector3(Mathf.Cos(a)*.36f,0,Mathf.Sin(a)*.25f),.88f,i*47);
                flower.transform.SetParent(flowerRoot.transform,true);var visual=flower.AddComponent<GardenVisual>();visual.TouchFlower=true;visual.Growth=.65f;visual.Growing=false;flowers.Add(visual);
            }
            game.FlowerVisuals=flowers.ToArray();game.Flowers=Interact(flowerRoot,GardenAction.FlowerBed,"月光花圃",new Vector3(0,.55f,0),new Vector3(1.4f,1.3f,1.1f));
            var crystal=MakeCrystal(new Vector3(6.65f,1.07f,.6f),.22f,.6f,dew);
            Cylinder("Star crystal pedestal",new Vector3(6.65f,.45f,.6f),.42f,.7f,stone,true);
            game.Crystal=Interact(crystal,GardenAction.StarCrystal,"星露水晶",new Vector3(0,.23f,0),new Vector3(.9f,1.1f,.9f));
            var cv=crystal.AddComponent<GardenVisual>();cv.Float=true;cv.BobHeight=.055f;
            var guide=Place(13,new Vector3(-7.65f,1.4f,3.8f),.47f,180);
            var gv=guide.AddComponent<GardenVisual>();gv.Float=true;gv.BobHeight=.075f;gv.BobSpeed=1.5f;
            Interact(guide,GardenAction.Guide,"花园向导",new Vector3(0,.65f,0),new Vector3(1.4f,1.7f,1));
            game.FirstGate=Gate(new Vector3(-3.72f,1.16f,0),90,"温室光镜尚未接通");
            game.SecondGate=Gate(new Vector3(9,1.16f,-5.25f),0,"星辉树仍在沉睡");
            var beams=new List<GameObject>();
            for(int i=0;i<3;i++)
            {
                var beam=Beam("Sun mirror ray "+i,new[]{new Vector3(-9+(i-1)*.42f,1.75f,-.25f),new Vector3(-7.2f,2.6f,.1f+i*.1f),new Vector3(-3.9f,1.5f,0)},magic,.018f);beam.SetActive(false);beams.Add(beam);
            }
            game.MirrorBeams=beams.ToArray();
            game.TreeEffects=new GameObject("Awakened tree starlights");game.TreeEffects.transform.SetParent(gameplay);
            for(int i=0;i<32;i++)
            {
                float a=i*2.4f;var pos=new Vector3(9+Mathf.Cos(a)*1.9f,1.5f+i*.13f,Mathf.Sin(a)*1.9f);
                var star=MakeCrystal(pos,.035f,.13f,i%2==0?magic:pink);star.transform.SetParent(game.TreeEffects.transform,true);var v=star.AddComponent<GardenVisual>();v.Float=true;v.BobHeight=.13f;
            }
            PointLight("Awakened tree glow",new Vector3(9,3,0),new Color(1,.58f,.81f),2,8).transform.SetParent(game.TreeEffects.transform,true);
            var constellation=new[]{new Vector3(4.5f,8.5f,-45),new Vector3(6.1f,9.1f,-45.5f),new Vector3(7.8f,8.9f,-46),new Vector3(9.3f,8.4f,-45.8f),new Vector3(10.4f,9.2f,-46.4f),new Vector3(12,10,-46),new Vector3(13.5f,9.6f,-45.2f)};
            foreach(var starPos in constellation)MakeCrystal(starPos,.075f,.24f,magic).transform.SetParent(game.TreeEffects.transform,true);
            Beam("Stardew constellation",constellation,dew,.023f).transform.SetParent(game.TreeEffects.transform,true);
            game.TreeEffects.SetActive(false);
            Decorate();CreateSigns();Lighting();CreatePlayer();
            game.Hud=new GameObject("Garden HUD",typeof(RectTransform)).AddComponent<GardenHud>();
            new GameObject("UI Event System",typeof(EventSystem),typeof(StandaloneInputModule));
            foreach(var t in new[]{game.Can,game.Flowers,game.Mirror,game.Crystal,game.Telescope})Waypoint(t);
            GardenNightUpgrade.Upgrade(game);
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(),ScenePath);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
            PlayerSettings.companyName="Witch Garden Workshop";PlayerSettings.productName="星露庭院";PlayerSettings.defaultScreenWidth=1600;PlayerSettings.defaultScreenHeight=900;PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.runInBackground=true;PlayerSettings.colorSpace=ColorSpace.Linear;
            AssetDatabase.SaveAssets();
            if(SceneView.lastActiveSceneView)SceneView.lastActiveSceneView.LookAt(new Vector3(0,0,-6),Quaternion.Euler(32,33,0),32);
            Capture();
            File.WriteAllText("UserSettings/GardenV2Work/scene-build-report.json",JsonUtility.ToJson(new SceneReport{models=modelCount,interactables=UnityEngine.Object.FindObjectsOfType<GardenInteractable>().Length,mirrorPivots=game.Mirror.MovingParts.Length,scene=ScenePath},true));
            Debug.Log("GARDEN_V2_SCENE_READY");
        }
        [Serializable]class SceneReport{public int models,interactables,mirrorPivots;public string scene;}
        static GameObject Place(int index,Vector3 position,float scale=1,float yaw=0)
        {
            string path="Assets/WitchGardenV1/Prefabs/"+Models[index]+".prefab";var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if(!prefab)throw new InvalidOperationException("Missing model "+path);
            var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab);go.transform.SetParent(environment);go.transform.position=position;go.transform.rotation=Quaternion.Euler(0,yaw,0);go.transform.localScale=Vector3.one*scale;modelCount++;
            foreach(var r in go.GetComponentsInChildren<Renderer>()){r.receiveShadows=true;r.shadowCastingMode=ShadowCastingMode.On;}
            return go;
        }
        static Material Mat(string name,Color color,float metal=0,float emission=0)
        {
            string path=Root+"/Materials/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m){m=new Material(Shader.Find("Standard"));AssetDatabase.CreateAsset(m,path);}m.color=color;m.SetFloat("_Metallic",metal);m.SetFloat("_Glossiness",.38f);
            if(emission>0){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",color*emission);}m.enableInstancing=true;EditorUtility.SetDirty(m);return m;
        }
        static GameObject Box(string name,Vector3 p,Vector3 size,Material mat,bool solid=false,Transform parent=null)
        {
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(parent?parent:gameplay);go.transform.position=p;go.transform.localScale=size;go.GetComponent<Renderer>().sharedMaterial=mat;if(!solid)UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());return go;
        }
        static GameObject Cylinder(string name,Vector3 p,float radius,float height,Material mat,bool solid=false)
        {
            var go=GameObject.CreatePrimitive(PrimitiveType.Cylinder);go.name=name;go.transform.SetParent(gameplay);go.transform.position=p;go.transform.localScale=new Vector3(radius*2,height*.5f,radius*2);go.GetComponent<Renderer>().sharedMaterial=mat;
            UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());if(solid)go.AddComponent<MeshCollider>().sharedMesh=go.GetComponent<MeshFilter>().sharedMesh;return go;
        }
        static BoxCollider ColliderBox(string name,Vector3 p,Vector3 size,Transform parent=null)
        {
            var go=new GameObject(name);go.transform.SetParent(parent?parent:gameplay);go.transform.position=p;var b=go.AddComponent<BoxCollider>();b.size=size;return b;
        }
        static GardenInteractable Interact(GameObject go,GardenAction action,string title,Vector3 center,Vector3 size)
        {
            var c=go.AddComponent<GardenInteractable>();c.Action=action;c.Title=title;
            var trigger=go.AddComponent<BoxCollider>();trigger.isTrigger=true;trigger.center=center;trigger.size=size;
            var focus=new GameObject("Interaction focus");focus.transform.SetParent(go.transform,false);focus.transform.localPosition=center;c.Focus=focus.transform;return c;
        }
        static void IslandCollision(Vector3 p)
        {
            var vs=new List<Vector3>{new Vector3(0,.115f,0)};var tris=new List<int>();
            for(int i=0;i<=64;i++){float a=i*Mathf.PI*2/64;vs.Add(new Vector3(Mathf.Cos(a)*4.96f,.115f,Mathf.Sin(a)*4.96f));}
            for(int i=1;i<=64;i++){tris.Add(0);tris.Add(i+1);tris.Add(i);}
            var mesh=new Mesh{name="Garden terrace collision"};mesh.SetVertices(vs);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();
            var go=new GameObject("Walkable island surface");go.transform.SetParent(gameplay);go.transform.position=p;go.AddComponent<MeshCollider>().sharedMesh=PersistMesh(mesh,"TerraceCollider");
        }
        static Mesh PersistMesh(Mesh mesh,string name)
        {
            string path=Root+"/Generated/"+name+".asset";var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(old){EditorUtility.CopySerialized(mesh,old);UnityEngine.Object.DestroyImmediate(mesh);return old;}
            AssetDatabase.CreateAsset(mesh,path);return mesh;
        }
        static void BridgeCollision(Vector3 p,float yaw)
        {
            var root=new GameObject("Bridge walk surface and rails");root.transform.SetParent(gameplay);root.transform.position=p;root.transform.rotation=Quaternion.Euler(0,yaw,0);
            var vs=new List<Vector3>();var tris=new List<int>();
            for(int i=0;i<=40;i++){float x=-4+i*.2f;float y=-.55f*(1-x*x/16)+.08f;vs.Add(new Vector3(x,y,-.83f));vs.Add(new Vector3(x,y,.83f));}
            for(int i=0;i<40;i++){int a=i*2;tris.AddRange(new[]{a,a+1,a+2,a+1,a+3,a+2});}
            var mesh=new Mesh{name="Sagging bridge collider"};mesh.SetVertices(vs);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();root.AddComponent<MeshCollider>().sharedMesh=PersistMesh(mesh,"BridgeCollider");
            foreach(float sign in new[]{-1f,1f})for(int i=0;i<8;i++)
            {
                float x=-3.5f+i;var go=new GameObject("Handrail collision");go.transform.SetParent(root.transform,false);go.transform.localPosition=new Vector3(x,.5f-.55f*(1-x*x/16),sign*.91f);go.AddComponent<BoxCollider>().size=new Vector3(1,.95f,.12f);
            }
        }
        static void GreenhouseCollision(Transform building)
        {
            var floor=ColliderBox("Conservatory floor",new Vector3(-9,.265f,0),new Vector3(5.65f,.18f,5.65f));
            for(int i=0;i<20;i++)
            {
                float a=i*Mathf.PI*2/20;float mid=a+Mathf.PI/20;if(Mathf.Sin(mid)>.94f)continue;
                Vector3 p=new Vector3(-9+Mathf.Cos(mid)*2.98f,1.67f,Mathf.Sin(mid)*2.98f);
                var c=ColliderBox("Conservatory glass collision",p,new Vector3(.91f,2.6f,.12f));c.transform.rotation=Quaternion.Euler(0,-mid*Mathf.Rad2Deg-90,0);
            }
            // Smooth entry ramp follows the visible four steps without snagging the capsule.
            for(int i=0;i<4;i++)ColliderBox("Entry stair collision",new Vector3(-9,.035f+i*.06f,3.85f-i*.24f),new Vector3(2.15f,.12f, .5f));
        }
        static void GazeboCollision(Transform building)
        {
            ColliderBox("Pavilion platform",new Vector3(9,.29f,-18),new Vector3(3.4f,.2f,3.4f));
            for(int i=0;i<8;i++){float a=i*Mathf.PI/4;ColliderBox("Pavilion column",new Vector3(9+1.78f*Mathf.Cos(a),1.45f,-18+1.78f*Mathf.Sin(a)),new Vector3(.2f,2.8f,.2f));}
            ColliderBox("Pavilion entry step",new Vector3(9,.18f,-16.15f),new Vector3(1.3f,.16f,.65f));
        }
        static GameObject Gate(Vector3 p,float yaw,string title)
        {
            var root=new GameObject("Starlight seal - "+title);root.transform.SetParent(gameplay);root.transform.position=p;root.transform.rotation=Quaternion.Euler(0,yaw,0);root.AddComponent<BoxCollider>().size=new Vector3(2,2.25f,.18f);
            var beam=Beam("Seal tracery",new[]{p+Quaternion.Euler(0,yaw,0)*new Vector3(-.87f,-.8f,0),p+Quaternion.Euler(0,yaw,0)*new Vector3(0,.75f,0),p+Quaternion.Euler(0,yaw,0)*new Vector3(.87f,-.8f,0)},dew,.025f);beam.transform.SetParent(root.transform,true);
            var text=WorldText(title,p+Vector3.up*.15f,22,.035f);text.transform.rotation=Quaternion.Euler(0,yaw,0);text.transform.SetParent(root.transform,true);return root;
        }
        static GameObject Beam(string name,Vector3[] points,Material m,float width)
        {
            var go=new GameObject(name);go.transform.SetParent(gameplay);var line=go.AddComponent<LineRenderer>();line.useWorldSpace=true;line.positionCount=points.Length;line.SetPositions(points);line.startWidth=line.endWidth=width;line.sharedMaterial=m;line.numCapVertices=4;return go;
        }
        static void Ring(string name,Vector3 p,float r,Material m)
        {
            var points=new Vector3[49];for(int i=0;i<49;i++){float a=i*Mathf.PI*2/48;points[i]=p+new Vector3(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r);}Beam(name,points,m,.018f);
        }
        static GameObject MakeCrystal(Vector3 p,float r,float height,Material mat)
        {
            var vs=new Vector3[8];vs[6]=Vector3.zero;vs[7]=Vector3.up*height;
            for(int i=0;i<6;i++){float a=i*Mathf.PI/3;vs[i]=new Vector3(Mathf.Cos(a)*r,height*.42f,Mathf.Sin(a)*r);}
            var tris=new List<int>();for(int i=0;i<6;i++)tris.AddRange(new[]{6,(i+1)%6,i,i,(i+1)%6,7});
            var mesh=new Mesh();mesh.vertices=vs;mesh.triangles=tris.ToArray();mesh.RecalculateNormals();
            var go=new GameObject("Star dew crystal");go.transform.SetParent(gameplay);go.transform.position=p;go.AddComponent<MeshFilter>().sharedMesh=PersistMesh(mesh,"Crystal-"+r.ToString("0.000",System.Globalization.CultureInfo.InvariantCulture)+"-"+height.ToString("0.000",System.Globalization.CultureInfo.InvariantCulture));go.AddComponent<MeshRenderer>().sharedMaterial=mat;return go;
        }
        static Light PointLight(string name,Vector3 pos,Color color,float strength,float range)
        {
            var l=new GameObject(name).AddComponent<Light>();l.transform.SetParent(gameplay);l.transform.position=pos;l.color=color;l.intensity=strength;l.range=range;l.shadows=LightShadows.None;return l;
        }
        static Texture2D ParticleTexture()
        {
            string path=Root+"/Generated/DewDot.png";if(!File.Exists(path))
            {
                var tex=new Texture2D(32,32,TextureFormat.RGBA32,false);for(int y=0;y<32;y++)for(int x=0;x<32;x++){float d=Vector2.Distance(new Vector2(x,y),new Vector2(15.5f,15.5f))/16;tex.SetPixel(x,y,new Color(1,1,1,Mathf.Pow(Mathf.Clamp01(1-d),1.5f)));}tex.Apply();File.WriteAllBytes(path,tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);AssetDatabase.ImportAsset(path);
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
        static TextMesh WorldText(string text,Vector3 p,int fontSize=28,float charSize=.032f)
        {
            var go=new GameObject("Garden sign label");go.transform.SetParent(gameplay);go.transform.position=p;go.transform.rotation=Quaternion.Euler(0,180,0);
            var tm=go.AddComponent<TextMesh>();tm.font=AssetDatabase.LoadAssetAtPath<Font>("Assets/WitchGarden/Fonts/simhei.ttf");tm.text=text;tm.fontSize=fontSize;tm.characterSize=charSize;tm.anchor=TextAnchor.MiddleCenter;tm.alignment=TextAlignment.Center;tm.color=new Color(1,.87f,.61f);go.GetComponent<MeshRenderer>().sharedMaterial=tm.font.material;return tm;
        }
        static void Waypoint(GardenInteractable target)
        {
            var crystal=MakeCrystal(target.AimPoint+Vector3.up*.65f,.055f,.14f,magic);var f=crystal.AddComponent<GardenVisual>();f.Float=true;f.BobHeight=.08f;
        }
        static void Decorate()
        {
            UnityEngine.Random.InitState(91);
            foreach(var center in new[]{new Vector3(-9,0,0),new Vector3(9,0,0),new Vector3(9,0,-18)})
            {
                for(int i=0;i<12;i++)
                {
                    float a=i*Mathf.PI*2/12;float r=4.18f;
                    if(Mathf.Abs(Mathf.Sin(a))<.15f)continue;
                    Vector3 p=center+new Vector3(Mathf.Cos(a)*r,.13f,Mathf.Sin(a)*r);
                    if(center.x<0&&p.z>2.6f)continue;
                    var flower=Place(i%2==0?4:5,p,UnityEngine.Random.Range(.65f,.92f),i*41);flower.AddComponent<GardenVisual>().TouchFlower=true;
                    if(i%4==0)
                    {
                        var lantern=Place(9,center+new Vector3(Mathf.Cos(a)*4.55f,.17f,Mathf.Sin(a)*4.55f),.7f);
                        var target=Interact(lantern,GardenAction.Lantern,"星灯笼",new Vector3(0,.4f,0),new Vector3(.8f,1,.8f));
                        var visual=lantern.AddComponent<GardenVisual>();visual.DesiredGlow=.4f;visual.MagicColor=new Color(1,.6f,.2f);
                        var l=PointLight("Lantern pool",lantern.transform.position+Vector3.up*.4f,new Color(1,.74f,.4f),.45f,3);l.transform.SetParent(lantern.transform,true);
                    }
                    if(i%3==0)Place(6,center+new Vector3(Mathf.Cos(a)*4.9f,-.85f,Mathf.Sin(a)*4.9f),.7f,i*30+90);
                }
            }
            for(int i=0;i<3;i++)Place(6,new Vector3(-2.6f+i*2.6f,-.25f,-.95f),.5f);
            // Stone kit is available as a placed inspection corner and as an editable reusable prefab.
            Place(12,new Vector3(-11.4f,.11f,-2.6f),.6f,0);
        }
        static void CreateSigns()
        {
            foreach(var item in new[]{new KeyValuePair<Vector3,string>(new Vector3(-10.25f,1.18f,1.05f),"星露庭院\n月光花圃 · 日光温室"),new KeyValuePair<Vector3,string>(new Vector3(5,1.12f,1.65f),"星辉树庭\nE · 向水晶注入星露"),new KeyValuePair<Vector3,string>(new Vector3(10.45f,1.12f,-14.5f),"星海观景亭\nE · 使用望远镜")})
            {
                var p=item.Key;var root=new GameObject("Visitor wayfinding").transform;root.SetParent(gameplay);root.position=p;
                var board=Box("Wayfinding sign",p,new Vector3(1.7f,.7f,.08f),wood);board.transform.SetParent(root,true);
                var stem=Box("Sign stem",p-Vector3.up*.55f,new Vector3(.07f,1.1f,.07f),brass);stem.transform.SetParent(root,true);
                var text=WorldText(item.Value,p+new Vector3(0,0,.055f),28,.031f);text.transform.SetParent(root,true);text.gameObject.AddComponent<GardenSignFace>();
                string textPath=Root+"/Materials/Depth tested wayfinding.mat";var textMaterial=AssetDatabase.LoadAssetAtPath<Material>(textPath);
                if(!textMaterial){textMaterial=new Material(Shader.Find("WitchGarden/V2/WorldText"));AssetDatabase.CreateAsset(textMaterial,textPath);}
                textMaterial.mainTexture=text.font.material.mainTexture;text.GetComponent<Renderer>().sharedMaterial=textMaterial;
                Vector3 approach=p.x<0?new Vector3(-9,0,4f):(p.z<-10?new Vector3(9,0,-12):new Vector3(3,0,0));
                Vector3 face=approach-p;face.y=0;root.rotation=Quaternion.LookRotation(face);
            }
        }
        static void Lighting()
        {
            var sun=new GameObject("Dusk sunlight").AddComponent<Light>();sun.type=LightType.Directional;sun.color=new Color(1,.83f,.73f);sun.intensity=1.15f;sun.transform.rotation=Quaternion.Euler(38,-38,0);sun.shadows=LightShadows.Soft;sun.shadowBias=.05f;
            RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.56f,.52f,.73f);RenderSettings.ambientEquatorColor=new Color(.65f,.55f,.65f);RenderSettings.ambientGroundColor=new Color(.35f,.31f,.44f);RenderSettings.ambientIntensity=1;
            var sky=AssetDatabase.LoadAssetAtPath<Material>(Root+"/Materials/Dusk Sky.mat");if(!sky){sky=new Material(Shader.Find("WitchGarden/V2/DuskSky"));AssetDatabase.CreateAsset(sky,Root+"/Materials/Dusk Sky.mat");}RenderSettings.skybox=sky;RenderSettings.sun=sun;
            RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.006f;RenderSettings.fogColor=new Color(.73f,.62f,.77f);
            QualitySettings.shadowDistance=55;QualitySettings.antiAliasing=4;QualitySettings.pixelLightCount=4;
            PointLight("Conservatory warm bounce",new Vector3(-9,3,0),new Color(1,.81f,.56f),1.1f,7);
            PointLight("Moonflower blue bounce",new Vector3(-7.2f,1.4f,3),new Color(.4f,.64f,1),.5f,3);
            var clouds=new GameObject("Distant clouds");clouds.transform.SetParent(environment);
            for(int i=0;i<12;i++)
            {
                var go=GameObject.CreatePrimitive(PrimitiveType.Sphere);go.name="Soft cloud";go.transform.SetParent(clouds.transform);go.transform.position=new Vector3(UnityEngine.Random.Range(-35,35),UnityEngine.Random.Range(-10,-7),UnityEngine.Random.Range(-35,15));go.transform.localScale=new Vector3(UnityEngine.Random.Range(8,15),1.2f,UnityEngine.Random.Range(4,8));go.GetComponent<Renderer>().sharedMaterial=stone;go.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            }
        }
        static void CreatePlayer()
        {
            var body=GameObject.CreatePrimitive(PrimitiveType.Capsule);body.name="Visitor · Capsule First Person";body.layer=8;body.transform.position=new Vector3(-9,.32f,4.75f);body.transform.rotation=Quaternion.Euler(0,180,0);body.GetComponent<Renderer>().enabled=false;UnityEngine.Object.DestroyImmediate(body.GetComponent<Collider>());
            var cc=body.AddComponent<CharacterController>();cc.height=1.75f;cc.center=new Vector3(0,.875f,0);cc.radius=.27f;cc.stepOffset=.32f;cc.slopeLimit=48;cc.skinWidth=.035f;
            var cam=new GameObject("First Person Camera").AddComponent<Camera>();cam.tag="MainCamera";cam.transform.SetParent(body.transform,false);cam.transform.localPosition=new Vector3(0,1.62f,0);cam.fieldOfView=68;cam.nearClipPlane=.025f;cam.farClipPlane=150;cam.allowHDR=true;cam.allowMSAA=true;cam.gameObject.AddComponent<AudioListener>();
            cam.gameObject.AddComponent<GardenBloom>().BloomShader=Shader.Find("Hidden/WitchGarden/V2/Bloom");
            var motor=body.AddComponent<GardenMotor>();motor.View=cam;motor.Spawn=body.transform.position;motor.SpawnYaw=180;game.Player=motor;
            foreach(float s in new[]{-1f,1f})
            {
                var hand=new GameObject(s<0?"Left square hand":"Right square hand");hand.transform.SetParent(cam.transform,false);hand.transform.localPosition=new Vector3(s*.25f,-.26f,.52f);
                var sleeve=Box("Sage sleeve",Vector3.zero,new Vector3(.09f,.1f,.22f),cloth,false,hand.transform);sleeve.transform.localPosition=new Vector3(0,0,-.04f);
                var palm=Box("Square hand",Vector3.zero,new Vector3(.085f,.085f,.11f),skin,false,hand.transform);palm.transform.localPosition=new Vector3(0,0,.12f);
                foreach(var t in hand.GetComponentsInChildren<Transform>())t.gameObject.layer=8;
                foreach(var r in hand.GetComponentsInChildren<Renderer>())r.shadowCastingMode=ShadowCastingMode.Off;
                if(s>0)motor.RightHand=hand.transform;else motor.LeftHand=hand.transform;
            }
            var held=Place(7,Vector3.zero,.24f,0);held.name="Held moonwater can";held.transform.SetParent(cam.transform,false);held.transform.localPosition=new Vector3(.22f,-.29f,.58f);held.transform.localRotation=Quaternion.Euler(0,180,-10);held.transform.localScale=Vector3.one*.24f;held.SetActive(false);motor.HeldCan=held.transform;
            foreach(var r in held.GetComponentsInChildren<Renderer>())r.shadowCastingMode=ShadowCastingMode.Off;
        }
        [MenuItem("Witch Garden/V2/Capture Scene Preview")]
        public static void Capture()
        {
            Directory.CreateDirectory("UserSettings/GardenV2Previews");
            var go=new GameObject("V1 preview camera");var c=go.AddComponent<Camera>();c.allowHDR=true;c.farClipPlane=180;c.fieldOfView=52;
            c.orthographic=true;c.orthographicSize=13;Shot(c,new Vector3(25,22,24),new Vector3(0,0,-7),"Overview");c.orthographic=false;
            Shot(c,new Vector3(-9,1.8f,4.75f),new Vector3(-9,1.7f,0),"Entrance");
            UnityEngine.Object.DestroyImmediate(go);
        }
        public static void Shot(Camera c,Vector3 pos,Vector3 target,string name)
        {
            c.transform.position=pos;c.transform.LookAt(target);var rt=new RenderTexture(1600,1000,24,RenderTextureFormat.ARGB32);c.targetTexture=rt;c.Render();var old=RenderTexture.active;RenderTexture.active=rt;var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);tex.Apply();File.WriteAllBytes("UserSettings/GardenV2Previews/"+name+".png",tex.EncodeToPNG());RenderTexture.active=old;c.targetTexture=null;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(tex);
        }
    }
}

