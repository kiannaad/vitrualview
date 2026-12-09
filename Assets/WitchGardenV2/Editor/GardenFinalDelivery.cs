using UnityEditor;
using UnityEditor.SceneManagement;
namespace WitchGarden.V2.Editor
{
    public static class GardenFinalDelivery
    {
        public static void Build(){EditorSceneManager.OpenScene(GardenSceneBuilder.ScenePath);GardenInteractionUpgrade.Build();}
    }
}
