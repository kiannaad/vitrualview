using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace WitchGarden.Editor
{
    public static class WitchGardenBuilder
    {
        const string Root = "Assets/WitchGarden";
        static Material stone, grass, rock, wood, gold, mint, pink, purple, glow, glass;
        static Transform group;
        [MenuItem("Witch Garden/Create Prototype Scene")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Directory.CreateDirectory(Root + "/Materials");
            Directory.CreateDirectory(Root + "/Scenes");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Random.InitState(37);
            stone = Mat("Ivory Stone", new Color(.79f,.73f,.79f));
            grass = Mat("Mint Turf", new Color(.31f,.59f,.51f));
            rock = Mat("Lavender Rock", new Color(.38f,.32f,.48f));
            wood = Mat("Mulberry Wood", new Color(.29f,.19f,.30f));
            gold = Mat("Warm Brass", new Color(.88f,.66f,.30f));
            mint = Mat("Sage Frame", new Color(.28f,.55f,.53f));
            pink = Mat("Rose Petals", new Color(.94f,.47f,.73f));
            purple = Mat("Lilac Petals", new Color(.60f,.42f,.82f));
            glow = Mat("Starlight", new Color(1,.81f,.40f), true);
            glass = Mat("Glass", new Color(.49f,.85f,.85f,.14f));
            glass.SetFloat("_Mode", 3); glass.SetInt("_SrcBlend",5); glass.SetInt("_DstBlend",10);
            glass.SetInt("_ZWrite",0); glass.EnableKeyword("_ALPHAPREMULTIPLY_ON"); glass.renderQueue=3000;
            group = new GameObject("01 - Moonflower Island").transform;
            Island(Vector3.zero, 10);
            Path(new Vector3(0,.16f,-9),new Vector3(0,.16f,8), 3);
            for (int i=0;i<8;i++)
            {
                float z=-7+i*2;
                Planter(new Vector3(-4,0,z)); Planter(new Vector3(4,0,z));
            }
            Arch(new Vector3(0,0,-8),3.8f,4.5f);
            Sign(new Vector3(-2.6f,1.8f,-8),"星露庭院\nSTARDEW GARDEN",gold,.1f);
            Sign(new Vector3(2.8f,1.9f,-4),"01  月光花圃\n[E] 浇灌月光花",mint,.08f);
            var basin=Shape("Moonwater Pedestal",PrimitiveType.Cylinder,new Vector3(-2.4f,.6f,-3),new Vector3(.9f,.6f,.9f),stone);
            Shape("Water Bowl",PrimitiveType.Sphere,new Vector3(-2.4f,1.25f,-3),new Vector3(1.3f,.3f,1.3f),gold).transform.SetParent(basin.transform,true);
            var water=Shape("Moonwater",PrimitiveType.Sphere,new Vector3(-2.4f,1.45f,-3),Vector3.one*.55f,glow,false); water.transform.SetParent(basin.transform,true);
            var blossoms=new GameObject("Awakened Flowers"); blossoms.transform.SetParent(group);
            for(int i=0;i<14;i++) Flower(new Vector3(-4+Random.Range(-.8f,.8f),.7f,-4+Random.Range(-1.8f,1.8f)),blossoms.transform,glow);
            blossoms.SetActive(false);
            var wi=basin.AddComponent<WitchGardenInteractable>(); wi.Prompt="用月光水唤醒花圃"; wi.Targets=new[]{blossoms.transform}; wi.Glow=Lamp(new Vector3(-2.4f,2,-3),new Color(.4f,1,.85f),.8f);
            group = new GameObject("02 - Sunlight Conservatory").transform;
            Island(new Vector3(-5,0,15),8);
            Path(new Vector3(0,.16f,7), new Vector3(-5,.16f,15),3);
            Conservatory(new Vector3(-5,0,15));
            Sign(new Vector3(-1.7f,1.8f,11),"02  日光温室\n[E] 转动光镜",mint,.08f);
            Shape("Mirror Plinth",PrimitiveType.Cylinder,new Vector3(-5,.6f,14),new Vector3(1.3f,.6f,1.3f),stone);
            var mirror=Shape("Rotating Sun Mirror",PrimitiveType.Cylinder,new Vector3(-5,1.9f,14),new Vector3(1.5f,.12f,1.5f),gold);
            mirror.transform.rotation=Quaternion.Euler(60,0,0);
            var lens=Shape("Mirror Face",PrimitiveType.Cylinder,new Vector3(-5,1.9f,14),new Vector3(1.25f,.13f,1.25f),glow,false); lens.transform.SetParent(mirror.transform,true); lens.transform.rotation=mirror.transform.rotation;
            group = new GameObject("03 - Star Tree Island").transform;
            Island(new Vector3(8,0,29),8);
            var bridge=new GameObject("Growing Vine Bridge"); bridge.transform.SetParent(group);
            var bridgeGroup=group; group=bridge.transform;
            Path(new Vector3(-1,.16f,19),new Vector3(7,.16f,24),3);
            for(int side=-1;side<=1;side+=2)
            {
                var a=new Vector3(-1,1.1f,19)+new Vector3(-.53f,0,.85f)*side*1.4f;
                var b=new Vector3(7,1.1f,24)+new Vector3(-.53f,0,.85f)*side*1.4f;
                Beam("Vine Handrail",a,b,.12f,mint);
                for(int n=0;n<=8;n++) { var p=Vector3.Lerp(a,b,n/8f); Beam("Rail Post",p-Vector3.up,p,.1f,gold); }
            }
            group=bridgeGroup;
            // A narrow permanent stepping path keeps the prototype traversable before activation.
            var stepping=new GameObject("Dormant Stepping Stones"); stepping.transform.SetParent(group);
            for(int i=0;i<=10;i++) Shape("Stepping Stone",PrimitiveType.Cube,Vector3.Lerp(new Vector3(-1,.02f,19),new Vector3(7,.02f,24),i/10f),new Vector3(1.1f,.18f,1.1f),rock);
            bridge.SetActive(false);
            var mi=mirror.AddComponent<WitchGardenInteractable>(); mi.Kind=1; mi.Prompt="转动光镜，让藤蔓桥生长（0/3）"; mi.Targets=new[]{bridge.transform};
            Path(new Vector3(7,.16f,24),new Vector3(8,.16f,28),3);
            Tree(new Vector3(8,0,30));
            Sign(new Vector3(5,1.8f,26),"03  星辉树庭\n[E] 注入星光",mint,.08f);
            var altar=Shape("Star Altar",PrimitiveType.Cylinder,new Vector3(8,.65f,26),new Vector3(1.4f,.65f,1.4f),stone);
            var crystal=Shape("Star Crystal",PrimitiveType.Cube,new Vector3(8,1.7f,26),new Vector3(.5f,.8f,.5f),glow); crystal.transform.rotation=Quaternion.Euler(0,45,25); crystal.transform.SetParent(altar.transform,true);
            var stars=new GameObject("Awakened Starlights"); stars.transform.SetParent(group);
            for(int i=0;i<30;i++) { float a=i*2.4f; var p=new Vector3(8+Mathf.Cos(a)*2.3f,1.8f+i*.2f,30+Mathf.Sin(a)*2.3f); Shape("Star",PrimitiveType.Sphere,p,Vector3.one*.12f,glow,false).transform.SetParent(stars.transform,true); }
            stars.SetActive(false);
            var ti=altar.AddComponent<WitchGardenInteractable>(); ti.Kind=2; ti.Prompt="向星辉树注入星光"; ti.Targets=new[]{stars.transform}; ti.Glow=Lamp(new Vector3(8,5,29),new Color(1,.55f,.8f),.5f);
            group=new GameObject("04 - Sky and Lighting").transform;
            for(int i=0;i<16;i++)
            {
                var p=new Vector3(Random.Range(-35,35),Random.Range(-9,-4),Random.Range(-15,45));
                Shape("Cloud",PrimitiveType.Sphere,p,new Vector3(Random.Range(6,13),1.5f,Random.Range(3,6)),stone,false);
            }
            var sun=new GameObject("Sunset Sun").AddComponent<Light>(); sun.type=LightType.Directional; sun.intensity=1.1f; sun.color=new Color(1,.84f,.75f); sun.transform.rotation=Quaternion.Euler(38,-35,0); sun.shadows=LightShadows.Soft;
            RenderSettings.ambientLight=new Color(.53f,.47f,.65f);
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.fog=true; RenderSettings.fogColor=new Color(.65f,.59f,.79f); RenderSettings.fogMode=FogMode.ExponentialSquared; RenderSettings.fogDensity=.009f;
            var sky=new Material(Shader.Find("Skybox/Procedural")); sky.SetColor("_SkyTint",new Color(.57f,.51f,.75f)); sky.SetColor("_GroundColor",new Color(.65f,.55f,.68f)); sky.SetFloat("_AtmosphereThickness",.7f); SaveMaterial(sky,"Twilight Sky"); RenderSettings.skybox=AssetDatabase.LoadAssetAtPath<Material>(Root+"/Materials/Twilight Sky.mat");
            var player=new GameObject("First Person Visitor"); player.transform.position=new Vector3(0,.6f,-7);
            var cc=player.AddComponent<CharacterController>(); cc.height=1.8f; cc.center=new Vector3(0,.9f,0); cc.radius=.3f; cc.stepOffset=.35f;
            var cam=new GameObject("Main Camera").AddComponent<Camera>(); cam.tag="MainCamera"; cam.transform.SetParent(player.transform); cam.transform.localPosition=new Vector3(0,1.65f,0); cam.fieldOfView=65; cam.farClipPlane=220; cam.gameObject.AddComponent<AudioListener>();
            player.AddComponent<WitchGardenPlayer>().View=cam;
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(),Root+"/Scenes/StardewGarden.unity");
            AssetDatabase.SaveAssets();
            if(SceneView.lastActiveSceneView!=null) SceneView.lastActiveSceneView.LookAt(new Vector3(0,1,12),Quaternion.Euler(30,-25,0),38);
            Capture();
            File.WriteAllText("UserSettings/WitchGarden-built.txt","Scene generated. Interactables: "+Object.FindObjectsOfType<WitchGardenInteractable>().Length);
            Debug.Log("WITCH_GARDEN_BUILD_OK");
        }
        static Material Mat(string name,Color color,bool emission=false)
        {
            var m=new Material(Shader.Find("Standard")); m.color=color; m.SetFloat("_Glossiness",.25f);
            if(emission) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor",color*1.5f); }
            SaveMaterial(m,name); return AssetDatabase.LoadAssetAtPath<Material>(Root+"/Materials/"+name+".mat");
        }
        static void SaveMaterial(Material m,string name)
        {
            string path=Root+"/Materials/"+name+".mat";
            var existing=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(existing!=null) { EditorUtility.CopySerialized(m,existing); } else AssetDatabase.CreateAsset(m,path);
        }
        static GameObject Shape(string name,PrimitiveType type,Vector3 pos,Vector3 scale,Material mat,bool solid=true)
        {
            var go=GameObject.CreatePrimitive(type); go.name=name; go.transform.SetParent(group); go.transform.position=pos; go.transform.localScale=scale; go.GetComponent<Renderer>().sharedMaterial=mat;
            if(!solid) Object.DestroyImmediate(go.GetComponent<Collider>()); else if(type == PrimitiveType.Cylinder) { Object.DestroyImmediate(go.GetComponent<Collider>()); go.AddComponent<MeshCollider>().sharedMesh=go.GetComponent<MeshFilter>().sharedMesh; } return go;
        }
        static void Beam(string name,Vector3 a,Vector3 b,float width,Material mat)
        {
            var go=Shape(name,PrimitiveType.Cylinder,(a+b)*.5f,new Vector3(width,(b-a).magnitude*.5f,width),mat,false); go.transform.up=(b-a).normalized;
        }
        static void Island(Vector3 p,float radius)
        {
            Shape("Garden Terrace",PrimitiveType.Cylinder,p-Vector3.up*.35f,new Vector3(radius*2,.35f,radius*2),grass);
            Shape("Floating Rock Core",PrimitiveType.Sphere,p-Vector3.up*2.3f,new Vector3(radius*1.8f,4.5f,radius*1.8f),rock,false);
            for(int i=0;i<12;i++) {float a=i*Mathf.PI/6; var q=p+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*radius*.85f; Shape("Rock Facet",PrimitiveType.Cube,q-Vector3.up*1.3f,new Vector3(2.5f,2.5f,2.5f),rock,false).transform.rotation=Quaternion.Euler(20,i*30,35); }
            for(int i=0;i<12;i++) {float a=i*Mathf.PI/6; var q=p+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*(radius-.5f); Shape("Border Stone",PrimitiveType.Cube,q,new Vector3(1,.35f,.65f),stone).transform.rotation=Quaternion.Euler(0,-i*30,0); }
        }
        static void Path(Vector3 a,Vector3 b,float width)
        {
            int n=Mathf.CeilToInt(Vector3.Distance(a,b)/1.2f);
            for(int i=0;i<=n;i++) {var go=Shape("Walkway",PrimitiveType.Cube,Vector3.Lerp(a,b,(float)i/n),new Vector3(width,.22f,1.3f),stone); go.transform.rotation=Quaternion.LookRotation(b-a); }
        }
        static void Planter(Vector3 p)
        {
            Shape("Flower Bed",PrimitiveType.Cylinder,p+Vector3.up*.25f,new Vector3(1.9f,.25f,1.9f),stone);
            for(int i=0;i<5;i++) Flower(p+new Vector3(Random.Range(-.65f,.65f),.5f,Random.Range(-.65f,.65f)),group,i%2==0?pink:purple);
        }
        static void Flower(Vector3 p,Transform parent,Material petals)
        {
            var previous=group; group=parent;
            Beam("Stem",p,p+Vector3.up*.55f,.055f,mint);
            for(int i=0;i<5;i++) {float a=i*Mathf.PI*2/5; Shape("Petal",PrimitiveType.Sphere,p+Vector3.up*.6f+new Vector3(Mathf.Cos(a),.05f,Mathf.Sin(a))*.19f,new Vector3(.3f,.13f,.3f),petals,false); }
            Shape("Pollen",PrimitiveType.Sphere,p+Vector3.up*.65f,Vector3.one*.18f,glow,false); group=previous;
        }
        static void Arch(Vector3 p,float width,float height)
        {
            for(int side=-1;side<=1;side+=2) { Beam("Gate Post",p+Vector3.right*side*width*.5f,p+Vector3.right*side*width*.5f+Vector3.up*height,.22f,mint); Shape("Gate Finial",PrimitiveType.Sphere,p+Vector3.right*side*width*.5f+Vector3.up*height,Vector3.one*.35f,glow,false); }
            Beam("Gate Lintel",p+new Vector3(-width*.5f,height,0),p+new Vector3(width*.5f,height,0),.22f,gold);
        }
        static void Conservatory(Vector3 p)
        {
            Shape("Greenhouse Floor",PrimitiveType.Cylinder,p,new Vector3(10,.2f,10),stone);
            for(int i=0;i<8;i++)
            {
                float a=i*Mathf.PI/4; var q=p+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*4.7f;
                Beam("Greenhouse Column",q,q+Vector3.up*4,.15f,mint);
                Beam("Roof Rib",q+Vector3.up*4,p+Vector3.up*6.3f,.14f,gold);
                var next=p+new Vector3(Mathf.Cos(a+Mathf.PI/4),0,Mathf.Sin(a+Mathf.PI/4))*4.7f;
                Beam("Eaves",q+Vector3.up*4,next+Vector3.up*4,.14f,mint);
                // Leave the front and bridge-facing sides open for walking.
                if(i==1||i==2||i==3||i==4) {var panel=Shape("Glass Panel",PrimitiveType.Cube,(q+next)*.5f+Vector3.up*2,new Vector3(Vector3.Distance(q,next),3.8f,.04f),glass,false); panel.transform.right=(next-q).normalized; }
            }
            Shape("Roof Star",PrimitiveType.Sphere,p+Vector3.up*6.3f,Vector3.one*.5f,glow,false);
            Planter(p+new Vector3(-2,0,1)); Planter(p+new Vector3(2,0,1));
        }
        static void Tree(Vector3 p)
        {
            Beam("Ancient Trunk",p,p+new Vector3(.4f,6,0),1.1f,wood);
            for(int i=0;i<9;i++)
            {
                float a=i*2.4f; var end=p+new Vector3(Mathf.Cos(a)*3.4f,5+i*.32f,Mathf.Sin(a)*3.4f);
                Beam("Tree Branch",p+Vector3.up*(3+i*.3f),end,.35f,wood);
                Shape("Lilac Crown",PrimitiveType.Sphere,end,new Vector3(3.8f,2.2f,3.5f),i%2==0?pink:purple,false);
            }
            for(int i=0;i<6;i++) {float a=i*Mathf.PI/3; Beam("Tree Root",p+new Vector3(Mathf.Cos(a)*2,.12f,Mathf.Sin(a)*2),p+Vector3.up*1.2f,.35f,wood); }
        }
        static Light Lamp(Vector3 p,Color color,float intensity)
        {
            var l=new GameObject("Magic Light").AddComponent<Light>(); l.transform.SetParent(group); l.transform.position=p; l.color=color; l.intensity=intensity; l.range=8; return l;
        }
        static void Sign(Vector3 p,string text,Material mat,float size)
        {
            Shape("Sign Board",PrimitiveType.Cube,p,new Vector3(2.6f,1,.12f),mat);
            Beam("Sign Post",p-Vector3.up*p.y,p,.1f,gold);
            var go=new GameObject("Sign Label"); go.transform.SetParent(group); go.transform.position=p-new Vector3(0,0,.075f);
            var tm=go.AddComponent<TextMesh>(); tm.text=text; tm.font=AssetDatabase.LoadAssetAtPath<Font>(Root+"/Fonts/simhei.ttf"); tm.fontSize=48; tm.characterSize=.035f; tm.anchor=TextAnchor.MiddleCenter; tm.alignment=TextAlignment.Center; tm.color=Color.white; go.GetComponent<MeshRenderer>().sharedMaterial=tm.font.material;
        }
        [MenuItem("Witch Garden/Capture Preview")]
        public static void Capture()
        {
            Directory.CreateDirectory("UserSettings/WitchGardenPreviews");
            var go=new GameObject("Preview Camera"); var cam=go.AddComponent<Camera>(); cam.fieldOfView=58; cam.farClipPlane=250;
            Preview(cam,new Vector3(28,25,-24),new Vector3(0,1,12),"Overview");
            Preview(cam,new Vector3(0,2.2f,-7),new Vector3(-1,2,10),"FirstPerson");
            Object.DestroyImmediate(go);
        }
        static void Preview(Camera camera,Vector3 position,Vector3 look,string name)
        {
            camera.transform.position=position; camera.transform.LookAt(look);
            var rt=new RenderTexture(1600,1000,24); camera.targetTexture=rt; camera.Render();
            var old=RenderTexture.active; RenderTexture.active=rt; var tex=new Texture2D(1600,1000,TextureFormat.RGB24,false); tex.ReadPixels(new Rect(0,0,1600,1000),0,0); tex.Apply();
            File.WriteAllBytes("UserSettings/WitchGardenPreviews/"+name+".png",tex.EncodeToPNG()); RenderTexture.active=old; camera.targetTexture=null; rt.Release(); Object.DestroyImmediate(rt); Object.DestroyImmediate(tex);
        }
    }
}


