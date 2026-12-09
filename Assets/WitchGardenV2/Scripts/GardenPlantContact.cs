using UnityEngine;
namespace WitchGarden.V2
{
    // Four shared samples bend nearby grass on the GPU; no per-blade colliders or material clones.
    public class GardenPlantContact : MonoBehaviour
    {
        readonly Vector4[] samples=new Vector4[4];
        Vector3 previous;
        bool initialized;
        public float TrailStrength=>samples[1].w;
        void LateUpdate()
        {
            var g=GardenGame.Instance;bool active=g&&g.InGarden&&g.Player&&!g.Player.Inspecting&&!g.Transitioning&&(!g.Visit||(!g.Visit.AtTitle&&!g.Visit.Returning))&&(!g.Player.GetComponent<GardenInteractionMode>()||g.Player.GetComponent<GardenInteractionMode>().Current!=GardenMode.Sequence);
            Shader.SetGlobalFloat("_GardenContactEnabled",active?1:0);if(!active){initialized=false;return;}
            Vector3 p=transform.position;
            if(!initialized||Vector3.Distance(previous,p)>2){for(int i=0;i<4;i++)samples[i]=new Vector4(p.x,p.y,p.z,0);previous=p;initialized=true;}
            for(int i=1;i<4;i++)samples[i].w=Mathf.MoveTowards(samples[i].w,0,Time.deltaTime*1.8f);
            if(Vector3.Distance(previous,p)>.18f){for(int i=3;i>1;i--)samples[i]=samples[i-1];samples[1]=new Vector4(previous.x,previous.y,previous.z,.85f);previous=p;}
            samples[0]=new Vector4(p.x,p.y,p.z,1);Shader.SetGlobalVectorArray("_GardenContactPoints",samples);
        }
        void OnDisable(){Shader.SetGlobalFloat("_GardenContactEnabled",0);}
    }
}
