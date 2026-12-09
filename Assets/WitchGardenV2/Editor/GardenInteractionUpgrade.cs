using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace WitchGarden.V2.Editor
{
    public static class GardenInteractionUpgrade
    {
        [Serializable] class Dialogue {public string voice;public GardenGuide.Line[] lines;}
        [MenuItem("Witch Garden/V2/Apply Three Island Interactions")]
        public static void Apply()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Exit play mode first");
            var g=UnityEngine.Object.FindObjectOfType<GardenGame>();if(!g)throw new InvalidOperationException("Open garden scene");
            var data=JsonUtility.FromJson<Dialogue>(File.ReadAllText("Assets/WitchGardenV2/Audio/dialogue.json"));
            if(!data.voice.Contains("大肥鱼"))throw new InvalidOperationException("Dafeiyu voice required");
            foreach(var line in data.lines){line.clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/WitchGardenV2/Audio/"+line.key+".wav");if(!line.clip)throw new InvalidOperationException("Missing voice "+line.key);}
            g.Companion.Lines=data.lines;EditorUtility.SetDirty(g.Companion);
            if(!g.Player.GetComponent<GardenInteractionMode>())g.Player.gameObject.AddComponent<GardenInteractionMode>();
            if(!g.Player.GetComponent<GardenWatering>())g.Player.gameObject.AddComponent<GardenWatering>();
            GardenWatering.BindFlowers();
            SetupMirrors(g);
            SetupWishes(g);
            SetupSequence(g);
            GardenSkyBuilder.Apply(g);
            g.FirstGate.SetActive(false);g.SecondGate.SetActive(false);
            EditorSceneManager.MarkSceneDirty(g.gameObject.scene);EditorSceneManager.SaveOpenScenes();AssetDatabase.SaveAssets();
            Debug.Log("GARDEN_INTERACTIONS_APPLIED voice="+data.lines.Length);
            File.WriteAllText("D:/大肥鱼/Media/三岛交互重设计/scene-points.txt",string.Join("\n",g.Mirror.MovingParts.Select(t=>t.name+" "+t.position))+"\nTree "+g.TreeVisual.transform.position+"\nTree bounds "+g.TreeVisual.GetComponentInChildren<Renderer>().bounds);
        }
        public static void Build()
        {
            Apply();GardenBuildDelivery.Validate();
            int missing=UnityEngine.Object.FindObjectsOfType<Transform>(true).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject));if(missing>0)throw new InvalidOperationException("Missing script references: "+missing);
            string folder="Builds/StardewGardenV3-Interactions";Directory.CreateDirectory(folder);
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{GardenSceneBuilder.ScenePath},locationPathName=folder+"/StardewGarden.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
            var summary=report.summary;
            File.WriteAllText("D:/大肥鱼/Media/三岛交互重设计/build-report.json",JsonUtility.ToJson(new BuildReport{success=summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded,result=summary.result.ToString(),errors=summary.totalErrors,warnings=summary.totalWarnings,seconds=summary.totalTime.TotalSeconds,path=Path.GetFullPath(folder+"/StardewGarden.exe"),utc=DateTime.UtcNow.ToString("O")},true));
        }
        [Serializable]class BuildReport {public bool success;public string result,path,utc;public int errors,warnings;public double seconds;}
        static void SetupMirrors(GardenGame g)
        {
            var old=g.transform.Find("Three moonlight mirrors");if(old)UnityEngine.Object.DestroyImmediate(old.gameObject);
            foreach(var part in g.Mirror.MovingParts){GameObjectUtility.RemoveMonoBehavioursWithMissingScript(part.gameObject);foreach(var stray in part.GetComponents<GardenMirrorPuzzle>())UnityEngine.Object.DestroyImmediate(stray);}
            var root=new GameObject("Three moonlight mirrors");root.transform.SetParent(g.transform);
            var puzzle=root.AddComponent<GardenMirrorPuzzle>();puzzle.Mirrors=g.Mirror.MovingParts;
            foreach(var collider in g.Mirror.GetComponents<Collider>())collider.enabled=false;
            var glow=AssetDatabase.LoadAssetAtPath<Material>("Assets/WitchGardenV2/Materials/Converging moonlight.mat");if(!glow){glow=new Material(Shader.Find("Sprites/Default"));AssetDatabase.CreateAsset(glow,"Assets/WitchGardenV2/Materials/Converging moonlight.mat");}glow.color=new Color(1.4f,1.4f,1.4f,1);EditorUtility.SetDirty(glow);
            var receiver=new GameObject("Converging moonlight flower");receiver.transform.SetParent(root.transform);receiver.transform.position=g.Mirror.transform.position+new Vector3(0,1.25f,1.45f);puzzle.Receiver=receiver.transform;
            puzzle.Rays=new LineRenderer[3];
            for(int i=0;i<3;i++)
            {
                puzzle.Rays[i]=Line("Moon ray "+i,root.transform,glow,.018f);
                var part=puzzle.Mirrors[i];var handle=part.gameObject.GetComponent<GardenMirrorHandle>()??part.gameObject.AddComponent<GardenMirrorHandle>();handle.Index=i;handle.Puzzle=puzzle;
                var interact=part.gameObject.GetComponent<GardenInteractable>()??part.gameObject.AddComponent<GardenInteractable>();interact.Action=GardenAction.SunMirror;interact.Title="月光镜 "+(i+1);interact.Focus=part;
                if(!part.GetComponent<Collider>()){var c=part.gameObject.AddComponent<SphereCollider>();c.radius=.3f/part.lossyScale.x;c.isTrigger=true;}
            }
            puzzle.Pattern=Line("Bloom of shared light",receiver.transform,glow,.016f);puzzle.Pattern.positionCount=121;
            for(int i=0;i<121;i++){float a=i*Mathf.PI*2/120;float radius=.24f+.095f*Mathf.Cos(a*5);puzzle.Pattern.SetPosition(i,receiver.transform.position+new Vector3(Mathf.Cos(a)*radius,Mathf.Sin(a)*radius,0));}
            puzzle.Pattern.gameObject.SetActive(false);
            if(g.MirrorBeams!=null)foreach(var beam in g.MirrorBeams)if(beam)beam.SetActive(false);
        }
        static LineRenderer Line(string name,Transform parent,Material material,float width)
        {
            var go=new GameObject(name);go.transform.SetParent(parent);var line=go.AddComponent<LineRenderer>();line.sharedMaterial=material;line.startWidth=line.endWidth=width;line.numCapVertices=3;line.generateLightingData=true;line.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;return line;
        }
        static void SetupWishes(GardenGame g)
        {
            var previous=g.transform.Find("Wishes in the spring wind");if(previous)UnityEngine.Object.DestroyImmediate(previous.gameObject);
            var root=new GameObject("Wishes in the spring wind");root.transform.SetParent(g.transform);
            var wishes=root.AddComponent<GardenWishTree>();
            var wood=AssetDatabase.LoadAssetAtPath<Material>("Assets/WitchGardenV2/Materials/Game Wood.mat")??g.BeamMaterial;
            var paper=AssetDatabase.LoadAssetAtPath<Material>("Assets/WitchGardenV2/Materials/Wish Paper.mat");if(!paper){paper=new Material(Shader.Find("WitchGarden/V2/Toon"));AssetDatabase.CreateAsset(paper,"Assets/WitchGardenV2/Materials/Wish Paper.mat");}paper.color=new Color(.94f,.77f,.8f);paper.SetColor("_EmissionColor",new Color(.22f,.13f,.15f));EditorUtility.SetDirty(paper);
            var table=Primitive("Wish writing desk",root.transform,new Vector3(10.6f,.85f,2.45f),new Vector3(1.2f,.13f,.7f),wood);
            Primitive("Desk leg",root.transform,new Vector3(10.6f,.46f,2.45f),new Vector3(.16f,.8f,.35f),wood);wishes.Table=table.transform;
            var interact=table.AddComponent<GardenInteractable>();interact.Action=GardenAction.WishTable;interact.Title="许愿台";interact.Focus=table.transform;
            Vector3 branchStart=new Vector3(9,1.4f,0),branchEnd=new Vector3(10.15f,1.9f,1.25f);
            var branch=GameObject.CreatePrimitive(PrimitiveType.Cylinder);branch.name="Wishing branch attached to the tree";branch.transform.SetParent(root.transform);branch.transform.position=(branchStart+branchEnd)/2;branch.transform.up=(branchEnd-branchStart).normalized;branch.transform.localScale=new Vector3(.085f,Vector3.Distance(branchStart,branchEnd)/2,.085f);branch.GetComponent<Renderer>().sharedMaterial=wood;UnityEngine.Object.DestroyImmediate(branch.GetComponent<Collider>());
            var bough=GameObject.CreatePrimitive(PrimitiveType.Cylinder);bough.name="Low wishing bough";bough.transform.SetParent(root.transform);bough.transform.position=new Vector3(10.15f,1.9f,1.25f);bough.transform.rotation=Quaternion.Euler(0,0,90);bough.transform.localScale=new Vector3(.055f,1.15f,.055f);bough.GetComponent<Renderer>().sharedMaterial=wood;UnityEngine.Object.DestroyImmediate(bough.GetComponent<Collider>());
            string[] messages={"愿父母康健，岁岁常安。","愿下次相见，我们都有好多好消息。","愿我也有从头再来的勇气。","今年，想少一点着急。","愿所念之人，平安喜乐。",""};
            for(int i=0;i<7;i++)
            {
                Vector3 pos=new Vector3(9.2f+i*.32f,1.63f+(i%2)*.08f,1.25f);
                var tag=Primitive(i==6?"Your wish":"Visitor wish "+i,root.transform,pos,new Vector3(.11f,.26f,.012f),paper);
                var t=tag.AddComponent<GardenWishTag>();t.Personal=i==6;t.Message=i<6?messages[i]:"";t.Tint=i%3==0?new Color(.96f,.78f,.81f):i%3==1?new Color(.95f,.86f,.62f):new Color(.7f,.84f,.86f);WishGlyph(tag.transform,pos,i==6?"我\n愿":new[]{"平\n安","如\n愿","勇\n气","从\n容","喜\n乐",""}[i]);
                var use=tag.AddComponent<GardenInteractable>();use.Action=GardenAction.WishTag;use.Title=t.Personal?"我的心愿":"风中的心愿";use.Focus=tag.transform;
                var thread=Line("Wish ribbon "+i,root.transform,g.BeamMaterial,.007f);thread.positionCount=2;thread.SetPosition(0,pos+Vector3.up*.13f);thread.SetPosition(1,new Vector3(pos.x,1.9f,pos.z));
                if(t.Personal)wishes.PersonalTag=t;
            }
        }
        static GameObject Primitive(string name,Transform parent,Vector3 pos,Vector3 scale,Material material)
        {
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(parent);go.transform.position=pos;go.transform.localScale=scale;go.GetComponent<Renderer>().sharedMaterial=material;return go;
        }
        static void WishGlyph(Transform tag,Vector3 position,string words)
        {
            if(string.IsNullOrEmpty(words))return;
            var go=new GameObject("Wish ink");go.transform.position=position+new Vector3(0,0,.009f);go.transform.rotation=Quaternion.Euler(0,180,0);go.transform.SetParent(tag,true);
            var text=go.AddComponent<TextMesh>();text.font=AssetDatabase.LoadAssetAtPath<Font>("Assets/WitchGarden/Fonts/simhei.ttf");text.fontSize=48;text.characterSize=.012f;text.anchor=TextAnchor.MiddleCenter;text.alignment=TextAlignment.Center;text.color=new Color(.32f,.12f,.18f);text.text=words;
            var mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/WitchGardenV2/Materials/Wish ink.mat");if(!mat){mat=new Material(Shader.Find("WitchGarden/V2/WorldText"));AssetDatabase.CreateAsset(mat,"Assets/WitchGardenV2/Materials/Wish ink.mat");}mat.mainTexture=text.font.material.mainTexture;go.GetComponent<Renderer>().sharedMaterial=mat;go.AddComponent<GardenWishGlyph>();
        }
        static void SetupSequence(GardenGame g)
        {
            var previous=g.transform.Find("A tree of moonlight - cinematic views");if(previous)UnityEngine.Object.DestroyImmediate(previous.gameObject);
            var root=new GameObject("A tree of moonlight - cinematic views");root.transform.SetParent(g.transform);var sequence=root.AddComponent<GardenSakuraSequence>();
            Vector3[] from={new Vector3(-2,2.5f,7),new Vector3(5.8f,1.8f,5.6f),new Vector3(11.6f,1.75f,3.3f),new Vector3(17,4.3f,4.5f),new Vector3(19,4.2f,12)};
            Vector3[] to={new Vector3(-1,3,6.8f),new Vector3(6.1f,2.05f,5.3f),new Vector3(10.9f,1.75f,3.2f),new Vector3(17.1f,4.45f,4.2f),new Vector3(18.5f,4.5f,11.7f)};
            Vector3[] look={new Vector3(9.5f,3.7f,0),new Vector3(9,3.8f,0),new Vector3(10.2f,1.65f,1.25f),new Vector3(19,7,-4),new Vector3(9.5f,3.6f,0)};
            float[] fov={62,60,45,64,58};sequence.Shots=new GardenSakuraSequence.Shot[5];
            for(int i=0;i<5;i++)sequence.Shots[i]=new GardenSakuraSequence.Shot{From=Anchor(root.transform,"View "+i+" start",from[i]),To=Anchor(root.transform,"View "+i+" end",to[i]),Look=Anchor(root.transform,"View "+i+" focus",look[i]),Fov=fov[i],Voice="sakura_0"+(i+1)};
            var point=new GameObject("Bridge scenic viewpoint");point.transform.SetParent(root.transform);point.transform.position=new Vector3(3.8f,.16f,0);var sphere=point.AddComponent<SphereCollider>();sphere.radius=.3f;sphere.isTrigger=true;var use=point.AddComponent<GardenInteractable>();use.Action=GardenAction.SakuraView;use.Title="一树月色";use.Focus=point.transform;
            var ring=Line("Scenic viewpoint ring",root.transform,g.BeamMaterial,.012f);ring.positionCount=49;for(int i=0;i<49;i++){float a=i*Mathf.PI*2/48;ring.SetPosition(i,point.transform.position+new Vector3(Mathf.Cos(a)*.3f,0,Mathf.Sin(a)*.3f));}
        }
        static Transform Anchor(Transform parent,string name,Vector3 position){var go=new GameObject(name);go.transform.SetParent(parent);go.transform.position=position;return go.transform;}
    }
}
