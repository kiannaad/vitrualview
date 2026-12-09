using UnityEngine;
namespace WitchGarden.V2
{
    public class GardenWishGlyph : MonoBehaviour
    {
        TextMesh text;Renderer label;Material material;
        void Awake(){text=GetComponent<TextMesh>();label=GetComponent<Renderer>();material=new Material(label.sharedMaterial);label.sharedMaterial=material;}
        void LateUpdate(){if(material&&text&&text.font)material.mainTexture=text.font.material.mainTexture;}
        void OnDestroy(){if(material)Destroy(material);}
    }
}
