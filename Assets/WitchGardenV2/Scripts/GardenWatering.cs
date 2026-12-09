using UnityEngine;

namespace WitchGarden.V2
{
    public class GardenWatering : MonoBehaviour
    {
        public bool Pouring {get;private set;}
        public MoonflowerInteraction LastFlower {get;private set;}
        GardenMotor player;
        LineRenderer stream;
        Material material;
        bool requireRelease;
        float nextSound,nextSplash;
        Quaternion heldRotation;
        void Awake(){player=GetComponent<GardenMotor>();}
        public static void BindFlowers()
        {
            foreach(var v in FindObjectsOfType<GardenVisual>())if(v.TouchFlower&&!v.GetComponent<MoonflowerInteraction>())v.gameObject.AddComponent<MoonflowerInteraction>();
        }
        void Update()
        {
            if(!Input.GetMouseButton(0))requireRelease=false;
            var g=GardenGame.Instance;var mode=GetComponent<GardenInteractionMode>();
            if(!g||!g.HasCan||!player.InputEnabled||player.Paused||player.Busy||player.Inspecting||(mode&&mode.Active)||requireRelease||Cursor.lockState!=CursorLockMode.Locked){if(Pouring)StopPour();return;}
            if(Input.GetMouseButton(0))TickPour(Time.deltaTime);else if(Pouring)StopPour();
        }
        public void TickPour(float seconds)
        {
            var g=GardenGame.Instance;if(!g||!g.HasCan||player.Paused||player.Busy||player.Inspecting)return;
            if(!Pouring)
            {
                Pouring=true;if(g.Companion)g.Companion.Interrupt();
                heldRotation=player.HeldCan?player.HeldCan.localRotation:Quaternion.identity;
                var go=new GameObject("Moonwater continuous stream");stream=go.AddComponent<LineRenderer>();
                material=new Material(g.ParticleMaterial);material.SetColor("_Color",new Color(.4f,.8f,1,.85f));stream.sharedMaterial=material;
                stream.positionCount=10;stream.startWidth=.018f;stream.endWidth=.03f;stream.numCapVertices=3;stream.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            if(player.HeldCan)player.HeldCan.localRotation=Quaternion.Slerp(player.HeldCan.localRotation,Quaternion.Euler(0,180,-32),seconds*8);
            Ray ray=player.View.ViewportPointToRay(new Vector3(.5f,.5f));
            Vector3 end=ray.GetPoint(3.5f);LastFlower=null;
            var hits=Physics.RaycastAll(ray,3.6f,~(1<<8),QueryTriggerInteraction.Collide);
            System.Array.Sort(hits,(a,b)=>a.distance.CompareTo(b.distance));
            foreach(var hit in hits)
            {
                if(hit.collider.GetComponentInParent<GardenGuide>()||hit.collider.GetComponentInParent<GardenMotor>())continue;
                var flower=hit.collider.GetComponentInParent<MoonflowerInteraction>();
                if(flower){LastFlower=flower;end=hit.point;break;}
                // The legacy flower-bed envelope must not intercept individual flowers.
                var interact=hit.collider.GetComponent<GardenInteractable>();
                if(hit.collider.isTrigger||(interact&&interact.Action==GardenAction.FlowerBed))continue;
                end=hit.point;break;
            }
            Vector3 nozzle=player.HeldCan?player.HeldCan.TransformPoint(new Vector3(.4f,.4f,0)):ray.GetPoint(.4f);
            for(int i=0;i<10;i++){float u=i/9f;stream.SetPosition(i,Vector3.Lerp(nozzle,end,u)+Vector3.up*Mathf.Sin(u*Mathf.PI)*.12f);}
            if(LastFlower)
            {
                LastFlower.ApplyWater(seconds);
            }
            if(Time.time>=nextSplash){nextSplash=Time.time+.15f;g.Burst(end,new Color(.4f,.8f,1),3,.4f);}
            if(Time.time>=nextSound){nextSound=Time.time+1.4f;g.Sounds.Cue(1);}
        }
        public void StopPour()
        {
            if(Pouring&&player&&player.HeldCan)player.HeldCan.localRotation=heldRotation;
            Pouring=false;LastFlower=null;requireRelease=true;
            if(stream)Destroy(stream.gameObject);if(material)Destroy(material);stream=null;material=null;
        }
        void OnDisable(){StopPour();}
    }
}
