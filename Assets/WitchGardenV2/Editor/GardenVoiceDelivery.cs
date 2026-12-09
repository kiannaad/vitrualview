using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace WitchGarden.V2.Editor
{
    public static class GardenVoiceDelivery
    {
        [Serializable]class Dialogue{public string voice;public GardenGuide.Line[] lines;}
        public static void ApplyAndBuild()
        {
            AssetDatabase.Refresh();
            EditorSceneManager.OpenScene(GardenSceneBuilder.ScenePath);
            var guide=UnityEngine.Object.FindObjectOfType<GardenGuide>();
            var data=JsonUtility.FromJson<Dialogue>(File.ReadAllText("Assets/WitchGardenV2/Audio/dialogue.json"));
            if(data.lines.Length<17||!data.voice.Contains("大肥鱼")||!Array.Exists(data.lines,l=>l.key=="sakura_05"))throw new Exception("Incomplete voice replacement");
            foreach(var line in data.lines){line.clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/WitchGardenV2/Audio/"+line.key+".wav");if(!line.clip||line.clip.length<1)throw new Exception("Invalid clip "+line.key);}
            guide.Lines=data.lines;guide.Voice.pitch=1;EditorUtility.SetDirty(guide);EditorUtility.SetDirty(guide.Voice);EditorSceneManager.SaveOpenScenes();
            string folder="Builds/StardewGardenV2-DafeiyuVoice";Directory.CreateDirectory(folder);
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{GardenSceneBuilder.ScenePath},locationPathName=folder+"/StardewGarden.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
            File.WriteAllText("UserSettings/GardenV2Work/dafeiyu-voice-build.txt",report.summary.result+" errors="+report.summary.totalErrors+" warnings="+report.summary.totalWarnings);
            if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Voice build failed");
        }
    }
}
