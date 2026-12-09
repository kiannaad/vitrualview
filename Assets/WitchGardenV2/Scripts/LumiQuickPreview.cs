using System;
using System.Collections;
using UnityEngine;
namespace WitchGarden.V2 {
 public class LumiQuickPreview:MonoBehaviour {
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Boot(){if(Array.IndexOf(Environment.GetCommandLineArgs(),"-lumiPreview")>=0)new GameObject("Lumi preview").AddComponent<LumiQuickPreview>();}
 IEnumerator Start(){yield return new WaitForSeconds(1);var g=GardenGame.Instance;g.Player.InputEnabled=false;g.Player.SetPaused(false);g.Companion.enabled=false;var v=g.Companion.transform.Find("Lumi replacement · static floating");if(!v){Debug.LogError("LUMI_REPLACEMENT_MISSING");Application.Quit(1);yield break;}g.Player.View.transform.position=v.position+new Vector3(0,.5f,-1.65f);g.Player.View.transform.LookAt(v.position+Vector3.up*.45f);yield return new WaitForSeconds(.3f);ScreenCapture.CaptureScreenshot("E:/UnityProgram/VirtualView/UserSettings/GardenV2Work/lumi-preview.png");Debug.Log("LUMI_PREVIEW_OK "+v.GetComponentsInChildren<Renderer>().Length);yield return new WaitForSeconds(.5f);Application.Quit();}
 }
}
