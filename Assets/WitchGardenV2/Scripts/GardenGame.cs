using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WitchGarden.V2
{
    public class GardenGame : MonoBehaviour
    {
        public static GardenGame Instance {get;private set;}
        public GardenMotor Player;
        public GardenSound Sounds;
        public GardenHud Hud;
        public GardenGuide Companion;
        public GardenPortal EntrancePortal,ReturnPortal;
        public bool InGarden {get;private set;}
        public bool Transitioning {get;set;}
        public void SetLocation(bool garden){InGarden=garden;}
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
        public bool SkyObserved {get;private set;}
        public GardenVisitFlow Visit {get;private set;}
        public bool Completed=>Visit&&Visit.Ready;
        public int Progress=>Visit?Visit.Count:0;
        public string Toast {get;private set;}
        float toastUntil;
        float nextTreePulse;
        public string Objective=>!InGarden?"异境参观室 · 走进前方的奇幻之门":Completed?"花有所期，愿有所寄 · 继续漫游或结束参观":"自由参观 · 浇花 / 光镜 / 许愿 / 观星 · 顺序不限";
        public GardenInteractable ObjectiveTarget=>!InGarden&&EntrancePortal?EntrancePortal.GetComponent<GardenInteractable>():null;
        void Awake(){Instance=this;Application.targetFrameRate=90;QualitySettings.vSyncCount=1;}
        void Start(){if(!Player.GetComponent<GardenInteractionMode>())Player.gameObject.AddComponent<GardenInteractionMode>();if(!Player.GetComponent<GardenWatering>())Player.gameObject.AddComponent<GardenWatering>();GardenWatering.BindFlowers();if(!Player.GetComponent<GardenPlantContact>())Player.gameObject.AddComponent<GardenPlantContact>();Visit=GetComponent<GardenVisitFlow>()??gameObject.AddComponent<GardenVisitFlow>();Notify("欢迎来到异境参观室 · 露米会陪你一起参观",7);}
        void Update(){if(Time.unscaledTime>toastUntil)Toast="";}
        public void Notify(string text,float seconds=4){Toast=text;toastUntil=Time.unscaledTime+seconds;}
        public bool Interact(GardenInteractable target,GardenMotor visitor)
        {
            switch(target.Action)
            {
                case GardenAction.SakuraView:return FindObjectOfType<GardenSakuraSequence>().Play();
                case GardenAction.WishTable:return FindObjectOfType<GardenWishTree>().Open();
                case GardenAction.WishTag:return FindObjectOfType<GardenWishTree>().Open(target.GetComponent<GardenWishTag>());
                case GardenAction.WateringCan:
                    if(HasCan){Player.GetComponent<GardenWatering>().StopPour();HasCan=false;target.Used=false;Sounds.Cue(0);Notify("已放回月光水壶");if(Companion)Companion.Interrupt();}
                    else{HasCan=true;target.Used=true;Sounds.Cue(0);Notify("按住左键浇水 · 对准底座按 E 归还");if(Companion)Companion.Say("can_pickup",true);}
                    foreach(var r in target.GetComponentsInChildren<Renderer>())r.enabled=!HasCan;
                    return true;
                case GardenAction.FlowerBed:
                    if(!HasCan){Notify("先拿起月光水壶 · 空手也可以轻触花朵");return false;}
                    Notify("对准一朵花，按住左键浇水");return true;
                case GardenAction.SunMirror:
                    var handle=target.GetComponent<GardenMirrorHandle>();
                    var puzzle=FindObjectOfType<GardenMirrorPuzzle>();
                    return puzzle&&puzzle.Enter(handle?handle.Index:0);
                case GardenAction.StarCrystal:
                    if(Time.time<nextTreePulse)return false;nextTreePulse=Time.time+1.2f;if(Companion)Companion.Interrupt();
                    if(TreeAwake){Burst(target.AimPoint,new Color(1,.63f,.86f),64);Sounds.Cue(7);return true;}
                    TreeAwake=true;TreeEffects.SetActive(true);SecondGate.SetActive(false);
                    if(TreeVisual)TreeVisual.DesiredGlow=.08f;
                    Burst(target.AimPoint,new Color(1,.63f,.86f),130);Sounds.Cue(8);Notify("星辉树苏醒了。也可以坐看落花，或去观景亭看看星海。",7);return true;
                case GardenAction.Telescope:
                    var sky=FindObjectOfType<GardenSkyObservation>();return sky&&sky.Enter();
                case GardenAction.Lantern:
                    target.Used=!target.Used;
                    foreach(var light in target.GetComponentsInChildren<Light>())light.enabled=!target.Used;
                    var visual=target.GetComponent<GardenVisual>();if(visual)visual.DesiredGlow=target.Used?0:.6f;
                    Sounds.Cue(6);return true;
                case GardenAction.Guide:if(Companion)Companion.SpeakCurrent(true);else Notify(Objective,7);return true;
                case GardenAction.Portal:var portal=target.GetComponent<GardenPortal>();return portal&&portal.Begin(visitor);
                case GardenAction.FlowerTouch:
                    if(HasCan){Notify("按住左键浇灌这朵花");return true;}
                    var flowerVisual=target.GetComponent<GardenVisual>();if(flowerVisual)flowerVisual.Poke();Burst(target.AimPoint,new Color(.5f,.8f,1),12);Sounds.Cue(5);return true;
                case GardenAction.VisitorInfo:if(Companion)Companion.Say("room_hint",true);Notify("自由参观 · 门会带你前往星露庭院。左键挥手，E 互动，G 呼叫露米。",7);return true;
            }
            return false;
        }
        public void ObservedSky(){if(Visit)Visit.Mark(GardenExperience.Stars);if(!SkyObserved){SkyObserved=true;Sounds.Cue(4);Notify("仰观星河，亦照此心。",5);}}
        public void MirrorSolved(){MirrorTurns=3;if(Visit)Visit.Mark(GardenExperience.Mirrors);Notify("各有微光，相映成花。",5);if(Companion)Companion.Say("mirror_success",true);}
        public void FlowerAwakened(MoonflowerInteraction flower)
        {
            Burst(flower.transform.position+Vector3.up*.55f,new Color(.5f,.7f,1),35);
            if(!Watered){Watered=true;if(Visit)Visit.Mark(GardenExperience.Flowers);Sounds.Cue(3);Notify("月光花已苏醒 · 其他花也在等你",5);var sequence=FindObjectOfType<GardenSakuraSequence>();if(sequence)sequence.FlowerMoment(flower);else if(Companion)Companion.Say("flower_first",true);}
        }
        IEnumerator Turn(Transform part)
        {
            if(!part)yield break;Quaternion a=part.localRotation,b=a*Quaternion.Euler(0,30,0);
            for(float t=0;t<1;t+=Time.deltaTime*1.7f){part.localRotation=Quaternion.Slerp(a,b,Mathf.SmoothStep(0,1,t));yield return null;}part.localRotation=b;
        }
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
