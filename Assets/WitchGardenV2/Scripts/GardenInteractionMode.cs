using UnityEngine;

namespace WitchGarden.V2
{
    public enum GardenMode { Free, Mirror, Sky, Sequence, Wish, Reading, Farewell }

    // One owner restores the complete first-person state, including skipped sequences.
    public class GardenInteractionMode : MonoBehaviour
    {
        public GardenMode Current {get;private set;}
        public bool Active=>Current!=GardenMode.Free;
        public int EnteredFrame {get;private set;}=-1;
        public int ExitedFrame {get;private set;}=-1;
        public System.Action OnExit;
        GardenMotor player;
        Vector3 position,viewPosition;
        Quaternion rotation,viewRotation;
        float fov;
        bool input,busy;
        public bool TryEnter(GardenMode mode)
        {
            if(Active||mode==GardenMode.Free)return false;
            player=GetComponent<GardenMotor>();
            if(!player||player.Paused||player.Busy||player.Inspecting)return false;
            position=player.transform.position;rotation=player.transform.rotation;
            viewPosition=player.View.transform.localPosition;viewRotation=player.View.transform.localRotation;fov=player.View.fieldOfView;
            input=player.InputEnabled;busy=player.Busy;Current=mode;EnteredFrame=Time.frameCount;player.Busy=true;
            var water=GetComponent<GardenWatering>();if(water)water.StopPour();
            Cursor.lockState=(mode==GardenMode.Wish||mode==GardenMode.Reading)?CursorLockMode.None:CursorLockMode.Locked;
            Cursor.visible=Cursor.lockState==CursorLockMode.None;
            return true;
        }
        public void Exit()
        {
            if(!Active)return;
            Current=GardenMode.Free;ExitedFrame=Time.frameCount;
            if(player)
            {
                player.Teleport(position,rotation.eulerAngles.y);player.transform.rotation=rotation;
                player.View.transform.localPosition=viewPosition;player.View.transform.localRotation=viewRotation;player.View.fieldOfView=fov;
                player.SyncViewPitch();player.InputEnabled=input;player.Busy=busy;
                Cursor.lockState=player.Paused?CursorLockMode.None:CursorLockMode.Locked;Cursor.visible=player.Paused;
            }
            var callback=OnExit;OnExit=null;callback?.Invoke();
        }
        void Update(){if(Active&&Time.frameCount>EnteredFrame&&Input.GetKeyDown(KeyCode.Escape))Exit();}
        void OnDisable(){Exit();}
    }
}
