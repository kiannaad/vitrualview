using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WitchGarden.V1
{
    public class GardenGame : MonoBehaviour
    {
        public static GardenGame Instance {get;private set;}
        public GardenMotor Player;
        public GardenSound Sounds;
        public GardenHud Hud;
        public GardenInteractable Can,Flowers,Mirror,Crystal,Telescope;
        public GardenVisual[] FlowerVisuals;
        public GardenVisual TreeVisual;
        public GameObject FirstGate,SecondGate,TreeEffects;
        public GameObject[] MirrorBeams;
        public Material ParticleMaterial,BeamMaterial;
        public bool HasCan {get;private set;}
        public bool Watered {get;private set;}
        public int MirrorTurns {get;private set;}
        public bool MirrorsAligned=>MirrorTurns>=3;
        public bool TreeAwake {get;private set;}
        public bool Completed {get;private set;}
        public int Progress=>(Watered?1:0)+(MirrorsAligned?1:0)+(TreeAwake?1:0);
        public string Toast {get;private set;}
        float toastUntil;
        bool watering;
        public string Objective=>!HasCan?"拿起门前的月光浇水壶":!Watered?"用月光水唤醒花圃":!MirrorsAligned?"进入温室 · 调整三面光镜":!TreeAwake?"沿藤蔓桥前往星辉树 · 注入星露":!Completed?"前往观景亭 · 通过望远镜观星":"星露庭院已苏醒 · 自由漫游";
        public GardenInteractable ObjectiveTarget=>!HasCan?Can:!Watered?Flowers:!MirrorsAligned?Mirror:!TreeAwake?Crystal:!Completed?Telescope:null;
        void Awake(){Instance=this;Application.targetFrameRate=90;QualitySettings.vSyncCount=1;}
        void Start(){Notify("欢迎来到星露庭院。先找到门前的浇水壶吧。",7);}
        void Update(){if(Time.unscaledTime>toastUntil)Toast="";}
        public void Notify(string text,float seconds=4){Toast=text;toastUntil=Time.unscaledTime+seconds;}
        public bool Interact(GardenInteractable target,GardenMotor visitor)
        {
            switch(target.Action)
            {
                case GardenAction.WateringCan:
                    if(HasCan){Notify("浇水壶已经在你手中了");return false;}
                    HasCan=true;target.Used=true;
                    foreach(var r in target.GetComponentsInChildren<Renderer>())r.enabled=false;
                    Sounds.Cue(0);Burst(target.AimPoint,new Color(.4f,1,.9f),32);Notify("获得月光浇水壶 · 对准旁边的月光花按 E");return true;
                case GardenAction.FlowerBed:
                    if(!HasCan){Notify("需要月光浇水壶 · 顺着金色标记寻找");return false;}
                    if(watering)return false;
                    if(Watered){foreach(var f in FlowerVisuals)f.Poke();Burst(target.AimPoint,new Color(.48f,.65f,1),30);Sounds.Cue(2);return true;}
                    StartCoroutine(Water(visitor));return true;
                case GardenAction.SunMirror:
                    if(!Watered){Notify("月光花还在沉睡。先去浇灌花圃吧。");return false;}
                    if(MirrorsAligned){Notify("三面光镜已经对齐 · 藤蔓桥可以通行了");return false;}
                    int index=MirrorTurns++;Sounds.Cue(2);
                    if(target.MovingParts!=null && target.MovingParts.Length>index)StartCoroutine(Turn(target.MovingParts[index]));
                    if(MirrorBeams!=null && MirrorBeams.Length>index)MirrorBeams[index].SetActive(true);
                    Burst(target.AimPoint,new Color(1,.73f,.25f),30);
                    if(MirrorsAligned){FirstGate.SetActive(false);Sounds.Cue(3);Notify("光路已接通！藤蔓桥上的结界已解除。",6);}
                    else Notify("光镜 "+MirrorTurns+" / 3 已对齐 · 再按 E 调整下一面");
                    return true;
                case GardenAction.StarCrystal:
                    if(!MirrorsAligned){Notify("星露还未汇聚 · 请先调整温室中的光镜");return false;}
                    if(TreeAwake){Burst(target.AimPoint,new Color(1,.63f,.86f),64);Sounds.Cue(2);return true;}
                    TreeAwake=true;TreeEffects.SetActive(true);SecondGate.SetActive(false);
                    if(TreeVisual)TreeVisual.DesiredGlow=.08f;
                    Burst(target.AimPoint,new Color(1,.63f,.86f),130);Sounds.Cue(4);Notify("星辉树苏醒了。最后去观景亭看看这片星海吧。",7);return true;
                case GardenAction.Telescope:
                    if(!TreeAwake){Notify("先让星辉树苏醒，星海才会显现");return false;}
                    visitor.SetInspect(!visitor.Inspecting);
                    if(visitor.Inspecting)visitor.AimAt(target.AimPoint+new Vector3(0,7,-26));
                    if(!Completed){Completed=true;Sounds.Cue(4);StartCoroutine(FinishVisit());}
                    return true;
                case GardenAction.Lantern:
                    target.Used=!target.Used;
                    foreach(var light in target.GetComponentsInChildren<Light>())light.enabled=!target.Used;
                    var visual=target.GetComponent<GardenVisual>();if(visual)visual.DesiredGlow=target.Used?0:.6f;
                    Sounds.Cue(2);return true;
                case GardenAction.Guide:Notify(Objective,7);Sounds.Cue(0);return true;
            }
            return false;
        }
        IEnumerator Water(GardenMotor visitor)
        {
            watering=true;visitor.Busy=true;Sounds.Cue(1);Notify("月光水正在滋润花根……",2);
            Burst(Flowers.AimPoint+Vector3.up*.1f,new Color(.4f,.9f,1),60,1.8f);
            var streamObject=new GameObject("Moonwater pouring stream");var stream=streamObject.AddComponent<LineRenderer>();
            var streamMaterial=new Material(ParticleMaterial);streamMaterial.SetColor("_Color",new Color(.35f,.82f,1,.8f));stream.sharedMaterial=streamMaterial;
            stream.positionCount=8;stream.startWidth=.018f;stream.endWidth=.028f;stream.numCapVertices=3;stream.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            Quaternion canRotation=visitor.HeldCan?visitor.HeldCan.localRotation:Quaternion.identity;bool bloomed=false;
            for(float t=0;t<1.55f;t+=Time.deltaTime)
            {
                if(visitor.HeldCan)visitor.HeldCan.localRotation=Quaternion.Slerp(canRotation,Quaternion.Euler(0,180,-32),Mathf.Clamp01(t*4));
                Vector3 nozzle=visitor.HeldCan?visitor.HeldCan.TransformPoint(new Vector3(.4f,.4f,0)):visitor.View.transform.position+visitor.View.transform.forward*.4f;
                for(int i=0;i<8;i++){float u=i/7f;stream.SetPosition(i,Vector3.Lerp(nozzle,Flowers.AimPoint,u)+Vector3.up*(Mathf.Sin(u*Mathf.PI)*.12f));}
                if(!bloomed&&t>.65f){bloomed=true;foreach(var flower in FlowerVisuals){flower.Awaken();Burst(flower.transform.position+Vector3.up*.6f,new Color(.5f,.6f,1),12);}}
                yield return null;
            }
            if(visitor.HeldCan)visitor.HeldCan.localRotation=canRotation;Destroy(streamObject);Destroy(streamMaterial);
            Watered=true;watering=false;visitor.Busy=false;Sounds.Cue(3);Notify("月光花已苏醒！进入温室，让三面光镜接住星露。",6);
        }
        IEnumerator Turn(Transform part)
        {
            if(!part)yield break;Quaternion a=part.localRotation,b=a*Quaternion.Euler(0,30,0);
            for(float t=0;t<1;t+=Time.deltaTime*1.7f){part.localRotation=Quaternion.Slerp(a,b,Mathf.SmoothStep(0,1,t));yield return null;}part.localRotation=b;
        }
        IEnumerator FinishVisit(){yield return new WaitForSeconds(3);if(Hud)Hud.ShowCompletion();}
        public ParticleSystem Burst(Vector3 position,Color color,int count,float lifetime=2)
        {
            var go=new GameObject("Star dew feedback");go.transform.position=position;
            var p=go.AddComponent<ParticleSystem>();p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=p.main;main.loop=false;main.duration=.3f;main.startLifetime=lifetime;main.startSpeed=new ParticleSystem.MinMaxCurve(.15f,.65f);main.startSize=new ParticleSystem.MinMaxCurve(.025f,.065f);main.startColor=color;main.simulationSpace=ParticleSystemSimulationSpace.World;main.gravityModifier=-.06f;main.maxParticles=200;
            var emission=p.emission;emission.rateOverTime=0;emission.SetBursts(new[]{new ParticleSystem.Burst(0,(short)count)});
            var shape=p.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=.25f;
            var renderer=p.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=ParticleMaterial;
            var fade=p.colorOverLifetime;fade.enabled=true;Gradient gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(color,0),new GradientColorKey(color,1)},new[]{new GradientAlphaKey(.85f,0),new GradientAlphaKey(0,1)});fade.color=gradient;
            p.Play();Destroy(go,lifetime+1);return p;
        }
        public void Restart(){Player.SetPaused(false);SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);}
        public void Quit(){Application.Quit();}
        void OnDestroy(){if(Instance==this)Instance=null;Time.timeScale=1;}
    }
}
