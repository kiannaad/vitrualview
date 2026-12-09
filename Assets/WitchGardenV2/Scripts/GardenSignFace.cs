using UnityEngine;
namespace WitchGarden.V2
{
    // Font materials draw both sides. A visitor behind the board must not see mirrored lettering.
    public class GardenSignFace : MonoBehaviour
    {
        Renderer label;
        TextMesh text;
        Material material;
        void Awake(){label=GetComponent<Renderer>();text=GetComponent<TextMesh>();material=new Material(label.sharedMaterial);label.sharedMaterial=material;}
        void LateUpdate()
        {
            var g=GardenGame.Instance;
            // Dynamic fonts can replace their atlas after loading additional Chinese glyphs.
            if(material&&text&&text.font)material.mainTexture=text.font.material.mainTexture;
            if(label&&g&&g.Player&&g.Player.View)
                label.enabled=Vector3.Dot(-transform.forward,g.Player.View.transform.position-transform.position)>0;
        }
        void OnDestroy(){if(material)Destroy(material);}
    }
}
