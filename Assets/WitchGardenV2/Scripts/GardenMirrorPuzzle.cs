using UnityEngine;

namespace WitchGarden.V2
{
    public class GardenMirrorPuzzle : MonoBehaviour
    {
        public Transform[] Mirrors;
        public Transform Receiver;
        public LineRenderer[] Rays;
        public LineRenderer Pattern;
        public int[] Slots={0,0,0};
        public int[] Solution={1,2,1};
        public int Selected {get;private set;}=-1;
        public bool Aligned {get;private set;}
        public bool EverAligned {get;private set;}
        Quaternion[] rest;
        Vector3[] origin;
        bool[] hits=new bool[3];
        Vector3[] patternPath;
        float reveal;
        public int HitCount=> (hits[0]?1:0)+(hits[1]?1:0)+(hits[2]?1:0);
        void Awake(){patternPath=new Vector3[Pattern.positionCount];Pattern.GetPositions(patternPath);rest=new Quaternion[3];origin=new Vector3[3];for(int i=0;i<3;i++){rest[i]=Mirrors[i].localRotation;origin[i]=Mirrors[i].position;}Evaluate();}
        public bool Enter(int index)
        {
            var g=GardenGame.Instance;var mode=g.Player.GetComponent<GardenInteractionMode>();
            if(!mode.TryEnter(GardenMode.Mirror))return false;
            Selected=Mathf.Clamp(index,0,2);mode.OnExit=()=>{Selected=-1;if(g.Companion)g.Companion.Interrupt();};
            if(g.Companion){g.Companion.Interrupt();g.Companion.Say("mirror_hint",true);}
            return true;
        }
        public void SetAngle(int index,int slot)
        {
            Slots[index]=((slot%3)+3)%3;Evaluate();
            if(GardenGame.Instance)GardenGame.Instance.Sounds.Cue(2);
        }
        public void Evaluate()
        {
            if(rest==null||!Receiver)return;
            for(int i=0;i<3;i++)
            {
                float angle=(Slots[i]-Solution[i])*32;
                Mirrors[i].localRotation=rest[i]*Quaternion.Euler(0,angle,0);
                Vector3 desired=(Receiver.position-origin[i]).normalized;
                Vector3 direction=Quaternion.AngleAxis(angle,Vector3.up)*desired;
                float distance=Vector3.Distance(origin[i],Receiver.position);
                float along=Vector3.Dot(Receiver.position-origin[i],direction);
                hits[i]=along>0&&Vector3.Distance(origin[i]+direction*along,Receiver.position)<.16f;
                var line=Rays[i];line.positionCount=2;line.SetPosition(0,origin[i]);line.SetPosition(1,origin[i]+direction*distance);
                line.startColor=line.endColor=hits[i]?new Color(1,.86f,.5f):new Color(.35f,.47f,.65f,.4f);
            }
            bool previous=Aligned;Aligned=hits[0]&&hits[1]&&hits[2];Pattern.gameObject.SetActive(Aligned);
            if(!Aligned||!previous)reveal=0;
            if(Aligned&&!previous&&GardenGame.Instance)
            {
                var g=GardenGame.Instance;g.Sounds.Cue(3);g.Burst(Receiver.position,new Color(1,.8f,.4f),50);
                if(!EverAligned){EverAligned=true;g.MirrorSolved();}
            }
        }
        void Update()
        {
            if(Aligned){reveal=Mathf.Min(1,reveal+Time.deltaTime*1.4f);int count=Mathf.Clamp(Mathf.RoundToInt(patternPath.Length*reveal),2,patternPath.Length);Pattern.positionCount=count;for(int i=0;i<count;i++)Pattern.SetPosition(i,patternPath[i]);Pattern.startColor=Pattern.endColor=new Color(1,.8f,.45f,1);}
            if(Selected<0||GardenGame.Instance.Player.Paused||Time.frameCount<=GardenGame.Instance.Player.GetComponent<GardenInteractionMode>().EnteredFrame)return;
            if(Input.GetKeyDown(KeyCode.A)||Input.GetKeyDown(KeyCode.LeftArrow))SetAngle(Selected,Slots[Selected]-1);
            if(Input.GetKeyDown(KeyCode.D)||Input.GetKeyDown(KeyCode.RightArrow))SetAngle(Selected,Slots[Selected]+1);
            if(Input.GetKeyDown(KeyCode.E))GardenGame.Instance.Player.GetComponent<GardenInteractionMode>().Exit();
        }
    }
}
