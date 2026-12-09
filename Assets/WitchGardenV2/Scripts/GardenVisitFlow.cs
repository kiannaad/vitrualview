using System.Collections;
using UnityEngine;

namespace WitchGarden.V2
{
    [System.Flags] public enum GardenExperience { None=0, Flowers=1, Mirrors=2, Wishes=4, Stars=8, All=15 }
    public class GardenVisitFlow : MonoBehaviour
    {
        public GardenExperience Experiences {get;private set;}
        public int Count {get{int n=0;for(int i=0;i<4;i++)if(((int)Experiences&(1<<i))!=0)n++;return n;}}
        public bool Ready=>Experiences==GardenExperience.All;
        public bool Presented {get;private set;}
        public bool CompletionOpen {get;private set;}
        public bool AtTitle {get;private set;}
        public bool Returning {get;private set;}
        public bool AutoCompletion=true;
        float idle;
        Coroutine farewell;
        public bool Has(GardenExperience experience)=>(Experiences&experience)==experience;
        public void Mark(GardenExperience experience){Experiences|=experience&GardenExperience.All;}
        void Update()
        {
            var g=GardenGame.Instance;if(!g||!g.Player||!AutoCompletion||!Ready||Presented||AtTitle||Returning)return;
            var p=g.Player;var mode=p.GetComponent<GardenInteractionMode>();var water=p.GetComponent<GardenWatering>();var wish=FindObjectOfType<GardenWishTree>();
            bool safe=g.InGarden&&p.InputEnabled&&!p.Paused&&!p.Busy&&!p.Inspecting&&!g.Transitioning&&(!mode||!mode.Active)&&(!water||!water.Pouring)&&(!wish||!wish.Hanging)&&(!g.Companion||string.IsNullOrEmpty(g.Companion.Subtitle));
            idle=safe?idle+Time.deltaTime:0;if(idle>.6f&&mode&&mode.TryEnter(GardenMode.Farewell)){Presented=true;mode.OnExit=FinishFarewell;farewell=StartCoroutine(Farewell());}
        }
        IEnumerator Farewell()
        {
            var g=GardenGame.Instance;bool spoken=g.Companion&&g.Companion.Say("visit_farewell",true);
            if(spoken){yield return null;while(g.Companion&&!string.IsNullOrEmpty(g.Companion.Subtitle))yield return null;}
            else{g.Notify("花有所期，愿有所寄。这一程星光，就陪你到这里。",4);yield return new WaitForSeconds(4);}
            g.Player.GetComponent<GardenInteractionMode>().Exit();
        }
        void FinishFarewell()
        {
            if(farewell!=null)StopCoroutine(farewell);farewell=null;
            var g=GardenGame.Instance;if(!g)return;if(g.Companion)g.Companion.Interrupt();CompletionOpen=true;g.Hud.ShowCompletion();
        }
        public void ContinueRoaming(){CompletionOpen=false;var g=GardenGame.Instance;g.Hud.HideCompletion();}
        public void EndVisit()
        {
            if(Returning||AtTitle)return;Returning=true;CompletionOpen=false;
            var g=GardenGame.Instance;var mode=g.Player.GetComponent<GardenInteractionMode>();if(mode)mode.Exit();CompletionOpen=false;
            g.Player.GetComponent<GardenWatering>().StopPour();if(g.Companion)g.Companion.Interrupt();g.Player.SetPaused(false);g.Player.Busy=true;g.Player.InputEnabled=false;g.Hud.HideCompletion();StartCoroutine(ReturnToTitle());
        }
        IEnumerator ReturnToTitle()
        {
            var g=GardenGame.Instance;for(float t=0;t<.65f;t+=Time.unscaledDeltaTime){g.Hud.PortalFade=t/.65f;yield return null;}
            g.Hud.PortalFade=0;Returning=false;AtTitle=true;g.Player.Busy=false;g.Player.SetPaused(true);g.Hud.ShowTitle();
        }
    }
}
