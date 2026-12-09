using UnityEngine;
using UnityEditor;

namespace WitchGarden.V2.Editor
{
    public static class GardenSkyBuilder
    {
        public static void Apply(GardenGame g)
        {
            if(g.GetComponentInChildren<GardenSkyObservation>())return;
            var root=new GameObject("Beyond the garden - four celestial sights");root.transform.SetParent(g.transform);
            var sky=root.AddComponent<GardenSkyObservation>();sky.Targets=new GardenSkyObservation.Target[4];
            var light=AssetDatabase.LoadAssetAtPath<Material>("Assets/WitchGardenV2/Materials/Celestial light.mat");
            if(!light){light=new Material(Shader.Find("Sprites/Default"));light.color=new Color(1.5f,1.7f,2,1);AssetDatabase.CreateAsset(light,"Assets/WitchGardenV2/Materials/Celestial light.mat");}
            string[] names={"月环星","星鲸","花冠星座","流星带"},keys={"sky_moon","sky_whale","sky_crown","sky_meteor"};
            Vector3[] points={new Vector3(-10,22,-64),new Vector3(22,17,-63),new Vector3(7,30,-74),new Vector3(39,29,-69)};
            for(int i=0;i<4;i++){var go=new GameObject(names[i]);go.transform.SetParent(root.transform);go.transform.position=points[i];sky.Targets[i]=new GardenSkyObservation.Target{Name=names[i],Key=keys[i],Point=go.transform};}
            var moon=GameObject.CreatePrimitive(PrimitiveType.Sphere);moon.name="Pearl of moonlight";moon.transform.SetParent(sky.Targets[0].Point,false);moon.transform.localScale=Vector3.one*2.1f;Object.DestroyImmediate(moon.GetComponent<Collider>());moon.GetComponent<Renderer>().sharedMaterial=light;
            var ring=Line("Thin lunar ring",sky.Targets[0].Point,light,.045f);ring.positionCount=97;
            for(int i=0;i<97;i++){float a=i*Mathf.PI*2/96;ring.SetPosition(i,new Vector3(Mathf.Cos(a)*2.1f,Mathf.Sin(a)*.65f,Mathf.Sin(a)*1.2f));}
            var whale=sky.Targets[1].Point;whale.gameObject.AddComponent<GardenSkyDrift>().Whale=true;
            Vector2[] silhouette={new Vector2(-4.1f,.5f),new Vector2(-3.4f,1.3f),new Vector2(-1.5f,1.5f),new Vector2(.5f,1.1f),new Vector2(2.3f,.25f),new Vector2(3.6f,.4f),new Vector2(4.3f,1.5f),new Vector2(4.1f,-.25f),new Vector2(4.8f,-1.1f),new Vector2(3.2f,-.6f),new Vector2(2.3f,-.2f),new Vector2(.1f,-.65f),new Vector2(-.7f,-1.6f),new Vector2(-1.3f,-.75f),new Vector2(-3.2f,-.6f),new Vector2(-4.1f,-.1f)};
            var outline=Line("Star whale outline",whale,light,.055f);outline.positionCount=silhouette.Length+1;for(int i=0;i<=silhouette.Length;i++)outline.SetPosition(i,silhouette[i%silhouette.Length]);
            var spine=Line("Whale inner current",whale,light,.024f);spine.positionCount=4;spine.SetPositions(new[]{new Vector3(-3,-.3f,0),new Vector3(-1,0,0),new Vector3(1,.15f,0),new Vector3(3.5f,.1f,0)});
            var starParent=sky.Targets[2].Point;
            var crown=Line("Flowers between the stars",starParent,light,.035f);crown.positionCount=11;
            for(int i=0;i<10;i++)
            {
                float a=i*Mathf.PI/5;float radius=i%2==0?2.7f:1.25f;Vector3 point=new Vector3(Mathf.Cos(a)*radius,Mathf.Sin(a)*radius,0);crown.SetPosition(i,point);
                var star=GameObject.CreatePrimitive(PrimitiveType.Sphere);star.name="Flower star "+i;star.transform.SetParent(starParent,false);star.transform.localPosition=point;star.transform.localScale=Vector3.one*(i%2==0?.17f:.11f);Object.DestroyImmediate(star.GetComponent<Collider>());star.GetComponent<Renderer>().sharedMaterial=light;
            }
            crown.SetPosition(10,crown.GetPosition(0));sky.Targets[2].Detail=crown.gameObject;crown.gameObject.SetActive(false);
            var meteor=sky.Targets[3].Point.gameObject.AddComponent<ParticleSystem>();meteor.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            meteor.transform.rotation=Quaternion.LookRotation(new Vector3(-1,-.45f,.05f));var main=meteor.main;main.loop=true;main.duration=8;main.startLifetime=1.4f;main.startSpeed=new ParticleSystem.MinMaxCurve(7,13);main.startSize=.09f;main.startColor=new Color(.7f,.85f,1);main.maxParticles=12;
            var shape=meteor.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=new Vector3(5,2,1);var emission=meteor.emission;emission.rateOverTime=0;emission.SetBursts(new[]{new ParticleSystem.Burst(.5f,3)});
            var trails=meteor.trails;trails.enabled=true;trails.ratio=1;trails.lifetime=.35f;trails.widthOverTrail=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,1,1,0));var renderer=meteor.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=light;renderer.trailMaterial=light;
        }
        static LineRenderer Line(string name,Transform parent,Material material,float width)
        {
            var go=new GameObject(name);go.transform.SetParent(parent,false);var line=go.AddComponent<LineRenderer>();line.useWorldSpace=false;line.sharedMaterial=material;line.startWidth=line.endWidth=width;line.numCapVertices=4;return line;
        }
    }
}
