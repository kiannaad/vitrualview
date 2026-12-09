using System;
using System.Collections;
using UnityEngine;

namespace WitchGarden.V2
{
    public class GardenSakuraSequence : MonoBehaviour
    {
        [Serializable] public class Shot {public Transform From,To,Look;public float Fov=52;public string Voice;}
        public Shot[] Shots;
        public Vector3 TriggerCenter=new Vector3(3.4f,1,0);
        public Vector3 GuidePosition=new Vector3(7.5f,1.2f,1.8f);
        public bool Seen {get;private set;}
        public bool Playing {get;private set;}
        public int CurrentShot {get;private set;}=-1;
        public bool Automatic=true;
        public event Action<string> ClipStarted;
        Coroutine routine;
        Renderer[] hands;
        bool[] visible;
        Vector3 guidePosition;Quaternion guideRotation;
        bool guideHold;
        GardenInteractionMode mode;
        int firstShot;
        bool lineDone;
        Action<string> lineHandler;
        void Update()
        {
            var g=GardenGame.Instance;if(!g||!g.InGarden||Seen||Playing||!Automatic)return;
            var p=g.Player;
            if(p.InputEnabled&&p.transform.position.x>=TriggerCenter.x&&p.transform.position.x<TriggerCenter.x+1.2f&&Mathf.Abs(p.transform.position.z)<1.1f&&Vector3.Dot(p.transform.forward,Vector3.right)>.2f)Play();
        }
        public bool Play(int startShot=0)
        {
            if(Playing||Shots==null||Shots.Length!=5||Array.Exists(Shots,s=>s==null||!s.From||!s.To||!s.Look)||!Begin())return false;
            firstShot=Mathf.Clamp(startShot,0,4);Seen=true;routine=StartCoroutine(Story());return true;
        }
        bool Begin()
        {
            var g=GardenGame.Instance;mode=g.Player.GetComponent<GardenInteractionMode>();if(!mode.TryEnter(GardenMode.Sequence))return false;
            Playing=true;mode.OnExit=Restore;
            hands=g.Player.View.GetComponentsInChildren<Renderer>(true);visible=new bool[hands.Length];for(int i=0;i<hands.Length;i++){visible[i]=hands[i].enabled;hands[i].enabled=false;}
            if(g.Companion)
            {
                guidePosition=g.Companion.transform.position;guideRotation=g.Companion.transform.rotation;guideHold=g.Companion.HoldPosition;g.Companion.Interrupt();g.Companion.HoldPosition=true;
            }
            return true;
        }
        IEnumerator Story()
        {
            var g=GardenGame.Instance;var camera=g.Player.View;
            if(g.Companion){lineHandler=key=>{if(CurrentShot>=0&&key==Shots[CurrentShot].Voice)lineDone=true;};g.Companion.LineFinished+=lineHandler;}
            for(int i=firstShot;i<Shots.Length;i++)
            {
                CurrentShot=i;var shot=Shots[i];
                if(!shot.From||!shot.To||!shot.Look||!camera){mode.Exit();yield break;}
                yield return Fade(true,.18f);
                if(!shot.From||!shot.Look||!camera){mode.Exit();yield break;}
                camera.transform.position=shot.From.position;camera.transform.LookAt(shot.Look);camera.fieldOfView=shot.Fov;
                yield return Fade(false,.24f);
                lineDone=false;if(g.Companion){g.Companion.transform.position=GuidePosition;g.Companion.transform.rotation=Quaternion.LookRotation(camera.transform.position-GuidePosition)*Quaternion.Euler(0,180,0);g.Companion.Say(shot.Voice,true);}
                ClipStarted?.Invoke(shot.Voice);
                var line=g.Companion?Array.Find(g.Companion.Lines,l=>l.key==shot.Voice):null;
                float duration=line!=null&&line.clip?line.clip.length:line!=null?Mathf.Max(2,line.text.Length*.2f):.8f;
                for(float t=0;!lineDone&&t<duration+1;t+=Time.deltaTime)
                {
                    if(!shot.From||!shot.To||!shot.Look||!camera){mode.Exit();yield break;}
                    float u=Mathf.Clamp01(t/duration);camera.transform.position=Vector3.Lerp(shot.From.position,shot.To.position,u);camera.transform.LookAt(shot.Look);camera.fieldOfView=shot.Fov;yield return null;
                }
                if(i==3){g.Sounds.PaperWind();yield return new WaitForSeconds(2.5f);}
            }
            yield return Fade(true,.2f);mode.Exit();
        }
        public void FlowerMoment(MoonflowerInteraction flower){if(!Playing)routine=StartCoroutine(Bloom(flower));}
        IEnumerator Bloom(MoonflowerInteraction flower)
        {
            yield return null;if(!flower||!Begin())yield break;
            var g=GardenGame.Instance;var camera=g.Player.View;
            Vector3 target=flower.transform.position+Vector3.up*.5f;
            Vector3 offset=(camera.transform.position-target).normalized*.9f+Vector3.up*.2f;
            Vector3 start=camera.transform.position;Quaternion rot=camera.transform.rotation;
            for(float t=0;t<2.8f;t+=Time.deltaTime){float u=Mathf.SmoothStep(0,1,Mathf.Clamp01(t/.7f));camera.transform.position=Vector3.Lerp(start,target+offset,u);camera.transform.rotation=Quaternion.Slerp(rot,Quaternion.LookRotation(target-(target+offset)),u);camera.fieldOfView=Mathf.Lerp(68,48,u);yield return null;}
            mode.Exit();if(g.Companion)g.Companion.Say("flower_first",true);
        }
        void Restore()
        {
            if(routine!=null)StopCoroutine(routine);routine=null;Playing=false;CurrentShot=-1;
            if(hands!=null)for(int i=0;i<hands.Length;i++)if(hands[i])hands[i].enabled=visible[i];
            var g=GardenGame.Instance;if(g&&g.Hud)g.Hud.PortalFade=0;if(g&&g.Companion){if(lineHandler!=null)g.Companion.LineFinished-=lineHandler;lineHandler=null;g.Companion.Interrupt();g.Companion.HoldPosition=guideHold;g.Companion.transform.SetPositionAndRotation(guidePosition,guideRotation);}
        }
        IEnumerator Fade(bool dark,float duration){var hud=GardenGame.Instance.Hud;for(float t=0;t<duration;t+=Time.deltaTime){if(hud)hud.PortalFade=dark?t/duration:1-t/duration;yield return null;}if(hud)hud.PortalFade=dark?1:0;}
        void OnDisable(){if(Playing&&mode)mode.Exit();}
    }
}
