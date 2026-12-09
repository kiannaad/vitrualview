using System.Collections;
using System.IO;
using UnityEngine;
namespace WitchGarden.V2
{
    // Explicit acceptance flag isolates UI automation from the visitor's personal wish.
    public class GardenWishInputReview : MonoBehaviour
    {
        GardenWishTree wishes;bool written;
        IEnumerator Start(){yield return new WaitForSeconds(1);var g=GardenGame.Instance;g.SetLocation(true);g.Player.Teleport(new Vector3(10.6f,.2f,3.7f),180);wishes=FindObjectOfType<GardenWishTree>();g.Player.AimAt(wishes.Table.position);g.Companion.SnapToVisitor();wishes.Open();}
        void Update(){if(!written&&wishes&&wishes.HasWish&&!GardenGame.Instance.Player.GetComponent<GardenInteractionMode>().Active){written=true;File.WriteAllText("D:/大肥鱼/Media/三岛交互重设计/ui-wish-result.json","{\"saved\":true,\"characters\":"+new System.Globalization.StringInfo(wishes.saved.text).LengthInTextElements+"}");}}
    }
}
