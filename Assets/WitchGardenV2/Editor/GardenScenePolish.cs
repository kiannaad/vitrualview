using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace WitchGarden.V2.Editor
{
    public static class GardenScenePolish
    {
        const string Root="Assets/WitchGardenV2";
        public static void Apply(GardenGame game)
        {
            GardenEntranceCanopy.ExpandLanding();GardenEntranceCanopy.EnrichCanopy(game);
            // Preserve the trunk base while bending the branches and fine blossom tips in world space.
            foreach(var renderer in game.TreeVisual.GetComponentsInChildren<Renderer>())
            foreach(var mat in renderer.sharedMaterials)
            {
                string n=mat.name.ToLowerInvariant();
                if(n.Contains("sakura"))
                {
                    mat.shader=Shader.Find("WitchGarden/V2/ToonFoliage");
                    mat.color=n.Contains("pearl")?new Color(1,.79f,.87f):new Color(.96f,.44f,.65f);
                    mat.SetFloat("_PlantHeight",6);mat.SetFloat("_WindStrength",.26f);
                    mat.SetColor("_EmissionColor",new Color(.10f,.025f,.05f));
                }
                else if(n.Contains("bark")){mat.SetFloat("_PlantHeight",7);mat.SetFloat("_WindStrength",.09f);mat.SetFloat("_OutlineWidth",0);}
                EditorUtility.SetDirty(mat);
            }
            // Grass extends between stone joints; the walking axes remain clear.
            foreach(var mat in AssetDatabase.FindAssets("t:Material",new[]{Root+"/Materials"}).Select(g=>AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(g))))
            {
                if(mat.name.Contains("island_moss")){mat.color=new Color(.24f,.42f,.31f);EditorUtility.SetDirty(mat);}
            }
            var petal=PetalMesh();var paint=AssetDatabase.LoadAssetAtPath<Material>(Root+"/Materials/Sakura falling petals.mat");
            if(!paint){paint=new Material(Shader.Find("WitchGarden/V2/ToonFoliage"));AssetDatabase.CreateAsset(paint,Root+"/Materials/Sakura falling petals.mat");}
            paint.color=new Color(1,.63f,.77f);paint.SetColor("_EmissionColor",new Color(.15f,.035f,.065f));paint.SetFloat("_WindStrength",0);EditorUtility.SetDirty(paint);
            var o=new GameObject("Sakura · falling petals");o.transform.position=new Vector3(9,5.6f,0);
            var ps=o.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=ps.main;main.loop=true;main.duration=18;main.startLifetime=new ParticleSystem.MinMaxCurve(8,13);main.startSpeed=0;main.startSize=new ParticleSystem.MinMaxCurve(.065f,.14f);main.maxParticles=260;main.simulationSpace=ParticleSystemSimulationSpace.World;
            main.startRotation3D=true;main.startRotationX=new ParticleSystem.MinMaxCurve(0,6.28f);main.startRotationY=new ParticleSystem.MinMaxCurve(0,6.28f);main.startRotationZ=new ParticleSystem.MinMaxCurve(0,6.28f);
            var emission=ps.emission;emission.rateOverTime=19;
            var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=new Vector3(6.6f,1.4f,5.8f);
            var v=ps.velocityOverLifetime;v.enabled=true;v.space=ParticleSystemSimulationSpace.World;v.x=new ParticleSystem.MinMaxCurve(.05f,.20f);v.y=new ParticleSystem.MinMaxCurve(-.58f,-.38f);v.z=new ParticleSystem.MinMaxCurve(-.12f,.12f);
            var noise=ps.noise;noise.enabled=true;noise.strength=.22f;noise.frequency=.4f;noise.scrollSpeed=.3f;noise.damping=true;
            var rotation=ps.rotationOverLifetime;rotation.enabled=true;rotation.separateAxes=true;rotation.x=.8f;rotation.y=.5f;rotation.z=1.1f;
            var size=ps.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.EaseInOut(0,1,1,0));
            var pr=ps.GetComponent<ParticleSystemRenderer>();pr.renderMode=ParticleSystemRenderMode.Mesh;pr.mesh=petal;pr.sharedMaterial=paint;pr.shadowCastingMode=ShadowCastingMode.Off;
            ps.randomSeed=208;ps.Simulate(9,true,true,true);ps.Play();
            // A light carpet gives the tree a settled presence, without blocking navigation.
            Random.InitState(1202);var combine=new CombineInstance[220];
            for(int i=0;i<combine.Length;i++)
            {
                Vector2 q=Random.insideUnitCircle*3.8f;float a=Random.Range(0,360);
                combine[i]=new CombineInstance{mesh=petal,transform=Matrix4x4.TRS(new Vector3(q.x,.14f,q.y),Quaternion.Euler(90,a,0),Vector3.one*Random.Range(.055f,.12f))};
            }
            var carpet=new Mesh{name="Sakura petal carpet"};carpet.CombineMeshes(combine);string path=Root+"/Generated/Sakura petal carpet.asset";
            var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(old){EditorUtility.CopySerialized(carpet,old);Object.DestroyImmediate(carpet);carpet=old;}else AssetDatabase.CreateAsset(carpet,path);
            var carpetObject=new GameObject("Sakura · scattered ground petals");carpetObject.transform.position=new Vector3(9,0,0);carpetObject.AddComponent<MeshFilter>().sharedMesh=carpet;carpetObject.AddComponent<MeshRenderer>().sharedMaterial=paint;
        }
        static Mesh PetalMesh()
        {
            string path=Root+"/Generated/Sakura petal.asset";var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(old)return old;
            var mesh=new Mesh{name="Notched curved sakura petal"};
            mesh.vertices=new[]{new Vector3(0,-.6f,0),new Vector3(-.4f,-.1f,.08f),new Vector3(-.36f,.35f,.04f),new Vector3(-.12f,.55f,0),new Vector3(0,.38f,.05f),new Vector3(.12f,.55f,0),new Vector3(.36f,.35f,.04f),new Vector3(.4f,-.1f,.08f),new Vector3(0,0,.16f)};
            mesh.triangles=new[]{8,0,1,8,1,2,8,2,3,8,3,4,8,4,5,8,5,6,8,6,7,8,7,0};mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,path);return mesh;
        }
    }
}
