using UnityEngine;
namespace WitchGarden.V2 { public class GardenWindowLifetime : MonoBehaviour { public GameObject Canvas; void OnDestroy(){if(Canvas)Destroy(Canvas);} } }
