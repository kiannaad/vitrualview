using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace WitchGarden.V2.Editor
{
    public static class GardenNightUpgrade
    {
        const string Root="Assets/WitchGardenV2";
        static Material white,slate,metal,cyan,gold,glass;
        static Transform room,detail;
        [Serializable]class DialogueFile{public string voice;public GardenGuide.Line[] lines;}
        public static void Upgrade(GardenGame game)
        {
            Directory.CreateDirectory(Root+"/Materials");Directory.CreateDirectory(Root+"/Generated");
            game.FirstGate.SetActive(false);game.SecondGate.SetActive(false);
            detail=new GameObject("03 · Moonlit Botanical Decoration").transform;
            ConfigureHand(game.Player);NightLighting();PaintExistingModels();SetupFlowerContacts();
            room=new GameObject("04 · Modern Visitor Reception").transform;room.position=new Vector3(1000,0,45);
            white=Mat("Reception porcelain",new Color(.77f,.81f,.87f));slate=Mat("Reception graphite",new Color(.055f,.075f,.11f),.35f);
            metal=Mat("Reception titanium",new Color(.31f,.39f,.47f),.7f);cyan=Mat("Cyan light strips",new Color(.26f,.8f,1),.1f,2);
            gold=Mat("Gate gold",new Color(.9f,.66f,.28f),.65f,.2f);
            glass=Mat("Reception blue glazing",new Color(.26f,.57f,.75f,.16f));glass.shader=Shader.Find("WitchGarden/V2/Glass");glass.color=new Color(.26f,.57f,.75f,.16f);
            CreateReception(game);
            game.EntrancePortal=CreatePortal("Modern room · Star Gate",new Vector3(1000,1.65f,39.6f),true,new Vector3(-9,.25f,5.25f),180,new Vector3(-9,2.1f,5.8f),new Vector3(-9,1.8f,0));
            game.ReturnPortal=null; // The visitor enters once; no gate occupies the garden landing.
            SetupGuide(game);
            AddPlants(game);GardenVegetationFactory.Decorate(detail,room,game.ParticleMaterial);
            foreach(var f in UnityEngine.Object.FindObjectsOfType<GardenVisual>())if(f.TouchFlower)AddContactTrigger(f);
            foreach(var child in game.TreeEffects.GetComponentsInChildren<Transform>(true).Where(t=>t!=game.TreeEffects.transform&&t.parent==game.TreeEffects.transform&&t.position.z<-35).ToArray())child.SetParent(detail,true);
            game.Player.Spawn=new Vector3(1000,.15f,48.3f);game.Player.SpawnYaw=180;game.Player.transform.position=game.Player.Spawn;game.Player.transform.rotation=Quaternion.Euler(0,180,0);
            game.Player.View.GetComponent<GardenBloom>().Strength=.34f;
            GardenScenePolish.Apply(game);GardenLightingPolish.Apply(game);LumiRigBuilder.Apply();GardenInteractionUpgrade.Apply();game.EntrancePortal.PreviewCamera.Render();
            AssetDatabase.SaveAssets();
        }
        static void ConfigureHand(GardenMotor player)
        {
            if(player.LeftHand)UnityEngine.Object.DestroyImmediate(player.LeftHand.gameObject);player.LeftHand=null;
            player.RightHand.localPosition=new Vector3(.32f,-.34f,.59f);player.RightHand.localRotation=Quaternion.Euler(0,0,-10);
            var sleeve=player.RightHand.Find("Sage sleeve");sleeve.localScale=new Vector3(.12f,.14f,.36f);sleeve.localPosition=new Vector3(0,0,-.045f);
            var palm=player.RightHand.Find("Square hand");palm.localScale=new Vector3(.112f,.112f,.14f);palm.localPosition=new Vector3(0,0,.17f);
            player.HeldCan.SetParent(player.RightHand,false);player.HeldCan.localPosition=new Vector3(-.065f,.015f,.22f);player.HeldCan.localRotation=Quaternion.Euler(0,180,-10);player.HeldCan.localScale=Vector3.one*.24f;
        }
        static Material Mat(string name,Color color,float metallic=0,float emission=0,string shader="Standard")
        {
            string path=Root+"/Materials/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m){m=new Material(Shader.Find(shader));AssetDatabase.CreateAsset(m,path);}m.shader=Shader.Find(shader);m.color=color;
            if(m.HasProperty("_Metallic"))m.SetFloat("_Metallic",metallic);
            if(m.HasProperty("_Glossiness"))m.SetFloat("_Glossiness",.4f);
            if(m.HasProperty("_EmissionColor")){m.SetColor("_EmissionColor",color*emission);if(emission>0)m.EnableKeyword("_EMISSION");}
            m.enableInstancing=true;EditorUtility.SetDirty(m);return m;
        }
        static void PaintExistingModels()
        {
            var cache=new Dictionary<Material,Material>();
            foreach(var renderer in UnityEngine.Object.FindObjectsOfType<Renderer>(true))
            {
                if(renderer is ParticleSystemRenderer||renderer is LineRenderer||renderer.GetComponent<TextMesh>()||(room&&renderer.transform.IsChildOf(room)))continue;
                var materials=renderer.sharedMaterials;
                for(int i=0;i<materials.Length;i++)
                {
                    var source=materials[i];if(!source)continue;
                    if(source.shader.name.StartsWith("WitchGarden/V2/Toon")||source.shader.name=="WitchGarden/V2/Glass"||source.shader.name=="WitchGarden/V2/Portal")continue;
                    if(!cache.TryGetValue(source,out Material m))
                    {
                        bool transparent=source.shader.name.Contains("/Glass");
                        string safe=System.Text.RegularExpressions.Regex.Replace(source.name,"[^a-zA-Z0-9_-]","_");string path=Root+"/Materials/Painted_"+safe+".mat";
                        m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(Shader.Find(transparent?"WitchGarden/V2/Glass":"WitchGarden/V2/Toon"));AssetDatabase.CreateAsset(m,path);}
                        m.shader=Shader.Find(transparent?"WitchGarden/V2/Glass":"WitchGarden/V2/Toon");m.color=source.color;
                        if(!transparent)
                        {
                            string name=source.name.ToLowerInvariant();
                            Color emission=source.HasProperty("_EmissionColor")?source.GetColor("_EmissionColor"):Color.black;m.SetColor("_EmissionColor",emission*.65f);
                            m.SetFloat("_Metallic",source.HasProperty("_Metallic")?source.GetFloat("_Metallic"):0);
                            bool plant=name.Contains("petal")||name.Contains("lily")||name.Contains("green")||name.Contains("stem_jade")||name.Contains("veins")||name.Contains("sakura")||name.Contains("wisteria");
                            if(plant)m.shader=Shader.Find("WitchGarden/V2/ToonFoliage");
                            bool crown=name.Contains("sakura");m.SetFloat("_WindStrength",plant?(crown?.18f:.075f):0);m.SetFloat("_PlantHeight",crown?7:1.1f);m.SetFloat("_OutlineWidth",plant||name.Contains("silver")?0:.002f);
                            m.SetFloat("_Hanging",name.Contains("wisteria")?1:0);m.SetColor("_ShadeColor",new Color(.23f,.25f,.46f));
                        }
                        m.enableInstancing=true;EditorUtility.SetDirty(m);cache[source]=m;
                    }
                    materials[i]=m;
                }
                renderer.sharedMaterials=materials;
            }
        }
        static void NightLighting()
        {
            var sun=UnityEngine.Object.FindObjectsOfType<Light>().First(l=>l.type==LightType.Directional);sun.name="Moonlight · blue cel shadows";sun.color=new Color(.48f,.6f,1);sun.intensity=.85f;sun.transform.rotation=Quaternion.Euler(42,-32,0);sun.shadowStrength=.68f;
            var sky=Mat("Night starfield",Color.white,0,0,"WitchGarden/V2/NightSky");sky.SetFloat("_StarIntensity",2);RenderSettings.skybox=sky;RenderSettings.sun=sun;
            RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.15f,.18f,.34f);RenderSettings.ambientEquatorColor=new Color(.11f,.12f,.23f);RenderSettings.ambientGroundColor=new Color(.055f,.07f,.13f);
            RenderSettings.fogColor=new Color(.035f,.045f,.105f);RenderSettings.fogDensity=.005f;QualitySettings.shadowDistance=55;QualitySettings.antiAliasing=4;
            var clouds=GameObject.Find("Distant clouds");if(clouds)clouds.SetActive(false);
        }
        static GameObject Cube(string name,Transform parent,Vector3 p,Vector3 size,Material material,bool solid=true)
        {
            var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=name;o.transform.SetParent(parent,false);o.transform.localPosition=p;o.transform.localScale=size;o.GetComponent<Renderer>().sharedMaterial=material;
            if(!solid)UnityEngine.Object.DestroyImmediate(o.GetComponent<Collider>());return o;
        }
        static void Point(string name,Transform parent,Vector3 p,Color color,float intensity,float range)
        {
            var l=new GameObject(name).AddComponent<Light>();l.transform.SetParent(parent,false);l.transform.localPosition=p;l.color=color;l.intensity=intensity;l.range=range;l.shadows=LightShadows.None;
        }
        static TextMesh Text(string name,Transform parent,Vector3 p,string words,float size=.045f)
        {
            var o=new GameObject(name);o.transform.SetParent(parent,false);o.transform.localPosition=p;o.transform.localRotation=Quaternion.Euler(0,180,0);
            var t=o.AddComponent<TextMesh>();t.font=AssetDatabase.LoadAssetAtPath<Font>("Assets/WitchGarden/Fonts/simhei.ttf");t.text=words;t.fontSize=48;t.characterSize=size;t.anchor=TextAnchor.MiddleCenter;t.alignment=TextAlignment.Center;t.color=new Color(.8f,.94f,1);o.GetComponent<MeshRenderer>().sharedMaterial=t.font.material;return t;
        }
        static void CreateReception(GardenGame game)
        {
            Cube("Porcelain reception floor",room,new Vector3(0,-.14f,0),new Vector3(10.2f,.28f,12.2f),white);
            Cube("Acoustic ceiling",room,new Vector3(0,4.3f,0),new Vector3(10.2f,.16f,12.2f),white);
            foreach(float sign in new[]{-1f,1f})
            {
                Cube("Side gallery wall",room,new Vector3(sign*5,2.1f,0),new Vector3(.18f,4.2f,12),white);
                Cube("Door wall wing",room,new Vector3(sign*3.2f,2.1f,-6),new Vector3(3.6f,4.2f,.18f),white);
                Cube("Floor guide light",room,new Vector3(sign*1.45f,.018f,-1.2f),new Vector3(.035f,.015f,8.8f),cyan,false);
                Cube("Wall slate skirting",room,new Vector3(sign*4.88f,.28f,0),new Vector3(.04f,.5f,11.8f),slate,false);
                Cube("Ceiling strip",room,new Vector3(sign*2.5f,4.17f,0),new Vector3(.42f,.035f,9.4f),cyan,false);
                Point("Gallery soft light",room,new Vector3(sign*2.2f,3.7f,-1.8f),new Color(.78f,.87f,1),2.7f,9);
                Point("Gallery rear fill",room,new Vector3(sign*2.2f,3.4f,3.7f),new Color(1,.91f,.81f),2,8);
            }
            Cube("Door lintel wall",room,new Vector3(0,3.92f,-6),new Vector3(2.8f,.76f,.18f),white);
            Cube("Reception rear wall",room,new Vector3(0,2.1f,6),new Vector3(10,4.2f,.18f),white);
            for(int i=-4;i<=4;i++)Cube("Floor tile seam",room,new Vector3(i,.006f,0),new Vector3(.012f,.007f,11.8f),metal,false);
            for(int i=-5;i<=5;i++)Cube("Floor tile seam",room,new Vector3(0,.006f,i),new Vector3(9.8f,.007f,.012f),metal,false);
            Cube("Visitor info terminal",room,new Vector3(3.2f,.75f,-.1f),new Vector3(1.4f,1.5f,.7f),slate);
            Cube("Terminal luminous display",room,new Vector3(3.2f,1.55f,.29f),new Vector3(1.2f,.9f,.04f),slate,false);
            Text("Terminal instructions",room,new Vector3(3.2f,1.55f,.33f),"夜间参观\n自由漫游 · 精灵随行\nE 阅读说明",.026f);
            var terminal=room.Find("Visitor info terminal").gameObject;var info=terminal.AddComponent<GardenInteractable>();info.Action=GardenAction.VisitorInfo;info.Title="参观须知";
            var focus=new GameObject("Info focus").transform;focus.SetParent(terminal.transform,false);focus.localPosition=new Vector3(0,.5f,.6f);info.Focus=focus;
            Cube("Exhibit plinth",room,new Vector3(-3.2f,.55f,-.2f),new Vector3(1.35f,1.1f,1.35f),white);
            var exhibit=Model(4,room,new Vector3(-3.2f,1.1f,-.2f),.72f,180);var flower=exhibit.AddComponent<GardenVisual>();flower.TouchFlower=true;
            Text("Exhibit caption",room,new Vector3(-3.2f,.9f,.51f),"展品预览\n月光铃花",.026f);
            Cube("Visitor bench seat",room,new Vector3(2.9f,.48f,3.5f),new Vector3(2.5f,.16f,.8f),slate);
            foreach(float x in new[]{2f,3.8f})Cube("Bench leg",room,new Vector3(x,.23f,3.5f),new Vector3(.12f,.46f,.65f),metal);
            Text("Room welcome plaque",room,new Vector3(0,2.6f,5.86f),"现代与幻想之间\n一次安静的夜间参观",.055f).transform.localRotation=Quaternion.identity;
        }
        static GardenPortal CreatePortal(string name,Vector3 p,bool garden,Vector3 destination,float yaw,Vector3 view,Vector3 look)
        {
            var root=new GameObject(name);root.transform.position=p;
            foreach(float sign in new[]{-1f,1f})
            {
                Cube("Door frame",root.transform,new Vector3(sign*1.33f,0,0),new Vector3(.18f,3.45f,.28f),garden?metal:gold);
                Cube("Door energy strip",root.transform,new Vector3(sign*1.2f,0,.16f),new Vector3(.035f,3.35f,.04f),cyan,false);
            }
            Cube("Door crown",root.transform,new Vector3(0,1.76f,0),new Vector3(2.85f,.18f,.28f),garden?metal:gold);
            var plane=GameObject.CreatePrimitive(PrimitiveType.Quad);plane.name="Live otherworld surface";plane.transform.SetParent(root.transform,false);plane.transform.localScale=new Vector3(2.36f,3.28f,1);UnityEngine.Object.DestroyImmediate(plane.GetComponent<Collider>());
            string label=garden?"Enter Garden":"Return Reception";
            var rt=AssetDatabase.LoadAssetAtPath<RenderTexture>(Root+"/Generated/"+label+".renderTexture");
            if(!rt){rt=new RenderTexture(512,720,24,RenderTextureFormat.ARGB32);rt.name=label;AssetDatabase.CreateAsset(rt,Root+"/Generated/"+label+".renderTexture");}
            var material=Mat(label+" Portal",new Color(.27f,.6f,1),0,0,"WitchGarden/V2/Portal");material.SetTexture("_MainTex",rt);plane.GetComponent<Renderer>().sharedMaterial=material;
            var camera=new GameObject(label+" Preview Camera").AddComponent<Camera>();camera.transform.position=view;camera.transform.LookAt(look);camera.fieldOfView=58;camera.targetTexture=rt;camera.enabled=false;camera.farClipPlane=85;camera.cullingMask=~((1<<8)|(1<<10));
            var portal=root.AddComponent<GardenPortal>();portal.ToGarden=garden;portal.Destination=destination;portal.ArrivalYaw=yaw;portal.PreviewCamera=camera;
            var trigger=root.AddComponent<BoxCollider>();trigger.isTrigger=true;trigger.size=new Vector3(2.28f,3.2f,.42f);portal.Passage=trigger;
            var interact=root.AddComponent<GardenInteractable>();interact.Action=GardenAction.Portal;interact.Title=garden?"通往星露庭院":"返回现代参观室";interact.Focus=root.transform;
            var runes=new GameObject("Floating gold arch").transform;runes.SetParent(root.transform,false);var line=runes.gameObject.AddComponent<LineRenderer>();line.useWorldSpace=false;line.positionCount=33;line.widthMultiplier=.025f;line.sharedMaterial=cyan;
            for(int i=0;i<33;i++){float a=Mathf.PI*i/32;line.SetPosition(i,new Vector3(Mathf.Cos(a)*1.43f,.55f+Mathf.Sin(a)*1.45f,.04f));}
            Text("Door destination",root.transform,new Vector3(0,2.12f,.1f),garden?"星 露 庭 院":"返 回 参 观 室",.033f);
            foreach(var t in root.GetComponentsInChildren<Transform>())t.gameObject.layer=10;
            Point("Portal light",root.transform,new Vector3(0,.3f,.5f),new Color(.3f,.6f,1),1.2f,4);
            return portal;
        }
        static void SetupGuide(GardenGame game)
        {
            var guide=UnityEngine.Object.FindObjectsOfType<GardenInteractable>().First(t=>t.Action==GardenAction.Guide);
            var old=guide.GetComponent<GardenVisual>();if(old)UnityEngine.Object.DestroyImmediate(old);
            guide.gameObject.name="WG_14_FairyWitch · 露米随行精灵";guide.transform.localScale=Vector3.one*.37f;
            var companion=guide.gameObject.AddComponent<GardenGuide>();var audio=guide.gameObject.AddComponent<AudioSource>();audio.playOnAwake=false;audio.volume=.92f;audio.pitch=1f;audio.spatialBlend=.12f;audio.minDistance=.5f;audio.maxDistance=7;audio.rolloffMode=AudioRolloffMode.Linear;companion.Voice=audio;
            var dialogue=JsonUtility.FromJson<DialogueFile>(File.ReadAllText(Root+"/Audio/dialogue.json"));
            foreach(var line in dialogue.lines)line.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"/Audio/"+line.key+".wav");companion.Lines=dialogue.lines;game.Companion=companion;
            Point("Fairy lantern glow",guide.transform,new Vector3(0,1,0),new Color(.44f,.76f,1),.55f,3.8f);
        }
        static void SetupFlowerContacts(){foreach(var f in UnityEngine.Object.FindObjectsOfType<GardenVisual>())if(f.TouchFlower)AddContactTrigger(f);}
        static void AddContactTrigger(GardenVisual flower)
        {
            if(!flower.GetComponent<CapsuleCollider>()){var c=flower.gameObject.AddComponent<CapsuleCollider>();c.isTrigger=true;c.center=new Vector3(0,.4f,0);c.height=.95f;c.radius=.26f;}
            flower.gameObject.layer=9;
            if(!flower.GetComponentInParent<GardenInteractable>())
            {
                var target=flower.gameObject.AddComponent<GardenInteractable>();target.Action=GardenAction.FlowerTouch;target.Title="月光花";
                var focus=new GameObject("Flower focus").transform;focus.SetParent(flower.transform,false);focus.localPosition=new Vector3(0,.6f,0);target.Focus=focus;
            }
        }
        static GameObject Model(int index,Transform parent,Vector3 p,float scale,float yaw)
        {
            string[] names={"WG_01_Greenhouse","WG_02_StarTree","WG_03_VineBridge","WG_04_FloatingIsland","WG_05_Moonbell","WG_06_Sunlily","WG_07_Wisteria","WG_08_MoonwaterCan","WG_09_SunMirrorAltar","WG_10_StarLantern","WG_11_ObservatoryGazebo","WG_12_BrassTelescope","WG_13_StoneKit","WG_14_FairyWitch"};
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/WitchGardenV1/Prefabs/"+names[index]+".prefab");var o=(GameObject)PrefabUtility.InstantiatePrefab(prefab);o.transform.SetParent(parent,false);o.transform.localPosition=p;o.transform.localScale=Vector3.one*scale;o.transform.localRotation=Quaternion.Euler(0,yaw,0);return o;
        }
        static void AddPlants(GardenGame game)
        {
            // Additional layered flower beds; paths and both bridge mouths remain open.
            UnityEngine.Random.InitState(210);
            foreach(var center in new[]{new Vector3(-9,0,0),new Vector3(9,0,0),new Vector3(9,0,-18)})
                for(int i=0;i<22;i++)
                {
                    float a=i*Mathf.PI*2/22;float x=Mathf.Cos(a),z=Mathf.Sin(a);
                    if(Mathf.Abs(z)<.24f||Mathf.Abs(x)<.28f)continue;
                    if(center.x<0&&z>.58f)continue;
                    for(int j=0;j<2;j++)
                    {
                        float r=3.65f+j*.55f;var plant=Model(i%3==0?5:4,detail,center+new Vector3(x*r,.12f,z*r),UnityEngine.Random.Range(.48f,.8f),i*43+j*20);
                        var visual=plant.AddComponent<GardenVisual>();visual.TouchFlower=true;
                    }
                }
            PaintExistingModels();
        }
    }
}
