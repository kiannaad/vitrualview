using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace WitchGarden.V2.Editor
{
    public static class GardenVegetationFactory
    {
        const string Root="Assets/WitchGardenV2";
        static readonly List<Vector3> vertices=new List<Vector3>();
        static readonly List<int> triangles=new List<int>();
        static readonly List<Color> colors=new List<Color>();
        public static void Decorate(Transform parent,Transform room,Material particles)
        {
            Random.InitState(202);
            var fern=FernMesh();var grass=GrassMesh();
            var fernMat=Paint("Fern jade",new Color(.2f,.44f,.32f),.023f,.7f);
            var grassMat=Paint("Meadow mint",new Color(.32f,.58f,.38f),.095f,.55f);
            var stem=Paint("Mushroom ivory",new Color(.67f,.66f,.78f),0,.3f);
            var cap=Paint("Mushroom blue glow",new Color(.24f,.35f,.8f),0,.3f);cap.SetColor("_EmissionColor",new Color(.08f,.12f,.27f));
            var mushroom=MushroomMesh();
            foreach(var center in new[]{new Vector3(-9,0,0),new Vector3(9,0,0),new Vector3(9,0,-18)})
            {
                for(int i=0;i<32;i++)
                {
                    float a=i*Mathf.PI*2/32;float x=Mathf.Cos(a),z=Mathf.Sin(a);
                    if(Mathf.Abs(z)<.24f||Mathf.Abs(x)<.28f)continue;
                    if(center.x<0&&z>.62f)continue;
                    for(int k=0;k<3;k++)
                    {
                        float r=3.35f+k*.53f;Vector3 p=center+new Vector3(x*r,.12f,z*r);
                        Instance(k==1?"Fern fronds":"Meadow grass",k==1?fern:grass,k==1?fernMat:grassMat,parent,p,Random.Range(.65f,1.15f),i*37+k*29);
                    }
                    if(i%5==0)for(int j=0;j<3;j++)Instance("Luminous woodland mushroom",mushroom,new[]{stem,cap},parent,center+new Vector3(x*3.4f+j*.13f,.12f,z*3.4f+j*.08f),Random.Range(.65f,1.25f),j*42);
                }
                // Dense patches with open cross paths and clear landing / greenhouse footprint.
                for(int i=0;i<310;i++)
                {
                    Vector2 q=Random.insideUnitCircle*4.55f;
                    if(Mathf.Abs(q.x)<.85f||Mathf.Abs(q.y)<.85f)continue;
                    if(center.x<0&&(Mathf.Abs(q.x)<2.7f&&Mathf.Abs(q.y)<2.5f||q.y>2.5f))continue;
                    if(center.z<-10&&q.magnitude<2.65f)continue;
                    if(center.x>0&&center.z==0&&q.magnitude<1.35f)continue;
                    Instance("Dense meadow patch",grass,grassMat,parent,center+new Vector3(q.x,.12f,q.y),Random.Range(.85f,1.5f),Random.Range(0,360));
                }
                CreateFireflies(parent,center,particles);
            }
            // Layered greenery inside the conservatory and near the room exhibits.
            foreach(float sign in new[]{-1f,1f})
            {
                for(int k=0;k<4;k++)Instance("Conservatory fern bed",fern,fernMat,parent,new Vector3(-9+sign*2.2f,.37f,-1.7f+k*.65f),1.1f,k*80);
                var pot=GameObject.CreatePrimitive(PrimitiveType.Cylinder);pot.name="Reception potted fern";pot.transform.SetParent(room,false);pot.transform.localPosition=new Vector3(sign*4.1f,.23f,4.5f);pot.transform.localScale=new Vector3(.55f,.23f,.55f);pot.GetComponent<Renderer>().sharedMaterial=stem;
                Object.DestroyImmediate(pot.GetComponent<Collider>());
                Instance("Reception fern",fern,fernMat,room,new Vector3(sign*4.1f,.47f,4.5f),1.25f,0);
            }
        }
        static Material Paint(string name,Color color,float wind,float height)
        {
            string path=Root+"/Materials/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m){m=new Material(Shader.Find("WitchGarden/V2/ToonFoliage"));AssetDatabase.CreateAsset(m,path);}m.shader=Shader.Find("WitchGarden/V2/ToonFoliage");m.color=color;m.SetFloat("_OutlineWidth",0);m.SetFloat("_WindStrength",wind);m.SetFloat("_PlantHeight",height);m.SetFloat("_VertexColorStrength",.4f);m.enableInstancing=true;EditorUtility.SetDirty(m);return m;
        }
        static GameObject Instance(string name,Mesh mesh,Material mat,Transform parent,Vector3 position,float scale,float yaw)=>Instance(name,mesh,new[]{mat},parent,position,scale,yaw);
        static GameObject Instance(string name,Mesh mesh,Material[] materials,Transform parent,Vector3 position,float scale,float yaw)
        {
            var o=new GameObject(name);o.transform.SetParent(parent,false);o.transform.localPosition=position;o.transform.localScale=Vector3.one*scale;o.transform.localRotation=Quaternion.Euler(0,yaw,0);o.AddComponent<MeshFilter>().sharedMesh=mesh;var r=o.AddComponent<MeshRenderer>();r.sharedMaterials=materials;r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=true;return o;
        }
        static void Reset(){vertices.Clear();triangles.Clear();colors.Clear();}
        static void Blade(Vector3 a,Vector3 b,float width,float curl)
        {
            Vector3 direction=b-a;Vector3 side=Vector3.Cross(direction,Vector3.up).normalized;if(side.sqrMagnitude<.01f)side=Vector3.right;
            int start=vertices.Count;
            for(int i=0;i<=6;i++)
            {
                float t=i/6f;Vector3 p=Vector3.Lerp(a,b,t)+Vector3.up*(Mathf.Sin(t*Mathf.PI)*curl);
                for(int j=-1;j<=1;j++)
                {
                    vertices.Add(p+side*(j*width*Mathf.Sin(t*Mathf.PI)) +Vector3.up*(j==0?.012f*Mathf.Sin(t*Mathf.PI):0));
                    colors.Add(Color.Lerp(new Color(.43f,.6f,.4f),new Color(.8f,1,.64f),t));
                }
            }
            for(int i=0;i<6;i++)for(int j=0;j<2;j++){int p=start+i*3+j;triangles.AddRange(new[]{p,p+1,p+3,p+1,p+4,p+3});}
        }
        static Mesh Save(string name)
        {
            var m=new Mesh{name=name};m.SetVertices(vertices);m.SetTriangles(triangles,0);m.SetColors(colors);m.RecalculateNormals();m.RecalculateBounds();
            string path=Root+"/Generated/"+name+".asset";var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(old){EditorUtility.CopySerialized(m,old);Object.DestroyImmediate(m);return old;}AssetDatabase.CreateAsset(m,path);return m;
        }
        static Mesh GrassMesh()
        {
            Reset();
            for(int i=0;i<32;i++){float a=i*2.4f,r=Random.Range(.02f,.18f);Vector3 origin=new Vector3(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r);Blade(origin,origin+new Vector3(Mathf.Cos(a)*.22f,Random.Range(.28f,.54f),Mathf.Sin(a)*.22f),Random.Range(.012f,.027f),.06f);}
            return Save("Painted meadow clump");
        }
        static Mesh FernMesh()
        {
            Reset();
            for(int frond=0;frond<7;frond++)
            {
                float a=frond*2.4f;Vector3 forward=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));Vector3 side=new Vector3(-forward.z,0,forward.x);
                for(int k=1;k<10;k++)
                {
                    float t=k/10f;Vector3 center=forward*(t*.57f)+Vector3.up*(Mathf.Sin(t*Mathf.PI*.8f)*.48f);
                    for(int sign=-1;sign<=1;sign+=2)
                    {
                        float size=.18f*(1-t*.75f);Blade(center,center+side*(sign*size)+forward*.07f+Vector3.up*.025f,.025f*(1-t*.65f),.02f);
                    }
                }
                Blade(Vector3.zero,forward*.6f+Vector3.up*.28f,.008f,.26f);
            }
            return Save("Painted fern fronds");
        }
        static Mesh MushroomMesh()
        {
            Reset();var stemTris=new List<int>();var capTris=new List<int>();
            AddLathe(new[]{new Vector2(.018f,0),new Vector2(.024f,.04f),new Vector2(.018f,.2f),new Vector2(.024f,.22f)},stemTris);
            AddLathe(new[]{new Vector2(0,.295f),new Vector2(.055f,.28f),new Vector2(.11f,.24f),new Vector2(.135f,.185f),new Vector2(.1f,.173f),new Vector2(0,.173f)},capTris);
            var m=new Mesh{name="Woodland mushroom"};m.SetVertices(vertices);m.subMeshCount=2;m.SetTriangles(stemTris,0);m.SetTriangles(capTris,1);m.RecalculateNormals();m.RecalculateBounds();
            string path=Root+"/Generated/Woodland mushroom.asset";var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(old){EditorUtility.CopySerialized(m,old);Object.DestroyImmediate(m);return old;}AssetDatabase.CreateAsset(m,path);return m;
        }
        static void AddLathe(Vector2[] profile,List<int> indices)
        {
            int start=vertices.Count;const int n=20;
            foreach(var p in profile)for(int j=0;j<n;j++){float a=j*Mathf.PI*2/n;vertices.Add(new Vector3(p.x*Mathf.Cos(a),p.y,p.x*Mathf.Sin(a)));}
            for(int i=0;i<profile.Length-1;i++)for(int j=0;j<n;j++){int a=start+i*n+j,b=start+i*n+(j+1)%n;indices.AddRange(new[]{a,a+n,b,b,a+n,b+n});}
        }
        static void CreateFireflies(Transform parent,Vector3 center,Material source)
        {
            string path=Root+"/Materials/Golden fireflies.mat";var material=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!material){material=new Material(source);AssetDatabase.CreateAsset(material,path);}material.SetColor("_Color",new Color(2.2f,2,.7f,1));EditorUtility.SetDirty(material);
            var o=new GameObject("Firefly Field · "+center);o.transform.SetParent(parent);o.transform.position=center+Vector3.up*1.35f;
            var ps=o.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=ps.main;main.loop=true;main.duration=12;main.startLifetime=new ParticleSystem.MinMaxCurve(7,12);main.startSpeed=new ParticleSystem.MinMaxCurve(.02f,.12f);main.startSize=new ParticleSystem.MinMaxCurve(.035f,.065f);main.startColor=new Color(1,.96f,.46f);main.maxParticles=95;main.simulationSpace=ParticleSystemSimulationSpace.World;
            var emission=ps.emission;emission.rateOverTime=7;
            var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=new Vector3(8.4f,1.9f,8.4f);
            var noise=ps.noise;noise.enabled=true;noise.strength=.18f;noise.frequency=.35f;noise.scrollSpeed=.15f;
            var fade=ps.colorOverLifetime;fade.enabled=true;var g=new Gradient();g.SetKeys(new[]{new GradientColorKey(new Color(1,.95f,.5f),0),new GradientColorKey(new Color(.7f,1,.6f),1)},new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(.95f,.18f),new GradientAlphaKey(.12f,.45f),new GradientAlphaKey(.85f,.72f),new GradientAlphaKey(0,1)});fade.color=g;
            ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=material;ps.randomSeed=93;ps.Simulate(8,true,true,true);ps.Play();
        }
    }
}
