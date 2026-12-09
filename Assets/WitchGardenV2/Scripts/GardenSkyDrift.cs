using UnityEngine;
namespace WitchGarden.V2
{
    public class GardenSkyDrift : MonoBehaviour
    {
        public bool Whale;
        Vector3 origin;
        void Start(){origin=transform.position;}
        void Update(){if(Whale)transform.position=origin+new Vector3(Mathf.Sin(Time.time*.07f)*2,Mathf.Sin(Time.time*.2f)*.35f,0);}
    }
}
