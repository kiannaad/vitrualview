using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace WitchGarden.V1.Editor
{
    public static class GardenBuildDelivery
    {
        [Serializable]class DeliveryReport{public bool success;public string result,path,utc;public int errors,warnings;public double seconds;public ulong bytes;}
        [MenuItem("Witch Garden/V1/4 - Build Windows Player")]
        public static void QueueBuild()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Exit Play mode first.");
            BuildWindows();
        }
        static void BuildWindows()
        {
            string folder=Path.GetFullPath("Builds/StardewGardenV1");Directory.CreateDirectory(folder);
            string output=folder+"/StardewGarden.exe";
            try
            {
                if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,BuildTarget.StandaloneWindows64))throw new InvalidOperationException("Windows build support module is unavailable.");
                if(EditorSceneManager.GetActiveScene().isDirty)EditorSceneManager.SaveOpenScenes();
                PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone,ScriptingImplementation.Mono2x);
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{GardenSceneBuilder.ScenePath},locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
                var s=report.summary;
                var record=new DeliveryReport{success=s.result==BuildResult.Succeeded,result=s.result.ToString(),path=output,utc=DateTime.UtcNow.ToString("O"),errors=s.totalErrors,warnings=s.totalWarnings,seconds=s.totalTime.TotalSeconds,bytes=s.totalSize};
                File.WriteAllText("UserSettings/GardenWork/windows-build-report.json",JsonUtility.ToJson(record,true));
                Debug.Log("GARDEN_V1_BUILD_FINISHED "+record.result);
            }
            catch(Exception e)
            {
                File.WriteAllText("UserSettings/GardenWork/windows-build-report.json",JsonUtility.ToJson(new DeliveryReport{success=false,result=e.ToString(),path=output,utc=DateTime.UtcNow.ToString("O"),errors=1},true));throw;
            }
        }
        [MenuItem("Witch Garden/V1/Validate Scene Assets")]
        public static void Validate()
        {
            var g=UnityEngine.Object.FindObjectOfType<GardenGame>();
            if(!g)throw new InvalidOperationException("Open StardewGardenV1 scene.");
            var missing=UnityEngine.Object.FindObjectsOfType<Renderer>(true).Where(r=>r.sharedMaterials.Any(m=>!m||!m.shader||m.shader.name=="Hidden/InternalErrorShader")).Select(r=>r.name).ToArray();
            var prefabs=Directory.GetFiles("Assets/WitchGardenV1/Prefabs","*.prefab");
            if(prefabs.Length!=14||missing.Length!=0||g.Mirror.MovingParts.Length!=3)throw new InvalidOperationException("Scene asset validation failed.");
            if(!g.Player||!g.Player.RightHand||!g.Player.LeftHand||!g.Player.View)throw new InvalidOperationException("Missing capsule camera or hands.");
            Debug.Log("GARDEN_V1_STATIC_VALIDATION_OK prefabs=14 materials=0_missing pivots=3");
        }
    }
}
