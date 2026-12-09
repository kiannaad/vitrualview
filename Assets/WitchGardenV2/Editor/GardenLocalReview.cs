using System;
using System.IO;
using UnityEditor;
using UnityEngine;
namespace WitchGarden.V2.Editor
{
    // Local opt-in review commands. No network listener and no actions without a request file.
    [InitializeOnLoad]public static class GardenLocalReview
    {
        const string Folder="UserSettings/GardenV2Work";
        static GardenLocalReview(){EditorApplication.update+=Tick;}
        public static void BuildSceneAndPlayer()
        {
            GardenSceneBuilder.Build();GardenBuildDelivery.Validate();GardenBuildDelivery.QueueBuild();
        }
        public static void ExportPolishPackage()
        {
            AssetDatabase.ExportPackage(new[]{"Assets/WitchGardenV2","Assets/WitchGardenV1/Prefabs","Assets/WitchGardenV1/Generated/Models","Assets/WitchGarden/Fonts/simhei.ttf"},"Builds/StardewGardenV2-ScenePolish.unitypackage",ExportPackageOptions.Recurse|ExportPackageOptions.IncludeDependencies);
        }
        public static void ExportLightingPackage()
        {
            AssetDatabase.ExportPackage(new[]{"Assets/WitchGardenV2","Assets/WitchGardenV1/Prefabs","Assets/WitchGardenV1/Generated/Models","Assets/WitchGarden/Fonts/simhei.ttf"},"Builds/StardewGardenV2-Lighting.unitypackage",ExportPackageOptions.Recurse|ExportPackageOptions.IncludeDependencies);
        }
        static void Tick()
        {
            if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            if(EditorApplication.isPlaying&&SessionState.GetBool("GardenInteractionTest",false))
            {
                SessionState.SetBool("GardenInteractionTest",false);
                var runner=new GameObject("Interaction slice review").AddComponent<GardenInteractionReview>();runner.Full=SessionState.GetBool("GardenInteractionFull",false);SessionState.SetBool("GardenInteractionFull",false);
            }
            string path=Folder+"/review-request.txt";if(!File.Exists(path))return;
            string command=File.ReadAllText(path).Trim();if(command=="motion"&&EditorApplication.isPlayingOrWillChangePlaymode){EditorApplication.isPlaying=false;return;}File.Delete(path);
            try
            {
                if(command=="scene"){GardenSceneBuilder.Build();GardenBuildDelivery.Validate();}
                else if(command=="play"){EditorApplication.isPlaying=true;}
                else if(command=="stop"){EditorApplication.isPlaying=false;}
                else if(command=="build"){GardenBuildDelivery.QueueBuild();}
                else if(command=="motion"){LumiRigBuilder.Apply();GardenBuildDelivery.QueueBuild();}
                else if(command=="interaction-test"){GardenInteractionUpgrade.Apply();SessionState.SetBool("GardenInteractionTest",true);EditorApplication.isPlaying=true;}
                else if(command=="interaction-full"){GardenInteractionUpgrade.Apply();SessionState.SetBool("GardenInteractionFull",true);SessionState.SetBool("GardenInteractionTest",true);EditorApplication.isPlaying=true;}
                else if(command=="interaction-setup"){GardenInteractionUpgrade.Apply();}
                else if(command=="interaction-build"){GardenInteractionUpgrade.Build();}
                else if(command=="refresh"){AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);}
                File.WriteAllText(Folder+"/review-result.txt",command+" OK "+DateTime.UtcNow.ToString("O"));
            }
            catch(Exception e){File.WriteAllText(Folder+"/review-result.txt",e.ToString());Debug.LogException(e);}
        }
    }
}
