using UnityEngine;

namespace WitchGarden.V2
{
    public class MoonflowerInteraction : MonoBehaviour
    {
        public float WaterReceived {get;private set;}
        public bool Awakened {get;private set;}
        public int WaterHits {get;private set;}
        GardenVisual visual;
        float nextRipple,lastWater=-10;
        void Awake(){visual=GetComponent<GardenVisual>();}
        public bool ApplyWater(float seconds)
        {
            if(seconds<=0)return false;
            WaterHits++;WaterReceived+=seconds;lastWater=Time.time;
            if(visual){visual.DesiredGlow=Mathf.Min(.8f,.15f+WaterReceived*.5f);if(Time.time>=nextRipple)visual.Poke();}
            if(Time.time>=nextRipple)
            {
                nextRipple=Time.time+.35f;
                var g=GardenGame.Instance;if(g)g.Burst(transform.position+Vector3.up*.45f,new Color(.45f,.7f,1),5,.6f);
            }
            if(Awakened||WaterReceived<.8f)return false;
            Awakened=true;if(visual)visual.Awaken();
            if(GardenGame.Instance)GardenGame.Instance.FlowerAwakened(this);
            return true;
        }
        void Update(){if(visual&&Time.time-lastWater>.5f)visual.DesiredGlow=Mathf.Lerp(visual.DesiredGlow,Awakened?.42f:0,Time.deltaTime*2);}
    }
}
