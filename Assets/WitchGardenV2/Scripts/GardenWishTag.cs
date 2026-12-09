using UnityEngine;
namespace WitchGarden.V2
{
    public class GardenWishTag : MonoBehaviour
    {
        [TextArea] public string Message;
        public bool Personal;
        public Vector3 RestEuler;
        public Color Tint=new Color(.96f,.78f,.81f);
        void Start(){RestEuler=transform.localEulerAngles;if(!Personal){var b=new MaterialPropertyBlock();b.SetColor("_Color",Tint);GetComponent<Renderer>().SetPropertyBlock(b);}}
        void Update(){transform.localRotation=Quaternion.Euler(RestEuler+new Vector3(Mathf.Sin(Time.time*1.3f+transform.position.x)*4,0,Mathf.Sin(Time.time*.9f+transform.position.z)*5));}
    }
}
