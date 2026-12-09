using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
namespace WitchGarden.V2.Editor
{
    public static class GardenLightingPolish
    {
        public static void Apply(GardenGame game)
        {
            var moon=Object.FindObjectsOfType<Light>().First(l=>l.type==LightType.Directional);
            moon.color=new Color(.72f,.8f,1);moon.intensity=1.05f;moon.transform.rotation=Quaternion.Euler(34,-58,0);moon.shadowStrength=.8f;moon.shadowBias=.025f;moon.shadowNormalBias=.15f;moon.shadowResolution=LightShadowResolution.High;
            RenderSettings.ambientSkyColor=new Color(.13f,.17f,.27f);RenderSettings.ambientEquatorColor=new Color(.085f,.10f,.17f);RenderSettings.ambientGroundColor=new Color(.035f,.045f,.07f);
            RenderSettings.fogColor=new Color(.045f,.055f,.105f);RenderSettings.fogDensity=.007f;
            if(RenderSettings.skybox.HasProperty("_StarIntensity"))RenderSettings.skybox.SetFloat("_StarIntensity",1.25f);
            foreach(var light in Object.FindObjectsOfType<Light>().Where(l=>l.type==LightType.Point&&l.transform.position.x<100)){light.renderMode=LightRenderMode.ForceVertex;if(light.name.Contains("Fairy lantern")){light.color=new Color(.8f,.85f,1);light.intensity=.9f;}}
            Fill("Moonlit tree · rose bounce",new Vector3(7.4f,3.8f,2),new Color(1,.54f,.67f),1.65f,10);
            Fill("Moonlit tree · cool separation",new Vector3(11,5,-2),new Color(.5f,.64f,1),.9f,9);
            Fill("Conservatory · warm welcome",new Vector3(-9,2.7f,1.5f),new Color(1,.77f,.5f),1.25f,5.5f);
            Fill("Landing · quiet blue fill",new Vector3(-9,2,5),new Color(.55f,.68f,1),.55f,5);
            foreach(var mat in Object.FindObjectsOfType<Renderer>(true).SelectMany(r=>r.sharedMaterials).Where(m=>m).Distinct())
            {
                if(mat.shader.name=="WitchGarden/V2/Glass")
                {Color c=mat.color;c.a=Mathf.Min(c.a,.085f);c.r*=.88f;c.g*=.92f;mat.color=c;mat.SetFloat("_Glow",.025f);EditorUtility.SetDirty(mat);continue;}
                if(!mat.shader.name.StartsWith("WitchGarden/V2/Toon"))continue;
                string n=mat.name.ToLowerInvariant();mat.SetFloat("_Softness",.10f);mat.SetFloat("_Roughness",.8f);mat.SetFloat("_Variation",.04f);mat.SetColor("_ShadeColor",new Color(.18f,.19f,.29f));
                if(n.Contains("sakura"))
                {mat.SetFloat("_Surface",3);mat.SetFloat("_Softness",.25f);mat.SetFloat("_Translucency",.7f);mat.SetColor("_EmissionColor",new Color(.05f,.012f,.022f));mat.SetColor("_RimColor",new Color(.35f,.22f,.32f));}
                else if(n.Contains("meadow")||n.Contains("fern")||n.Contains("green")||n.Contains("stem"))
                {mat.SetFloat("_Surface",4);mat.SetFloat("_VertexColorStrength",.78f);mat.SetFloat("_Metallic",0);mat.SetFloat("_Translucency",.22f);mat.SetColor("_RimColor",new Color(.13f,.24f,.23f));}
                else if(n.Contains("bark")||n.Contains("wood"))
                {mat.SetFloat("_Surface",2);mat.SetFloat("_Variation",.12f);mat.SetFloat("_Metallic",.08f);mat.SetFloat("_Roughness",.85f);Color c=mat.color;mat.color=Color.Lerp(c,new Color(.28f,.20f,.25f),.18f);}
                else if(n.Contains("ivory")||n.Contains("limestone")||n.Contains("stone")||n.Contains("terrace"))
                {mat.SetFloat("_Surface",1);mat.SetFloat("_Variation",.16f);mat.SetFloat("_Metallic",0);mat.SetFloat("_Roughness",1);}
                else if(mat.GetFloat("_Metallic")>.3f){mat.SetFloat("_Roughness",.3f);mat.SetFloat("_Variation",.025f);}
                EditorUtility.SetDirty(mat);
            }
            var post=game.Player.View.GetComponent<GardenBloom>();post.Strength=.19f;post.Threshold=1.15f;post.Exposure=1.08f;post.Saturation=.96f;game.Player.View.allowHDR=true;
            QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowResolution=ShadowResolution.High;QualitySettings.shadowCascades=4;QualitySettings.shadowDistance=48;QualitySettings.antiAliasing=4;
        }
        static void Fill(string name,Vector3 position,Color color,float intensity,float range)
        {
            var light=new GameObject(name).AddComponent<Light>();light.transform.position=position;light.type=LightType.Point;light.color=color;light.intensity=intensity;light.range=range;light.renderMode=LightRenderMode.ForceVertex;light.shadows=LightShadows.None;
        }
    }
}
