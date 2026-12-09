using System;
using UnityEngine;

namespace WitchGarden.V2
{
    public class GardenSkyObservation : MonoBehaviour
    {
        [Serializable] public class Target {public string Name,Key;public Transform Point;public bool Found;public GameObject Detail;}
        public Target[] Targets;
        public int ActiveTarget {get;private set;}=-1;
        public bool Observing {get;private set;}
        public int FoundCount {get{int n=0;foreach(var t in Targets)if(t.Found)n++;return n;}}
        public string Hint=>ActiveTarget>=0?Targets[ActiveTarget].Name+" · G 重听 · 发现 "+FoundCount+" / 4":"寻找星光 · 鼠标转向 / 滚轮变焦 · 发现 "+FoundCount+" / 4";
        GardenMotor player;GardenGuide guide;GardenInteractionMode mode;
        Vector3 guidePosition;Quaternion guideRotation;bool guideHold;
        float yaw,pitch,zoom=28,dwell,away;int candidate=-1;
        int enteredFrame;
        public void AimAt(Vector3 point){var rot=Quaternion.LookRotation(point-player.View.transform.position).eulerAngles;yaw=rot.y;pitch=Mathf.DeltaAngle(0,rot.x);}
        public bool Enter()
        {
            var g=GardenGame.Instance;player=g.Player;mode=player.GetComponent<GardenInteractionMode>();if(!mode.TryEnter(GardenMode.Sky))return false;
            guide=g.Companion;Observing=true;enteredFrame=Time.frameCount;mode.OnExit=Exit;ActiveTarget=-1;candidate=-1;dwell=away=0;
            player.SetInspect(true);player.View.transform.position=g.Telescope.AimPoint+new Vector3(0,5.4f,-1.5f);
            Vector3 d=Targets[0].Point.position-player.View.transform.position;var rot=Quaternion.LookRotation(d).eulerAngles;yaw=rot.y;pitch=Mathf.DeltaAngle(0,rot.x);zoom=28;
            if(guide){guidePosition=guide.transform.position;guideRotation=guide.transform.rotation;guideHold=guide.HoldPosition;guide.HoldPosition=true;guide.transform.position=g.Telescope.transform.position+new Vector3(-1.1f,.8f,.7f);guide.Interrupt();var wishes=FindObjectOfType<GardenWishTree>();guide.Say(wishes&&wishes.HasWish?"sky_enter":"sky_enter_free",true);}
            g.Sounds.Cue(10);return true;
        }
        void Update()
        {
            if(!Observing||player.Paused)return;
            if(Time.frameCount>enteredFrame&&(Input.GetKeyDown(KeyCode.E)||Input.GetMouseButtonDown(1))){mode.Exit();return;}
            if(player.InputEnabled){yaw+=Input.GetAxisRaw("Mouse X")*player.Sensitivity*.65f;pitch=Mathf.Clamp(pitch-Input.GetAxisRaw("Mouse Y")*player.Sensitivity*.65f,-70,-5);zoom=Mathf.Clamp(zoom-Input.mouseScrollDelta.y*3,16,48);}
            player.View.transform.rotation=Quaternion.Euler(pitch,yaw,0);player.View.fieldOfView=zoom;
            ObserveDirection(player.View.transform.forward,Time.deltaTime);
            if(Input.GetKeyDown(KeyCode.G)&&ActiveTarget>=0&&guide)guide.Say(Targets[ActiveTarget].Key,true);
        }
        public void ObserveDirection(Vector3 direction,float dt)
        {
            if(!Observing)return;
            float nearest=3;int next=-1;
            for(int i=0;i<Targets.Length;i++){float angle=Vector3.Angle(direction,Targets[i].Point.position-player.View.transform.position);if(angle<nearest){nearest=angle;next=i;}}
            if(ActiveTarget>=0)
            {
                float angle=Vector3.Angle(direction,Targets[ActiveTarget].Point.position-player.View.transform.position);
                if(angle<=6){away=0;return;}
                away+=dt;if(away<.5f)return;
                if(guide)guide.FadeOut();ActiveTarget=-1;candidate=-1;dwell=0;away=0;
            }
            if(next!=candidate){candidate=next;dwell=0;}if(candidate<0)return;
            dwell+=dt;if(dwell<1)return;
            ActiveTarget=candidate;var target=Targets[ActiveTarget];string voice=target.Found?target.Key+"_short":target.Key;target.Found=true;
            if(target.Detail)target.Detail.SetActive(true);if(guide){guide.Interrupt();guide.Say(voice,true);}GardenGame.Instance.ObservedSky();
            var meteor=target.Point.GetComponent<ParticleSystem>();if(meteor)meteor.Emit(3);
        }
        void Exit()
        {
            bool saw=ActiveTarget>=0;Observing=false;ActiveTarget=-1;player.SetInspect(false);
            if(guide){guide.Interrupt();guide.HoldPosition=guideHold;guide.transform.SetPositionAndRotation(guidePosition,guideRotation);if(saw)guide.Say("sky_leave",true);}
        }
        void OnDisable(){if(Observing&&mode)mode.Exit();}
    }
}
