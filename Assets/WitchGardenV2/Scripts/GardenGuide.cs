using System;
using System.Collections;
using UnityEngine;

namespace WitchGarden.V2
{
    public class GardenGuide : MonoBehaviour
    {
        [Serializable] public class Line {public string key,text;public AudioClip clip;}
        public Line[] Lines;
        public AudioSource Voice;
        public string Subtitle {get;private set;}
        public string CurrentLine {get;private set;}
        public int SpokenCount {get;private set;}
        public float FollowingDistance {get;private set;}
        public bool Speaking=>Voice&&Voice.isPlaying;
        Vector3 velocity;
        string lastState;
        float remaining,lastSpeech=-20;
        bool pausedAudio;
        float fadeRemaining,voiceVolume=.92f;
        void Awake(){if(Voice)voiceVolume=Voice.volume;}
        public bool HoldPosition;
        public event Action<string> LineFinished;
        bool lineActive;
        public void Interrupt(){fadeRemaining=0;if(Voice){Voice.Stop();Voice.volume=voiceVolume;}Subtitle="";CurrentLine="";remaining=0;lineActive=false;lastSpeech=Time.time;}
        IEnumerator Start()
        {
            yield return new WaitForSeconds(.7f);SnapToVisitor();lastState=State();Say("intro",true);
        }
        string State()
        {
            var g=GardenGame.Instance;if(!g)return "";
            return (!g.InGarden?"room":g.Completed?"complete":g.TreeAwake?"tree":g.MirrorsAligned?"mirrors":g.Watered?"flowers":g.HasCan?"pickup":"arrival");
        }
        void Update()
        {
            var g=GardenGame.Instance;if(!g||!g.Player)return;
            var visitor=g.Player;
            if(Voice)
            {
                if(!visitor.Paused&&fadeRemaining>0){fadeRemaining=Mathf.Max(0,fadeRemaining-Time.deltaTime);Voice.volume=voiceVolume*fadeRemaining/.2f;if(fadeRemaining<=0)Interrupt();}
                Voice.mute=g.Sounds&&g.Sounds.Muted;
                if(visitor.Paused&&!pausedAudio){Voice.Pause();pausedAudio=true;}
                else if(!visitor.Paused&&pausedAudio){Voice.UnPause();pausedAudio=false;}
            }
            if(!visitor.Paused)remaining=Mathf.Max(0,remaining-Time.deltaTime);
            if(remaining<=0){Subtitle="";if(lineActive){lineActive=false;LineFinished?.Invoke(CurrentLine);}}
            string state=State();
            if(lastState!=null&&state!=lastState)
            {
                lastState=state;
                if(state=="room"||state=="arrival")Say(state=="room"?"return":state,true);
            }
            if(HoldPosition)return;
            Vector3 target=FollowPoint();
            if(Vector3.Distance(transform.position,target)>8){transform.position=target;velocity=Vector3.zero;}
            transform.position=Vector3.SmoothDamp(transform.position,target,ref velocity,.35f,8,Time.deltaTime);
            Vector3 direction=visitor.View.transform.position-transform.position;direction.y*=.2f;
            if(direction.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(direction)*Quaternion.Euler(0,180,0),Time.deltaTime*7);
            FollowingDistance=Vector3.Distance(transform.position,visitor.transform.position+Vector3.up*1.4f);
        }
        Vector3 FollowPoint()
        {
            var p=GardenGame.Instance.Player;
            return p.transform.position+p.transform.forward*1.45f-p.transform.right*.8f+Vector3.up*(1.05f+Mathf.Sin(Time.time*1.65f)*.08f);
        }
        public void SnapToVisitor(){if(GardenGame.Instance&&GardenGame.Instance.Player){transform.position=FollowPoint();velocity=Vector3.zero;}}
        public bool Say(string key,bool force=false)
        {
            var game=GardenGame.Instance;var mode=game&&game.Player?game.Player.GetComponent<GardenInteractionMode>():null;
            if(mode&&mode.Active)
            {
                if(mode.Current==GardenMode.Farewell&&key!="visit_farewell")return false;
                if(mode.Current==GardenMode.Sequence&&!key.StartsWith("sakura_"))return false;
                if(mode.Current==GardenMode.Sky&&!key.StartsWith("sky_"))return false;
                if(mode.Current==GardenMode.Wish||mode.Current==GardenMode.Reading)return false;
                if(mode.Current==GardenMode.Mirror&&!key.StartsWith("mirror"))return false;
            }
            if(!force&&Time.time-lastSpeech<10)return false;
            var line=Array.Find(Lines,l=>l.key==key);
            if(line==null)return false;
            fadeRemaining=0;CurrentLine=key;Subtitle=line.text;if(Voice){Voice.volume=voiceVolume;Voice.Stop();}
            if(line.clip&&Voice){Voice.clip=line.clip;Voice.Play();remaining=line.clip.length/Voice.pitch+.4f;}
            else{remaining=Mathf.Max(2,line.text.Length*.2f);Debug.LogWarning("Missing voice clip; showing subtitle: "+key);}
            lastSpeech=Time.time;SpokenCount++;lineActive=true;
            if(GardenGame.Instance)GardenGame.Instance.Notify("露米正在说话 · G 可重听当前参观建议",3);
            return true;
        }
        public void FadeOut(){fadeRemaining=.2f;}
        public void SpeakCurrent(bool force=false)
        {
            var g=GardenGame.Instance;if(!g)return;
            Say(!g.InGarden?"room_hint":"tour_hint",force);
        }
    }
}
