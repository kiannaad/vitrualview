using UnityEngine;

namespace WitchGarden.V2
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
        float nextContact;
        public float ProximityGlow {get;private set;}
        public float SpringValue=>spring;
        public int ContactCount {get;private set;}
        Vector3 contactBend,contactVelocity;
        public Vector3 ContactBend=>contactBend;
        Vector4 touchDirection=new Vector4(1,0,.3f,0);
        Color[] baseEmission;
        Color[] flowerHue;
        float[] emissionWeights;
        MaterialPropertyBlock block;
        void Awake()
        {
            // Every waterable flower needs visible growth, including decorative flowers added by upgrades.
            if(TouchFlower)Growth=Mathf.Min(Growth,.65f);
            origin=transform.localPosition;scale=transform.localScale;phase=transform.position.x*.8f+transform.position.z;
            if(Renderers==null || Renderers.Length==0)Renderers=GetComponentsInChildren<Renderer>();
            block=new MaterialPropertyBlock();baseEmission=new Color[Renderers.Length];flowerHue=new Color[Renderers.Length];emissionWeights=new float[Renderers.Length];
            if(Growth<1)transform.localScale=scale*Growth;
            for(int i=0;i<Renderers.Length;i++)
            {
                var m=Renderers[i].sharedMaterial;if(!m)continue;
                if(m.HasProperty("_EmissionColor"))baseEmission[i]=m.GetColor("_EmissionColor");
                string n=m.name.ToLowerInvariant();emissionWeights[i]=n.Contains("petal")||n.Contains("lily")||n.Contains("rim")||n.Contains("pollen")||n.Contains("luminous")||n.Contains("starlight")?1:.06f;
                Color c=m.HasProperty("_Color")?m.color:MagicColor;float brightness=Mathf.Max(c.r,Mathf.Max(c.g,c.b));
                flowerHue[i]=TouchFlower?Color.Lerp(brightness>.01f?c/brightness:MagicColor,Color.white,.12f):MagicColor;
            }
        }
        public void Poke(){velocity=Mathf.Min(velocity+7.5f,10);} 
        public void Contact(GardenMotor visitor)
        {
            if(Time.time<nextContact)return;nextContact=Time.time+.55f;ContactCount++;
            Vector3 direction=transform.position-visitor.transform.position;direction.y=0;
            if(direction.sqrMagnitude>.0001f)direction.Normalize();else direction=Vector3.right;
            touchDirection=new Vector4(direction.x,0,direction.z,0);Poke();
        }
        void OnTriggerEnter(Collider other){var visitor=other.GetComponentInParent<GardenMotor>();if(visitor&&TouchFlower)Contact(visitor);}
        void OnTriggerStay(Collider other){var visitor=other.GetComponentInParent<GardenMotor>();if(visitor&&TouchFlower)Contact(visitor);}
        public void Awaken(){Growing=true;DesiredGlow=.42f;Poke();}
        void Update()
        {
            float dt=Mathf.Min(Time.deltaTime,.04f);
            Vector3 desiredContact=Vector3.zero;
            if(TouchFlower && GardenGame.Instance && GardenGame.Instance.Player)
            {
                Vector3 d=GardenGame.Instance.Player.transform.position-transform.position;d.y=0;
                float contact=Mathf.SmoothStep(0,1,Mathf.Clamp01(1-d.magnitude/.95f));
                if(Mathf.Abs(GardenGame.Instance.Player.transform.position.y-transform.position.y)<1.5f&&d.sqrMagnitude>.0001f)desiredContact=-d.normalized*(contact*.34f);
                float near=Mathf.Clamp01(1-d.magnitude/2.4f);ProximityGlow=Mathf.Lerp(ProximityGlow,near,Time.deltaTime*5);
            }
            contactBend=Vector3.SmoothDamp(contactBend,desiredContact,ref contactVelocity,desiredContact.sqrMagnitude>.001f?.11f:.32f,3,dt);
            velocity+=(-22*spring-4.5f*velocity)*dt;spring=Mathf.Clamp(spring+velocity*dt,-1,1);
            Glow=Mathf.Lerp(Glow,DesiredGlow,dt*3);
            if(Growing){Growth=Mathf.MoveTowards(Growth,1,dt*.22f);transform.localScale=scale*Growth;}
            if(Float)transform.localPosition=origin+Vector3.up*(Mathf.Sin(Time.time*BobSpeed+phase)*BobHeight);
            for(int i=0;i<Renderers.Length;i++)
            {
                if(!Renderers[i])continue;Renderers[i].GetPropertyBlock(block);block.SetFloat("_Touch",spring);block.SetVector("_TouchDirection",touchDirection);
                block.SetVector("_ContactBend",new Vector4(contactBend.x,contactBend.y,contactBend.z,0));block.SetFloat("_Proximity",ProximityGlow);
                block.SetColor("_EmissionColor",baseEmission[i]+flowerHue[i]*(Glow+ProximityGlow*2.4f)*emissionWeights[i]*(.88f+.12f*Mathf.Sin(Time.time*2+phase)));
                Renderers[i].SetPropertyBlock(block);
            }
        }
    }
}
