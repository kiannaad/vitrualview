using UnityEngine;

namespace WitchGarden.V1
{
    public class GardenVisual : MonoBehaviour
    {
        public bool TouchFlower,Float;
        public float BobHeight=.1f,BobSpeed=1.2f;
        public float Glow,DesiredGlow;
        public Color MagicColor=new Color(.4f,.55f,1);
        public bool Growing;
        public float Growth=1;
        public Renderer[] Renderers;
        Vector3 origin,scale;
        float spring,velocity,phase;
        bool wasNear;
        Color[] baseEmission;
        float[] emissionWeights;
        MaterialPropertyBlock block;
        void Awake()
        {
            origin=transform.localPosition;scale=transform.localScale;phase=transform.position.x*.8f+transform.position.z;
            if(Renderers==null || Renderers.Length==0)Renderers=GetComponentsInChildren<Renderer>();
            block=new MaterialPropertyBlock();baseEmission=new Color[Renderers.Length];emissionWeights=new float[Renderers.Length];
            if(Growth<1)transform.localScale=scale*Growth;
            for(int i=0;i<Renderers.Length;i++)
            {
                var m=Renderers[i].sharedMaterial;if(!m)continue;
                if(m.HasProperty("_EmissionColor"))baseEmission[i]=m.GetColor("_EmissionColor");
                string n=m.name.ToLowerInvariant();emissionWeights[i]=n.Contains("petal")||n.Contains("lily")||n.Contains("rim")||n.Contains("pollen")||n.Contains("luminous")||n.Contains("starlight")?1:.06f;
            }
        }
        public void Poke(){velocity+=4.5f;}
        public void Awaken(){Growing=true;DesiredGlow=.42f;Poke();}
        void Update()
        {
            float dt=Time.deltaTime;
            if(TouchFlower && GardenGame.Instance && GardenGame.Instance.Player)
            {
                Vector3 d=GardenGame.Instance.Player.transform.position-transform.position;d.y=0;bool near=d.sqrMagnitude<.75f;
                if(near&&!wasNear)Poke();wasNear=near;
            }
            velocity+=(-24*spring-6*velocity)*dt;spring=Mathf.Clamp(spring+velocity*dt,-1,1);
            Glow=Mathf.Lerp(Glow,DesiredGlow,dt*3);
            if(Growing){Growth=Mathf.MoveTowards(Growth,1,dt*.5f);transform.localScale=scale*Growth;}
            if(Float)transform.localPosition=origin+Vector3.up*(Mathf.Sin(Time.time*BobSpeed+phase)*BobHeight);
            for(int i=0;i<Renderers.Length;i++)
            {
                if(!Renderers[i])continue;Renderers[i].GetPropertyBlock(block);block.SetFloat("_Touch",spring);
                block.SetColor("_EmissionColor",baseEmission[i]+MagicColor*Glow*emissionWeights[i]*(.85f+.15f*Mathf.Sin(Time.time*2+phase)));
                Renderers[i].SetPropertyBlock(block);
            }
        }
    }
}
