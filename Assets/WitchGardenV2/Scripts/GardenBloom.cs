using UnityEngine;

namespace WitchGarden.V2
{
    [RequireComponent(typeof(Camera))]
    public class GardenBloom : MonoBehaviour
    {
        public Shader BloomShader;
        [Range(0,1)]public float Strength=.26f;
        public float Threshold=1.15f,Exposure=1.08f,Saturation=.94f;
        Material material;
        void OnRenderImage(RenderTexture source,RenderTexture destination)
        {
            if(!BloomShader || !BloomShader.isSupported){Graphics.Blit(source,destination);return;}
            if(!material)material=new Material(BloomShader){hideFlags=HideFlags.HideAndDontSave};
            var a=RenderTexture.GetTemporary(Mathf.Max(1,source.width/4),Mathf.Max(1,source.height/4),0,RenderTextureFormat.DefaultHDR);
            var b=RenderTexture.GetTemporary(a.width,a.height,0,RenderTextureFormat.DefaultHDR);
            material.SetFloat("_Threshold",Threshold);material.SetFloat("_Exposure",Exposure);material.SetFloat("_Saturation",Saturation);Graphics.Blit(source,a,material,0);
            for(int i=0;i<2;i++){material.SetVector("_Direction",new Vector4(1,0,0,0));Graphics.Blit(a,b,material,1);material.SetVector("_Direction",new Vector4(0,1,0,0));Graphics.Blit(b,a,material,1);}
            material.SetTexture("_BloomTex",a);material.SetFloat("_Strength",Strength);Graphics.Blit(source,destination,material,2);
            RenderTexture.ReleaseTemporary(a);RenderTexture.ReleaseTemporary(b);
        }
        void OnDisable(){if(material)Destroy(material);}
    }
}
