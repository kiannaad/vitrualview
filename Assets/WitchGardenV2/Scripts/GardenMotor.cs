using UnityEngine;

namespace WitchGarden.V2
{
    [RequireComponent(typeof(CharacterController))]
    public class GardenMotor : MonoBehaviour
    {
        public Camera View;
        public Transform RightHand,LeftHand,HeldCan;
        public GardenInteractable Target {get;private set;}
        public bool Paused {get;private set;}
        public bool Inspecting {get;private set;}
        public bool InputEnabled=true;
        public float WalkSpeed=3.2f,SprintSpeed=5f,Sensitivity=1.7f;
        public Vector3 Spawn;
        public float SpawnYaw=180;
        public bool Busy;
        CharacterController controller;
        float pitch,fall,stepDistance,gesture;
        Vector3 handBaseL,handBaseR,lastPosition;
        Vector3 normalViewLocal,inspectOrigin;
        public int Respawns {get;private set;}
        public int SwingCount {get;private set;}
        public float SwingAmount=>gesture;
        readonly Collider[] flowerContacts=new Collider[32];
        float lastClick=-10;
        void Awake()
        {
            controller=GetComponent<CharacterController>();
            if(RightHand)handBaseR=RightHand.localPosition;
            if(LeftHand)handBaseL=LeftHand.localPosition;
            lastPosition=transform.position;
            normalViewLocal=View.transform.localPosition;
        }
        void Start(){SetPaused(false);}
        void Update()
        {
            var visit=GardenGame.Instance?GardenGame.Instance.Visit:null;
            if(visit&&(visit.AtTitle||visit.Returning||visit.CompletionOpen)){if(visit.CompletionOpen&&Input.GetKeyDown(KeyCode.Escape))visit.ContinueRoaming();return;}
            var mode=GetComponent<GardenInteractionMode>();
            if(mode&&mode.ExitedFrame==Time.frameCount)return;
            if(mode&&mode.Active){if(!Paused)TickHands(0);return;}
            if(!InputEnabled){if(Inspecting)View.transform.position=inspectOrigin;TickHands(0);View.fieldOfView=Mathf.Lerp(View.fieldOfView,Inspecting?24:68,Time.deltaTime*7);return;}
            if(Input.GetKeyDown(KeyCode.Escape))
            {
                if(Inspecting)SetInspect(false);
                else SetPaused(!Paused);
            }
            if(Input.GetKeyDown(KeyCode.M) && GardenGame.Instance) GardenGame.Instance.Sounds.ToggleMute();
            if(Input.GetKeyDown(KeyCode.G) && GardenGame.Instance && GardenGame.Instance.Companion)GardenGame.Instance.Companion.SpeakCurrent(true);
            if(Paused)return;
            if(Cursor.lockState!=CursorLockMode.Locked){if(Input.GetMouseButtonDown(0))SetPaused(false);return;}
            transform.Rotate(0,Input.GetAxisRaw("Mouse X")*Sensitivity,0);
            pitch=Mathf.Clamp(pitch-Input.GetAxisRaw("Mouse Y")*Sensitivity,-75,75);
            View.transform.localRotation=Quaternion.Euler(pitch,0,0);
            if(Inspecting)View.transform.position=inspectOrigin;
            Vector3 direction=Vector3.ClampMagnitude(transform.right*Input.GetAxisRaw("Horizontal")+transform.forward*Input.GetAxisRaw("Vertical"),1);
            MoveWorld(direction*((GetComponent<GardenWatering>()&&GetComponent<GardenWatering>().Pouring)?WalkSpeed*.55f:Input.GetKey(KeyCode.LeftShift)?SprintSpeed:WalkSpeed),Time.deltaTime);
            Probe();
            if(Input.GetMouseButtonDown(0)&&!Inspecting&&!Busy&&!(GardenGame.Instance&&GardenGame.Instance.HasCan))PerformClick();
            if(Input.GetKeyDown(KeyCode.E))
            {
                if(Inspecting)SetInspect(false);
                else if(Target && !Busy){if(Target.Use(this))Gesture();}
            }
            if(Inspecting && Input.GetMouseButtonDown(1))SetInspect(false);
            TickHands(direction.magnitude);
            View.fieldOfView=Mathf.Lerp(View.fieldOfView,Inspecting?24:68,Time.deltaTime*7);
        }
        public void MoveWorld(Vector3 velocity,float dt)
        {
            if(!controller)controller=GetComponent<CharacterController>();
            if(Inspecting||Busy)velocity=Vector3.zero;
            fall=controller.isGrounded ? -2 : Mathf.Max(-24,fall-18*dt);
            controller.Move((velocity+Vector3.up*fall)*dt);
            DetectFlowerContacts();
            Vector3 delta=transform.position-lastPosition;delta.y=0;stepDistance+=delta.magnitude;lastPosition=transform.position;
            if(stepDistance>.95f && controller.isGrounded){stepDistance=0;if(GardenGame.Instance)GardenGame.Instance.Sounds.Step(transform.position);}
            if(transform.position.y < -7)Respawn();
            if(GardenGame.Instance && GardenGame.Instance.InGarden)
            {
                if(transform.position.x>5 && transform.position.z>-5)Spawn=new Vector3(7,.3f,2);
                if(transform.position.z<-13)Spawn=new Vector3(9,.3f,-14.5f);
            }
        }
        public void Probe()
        {
            Target=null;
            if(Physics.Raycast(View.ViewportPointToRay(new Vector3(.5f,.5f)),out RaycastHit hit,3.6f,~(1<<8),QueryTriggerInteraction.Collide))
                Target=hit.collider.GetComponentInParent<GardenInteractable>();
        }
        public void Teleport(Vector3 position,float yaw)
        {
            controller.enabled=false;transform.position=position;transform.rotation=Quaternion.Euler(0,yaw,0);controller.enabled=true;
            fall=0;pitch=0;stepDistance=0;lastPosition=position;Target=null;View.transform.localRotation=Quaternion.identity;
        }
        public void Respawn(){Respawns++;Teleport(Spawn,SpawnYaw);if(GardenGame.Instance)GardenGame.Instance.Notify("星露将你送回了安全的花园小径");}
        public void AimAt(Vector3 point){if(Inspecting)View.transform.position=inspectOrigin;Vector3 d=point-View.transform.position;float y=Quaternion.LookRotation(d).eulerAngles.y;transform.rotation=Quaternion.Euler(0,y,0);if(Inspecting)View.transform.position=inspectOrigin;pitch=-Mathf.Asin(d.normalized.y)*Mathf.Rad2Deg;View.transform.localRotation=Quaternion.Euler(pitch,0,0);Probe();}
        public void SyncViewPitch(){pitch=Mathf.DeltaAngle(0,View.transform.localEulerAngles.x);}
        public void SetPaused(bool value){Paused=value;Time.timeScale=value?0:1;Cursor.lockState=value?CursorLockMode.None:CursorLockMode.Locked;Cursor.visible=value;}
        public void SetInspect(bool value)
        {
            Inspecting=value;
            if(value && GardenGame.Instance){inspectOrigin=GardenGame.Instance.Telescope.AimPoint+new Vector3(0,3.5f,-2.6f);View.transform.position=inspectOrigin;}
            else View.transform.localPosition=normalViewLocal;
            if(GardenGame.Instance)GardenGame.Instance.Notify(value?"星露星座 · 鼠标环顾 · E / 右键 / Esc 退出":"已收起望远镜");
        }
        public void Gesture(){gesture=1;SwingCount++;}
        public void PerformClick()
        {
            if(Paused||Busy||Inspecting||Time.time-lastClick<.2f)return;
            lastClick=Time.time;Gesture();Probe();
            if(Target && (Target.Action==GardenAction.WateringCan||Target.Action==GardenAction.FlowerTouch||Target.Action==GardenAction.FlowerBed))Target.Use(this);
        }
        void DetectFlowerContacts()
        {
            Vector3 center=transform.position+controller.center;
            float half=controller.height*.5f-controller.radius;
            int count=Physics.OverlapCapsuleNonAlloc(center+Vector3.up*half,center-Vector3.up*half,controller.radius+.025f,flowerContacts,1<<9,QueryTriggerInteraction.Collide);
            for(int i=0;i<count;i++){var flower=flowerContacts[i].GetComponentInParent<GardenVisual>();if(flower&&flower.TouchFlower)flower.Contact(this);}
        }
        void TickHands(float moving)
        {
            gesture=Mathf.MoveTowards(gesture,0,Time.deltaTime*2.5f);
            float bob=Mathf.Sin(Time.time*9)*.008f*moving;
            float arc=Mathf.Sin((1-gesture)*Mathf.PI)*(gesture>0?1:0);
            if(RightHand){RightHand.localPosition=handBaseR+new Vector3(-arc*.17f,bob+arc*.08f,-arc*.14f);RightHand.localRotation=Quaternion.Euler(-arc*75,-arc*20,-10-arc*32);}
            if(LeftHand)LeftHand.localPosition=handBaseL+Vector3.up*(-bob);
            bool hide=Inspecting||(GetComponent<GardenInteractionMode>()&&GetComponent<GardenInteractionMode>().Current==GardenMode.Sequence);
            if(RightHand)RightHand.gameObject.SetActive(!hide);
            if(LeftHand)LeftHand.gameObject.SetActive(!hide);
            if(HeldCan)HeldCan.gameObject.SetActive(GardenGame.Instance && GardenGame.Instance.HasCan && !hide);
        }
        void OnDisable(){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;Time.timeScale=1;}
    }
}
