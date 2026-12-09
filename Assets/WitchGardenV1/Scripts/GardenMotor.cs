using UnityEngine;

namespace WitchGarden.V1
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
            if(!InputEnabled){if(Inspecting)View.transform.position=inspectOrigin;TickHands(0);View.fieldOfView=Mathf.Lerp(View.fieldOfView,Inspecting?24:68,Time.deltaTime*7);return;}
            if(Input.GetKeyDown(KeyCode.Escape))
            {
                if(Inspecting)SetInspect(false);
                else SetPaused(!Paused);
            }
            if(Input.GetKeyDown(KeyCode.M) && GardenGame.Instance) GardenGame.Instance.Sounds.ToggleMute();
            if(Paused)return;
            if(Cursor.lockState!=CursorLockMode.Locked){if(Input.GetMouseButtonDown(0))SetPaused(false);return;}
            transform.Rotate(0,Input.GetAxisRaw("Mouse X")*Sensitivity,0);
            pitch=Mathf.Clamp(pitch-Input.GetAxisRaw("Mouse Y")*Sensitivity,-75,75);
            View.transform.localRotation=Quaternion.Euler(pitch,0,0);
            if(Inspecting)View.transform.position=inspectOrigin;
            Vector3 direction=Vector3.ClampMagnitude(transform.right*Input.GetAxisRaw("Horizontal")+transform.forward*Input.GetAxisRaw("Vertical"),1);
            MoveWorld(direction*(Input.GetKey(KeyCode.LeftShift)?SprintSpeed:WalkSpeed),Time.deltaTime);
            Probe();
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
            Vector3 delta=transform.position-lastPosition;delta.y=0;stepDistance+=delta.magnitude;lastPosition=transform.position;
            if(stepDistance>.95f && controller.isGrounded){stepDistance=0;if(GardenGame.Instance)GardenGame.Instance.Sounds.Step();}
            if(transform.position.y < -7)Respawn();
            if(GardenGame.Instance)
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
            fall=0;pitch=0;lastPosition=position;View.transform.localRotation=Quaternion.identity;
        }
        public void Respawn(){Respawns++;Teleport(Spawn,SpawnYaw);if(GardenGame.Instance)GardenGame.Instance.Notify("星露将你送回了安全的花园小径");}
        public void AimAt(Vector3 point){if(Inspecting)View.transform.position=inspectOrigin;Vector3 d=point-View.transform.position;float y=Quaternion.LookRotation(d).eulerAngles.y;transform.rotation=Quaternion.Euler(0,y,0);if(Inspecting)View.transform.position=inspectOrigin;pitch=-Mathf.Asin(d.normalized.y)*Mathf.Rad2Deg;View.transform.localRotation=Quaternion.Euler(pitch,0,0);Probe();}
        public void SetPaused(bool value){Paused=value;Time.timeScale=value?0:1;Cursor.lockState=value?CursorLockMode.None:CursorLockMode.Locked;Cursor.visible=value;}
        public void SetInspect(bool value)
        {
            Inspecting=value;
            if(value && GardenGame.Instance){inspectOrigin=GardenGame.Instance.Telescope.AimPoint+new Vector3(0,3.5f,-2.6f);View.transform.position=inspectOrigin;}
            else View.transform.localPosition=normalViewLocal;
            if(GardenGame.Instance)GardenGame.Instance.Notify(value?"星露星座 · 鼠标环顾 · E / 右键 / Esc 退出":"已收起望远镜");
        }
        public void Gesture(){gesture=1;}
        void TickHands(float moving)
        {
            gesture=Mathf.MoveTowards(gesture,0,Time.deltaTime*1.7f);
            float bob=Mathf.Sin(Time.time*9)*.008f*moving;
            if(RightHand){RightHand.localPosition=handBaseR+new Vector3(0,bob+Mathf.Sin(gesture*Mathf.PI)*.045f,-Mathf.Sin(gesture*Mathf.PI)*.05f);RightHand.localRotation=Quaternion.Euler(-gesture*22,0,-gesture*10);}
            if(LeftHand)LeftHand.localPosition=handBaseL+Vector3.up*(-bob);
            if(RightHand)RightHand.gameObject.SetActive(!Inspecting);
            if(LeftHand)LeftHand.gameObject.SetActive(!Inspecting);
            if(HeldCan)HeldCan.gameObject.SetActive(GardenGame.Instance && GardenGame.Instance.HasCan && !Inspecting);
        }
        void OnDisable(){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;Time.timeScale=1;}
    }
}
