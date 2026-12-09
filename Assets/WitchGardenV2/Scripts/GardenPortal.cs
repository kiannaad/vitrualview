using System.Collections;
using UnityEngine;

namespace WitchGarden.V2
{
    public class GardenPortal : MonoBehaviour
    {
        public bool ToGarden;
        public Vector3 Destination;
        public float ArrivalYaw=180;
        public Camera PreviewCamera;
        public BoxCollider Passage;
        public int Transits {get;private set;}
        float cooldown,nextPreview;
        void Start(){if(PreviewCamera){PreviewCamera.enabled=false;PreviewCamera.Render();}}
        void Update()
        {
            var g=GardenGame.Instance;if(!g||!g.Player||g.Player.Paused)return;
            float distance=Vector3.Distance(transform.position,g.Player.transform.position+Vector3.up);
            if(PreviewCamera&&distance<11&&Time.time>nextPreview){nextPreview=Time.time+.25f;PreviewCamera.Render();}
            if(Time.time<cooldown||g.Transitioning||ToGarden==g.InGarden||!Passage)return;
            // The capsule's central point crosses the visible opening. This also
            // works with CharacterController configurations that suppress trigger callbacks.
            if(Passage.bounds.Contains(g.Player.transform.position+Vector3.up*.95f))Begin(g.Player);
        }
        void OnTriggerEnter(Collider other){var player=other.GetComponentInParent<GardenMotor>();if(player)Begin(player);}
        public bool Begin(GardenMotor player)
        {
            var g=GardenGame.Instance;
            if(!g||g.Transitioning||Time.time<cooldown||ToGarden==g.InGarden)return false;
            StartCoroutine(Transfer(player));return true;
        }
        IEnumerator Transfer(GardenMotor player)
        {
            var g=GardenGame.Instance;g.Transitioning=true;player.Busy=true;cooldown=Time.time+2.5f;
            for(float t=0;t<1;t+=Time.deltaTime*3.5f){g.Hud.PortalFade=Mathf.SmoothStep(0,1,t);yield return null;}
            g.Hud.PortalFade=1;
            player.Teleport(Destination,ArrivalYaw);player.Spawn=Destination;player.SpawnYaw=ArrivalYaw;g.SetLocation(ToGarden);Transits++;
            if(g.Companion)g.Companion.SnapToVisitor();g.Sounds.Cue(9);
            yield return new WaitForSeconds(.12f);
            for(float t=1;t>0;t-=Time.deltaTime*2.6f){g.Hud.PortalFade=t;yield return null;}
            g.Hud.PortalFade=0;player.Busy=false;g.Transitioning=false;
            g.Notify(ToGarden?"星露庭院 · 夜间自由参观。露米会陪在你身边。":"已返回现代参观室 · 可再次进入奇幻之门",5);
        }
    }
}
