using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
namespace WitchGarden.V2 {
 public class GardenAudioReview:MonoBehaviour {
  [Serializable]public class Result {public bool pass;public List<string> checks=new List<string>(),errors=new List<string>();}
  Result report=new Result();string folder;GardenGame g;
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Boot(){if(Environment.GetCommandLineArgs().Contains("-gardenAudioReview"))new GameObject("Audio acceptance").AddComponent<GardenAudioReview>();}
  void Check(bool ok,string text){if(ok)report.checks.Add(text);else report.errors.Add(text);Debug.Log("AUDIO_REVIEW "+ok+" "+text);}
  IEnumerator Start(){
   folder=Path.Combine(Application.dataPath,"../../AudioReview");Directory.CreateDirectory(folder);
   yield return new WaitForSeconds(.8f);g=GardenGame.Instance;g.Player.InputEnabled=false;g.Player.SetPaused(false);
   var sound=g.Sounds;
   var samples=new[]{new Vector3(-9,.25f,5.2f),new Vector3(-9,.4f,2),new Vector3(0,-.2f,0),new Vector3(9,-.2f,-9),new Vector3(9,.45f,-18)};
   string[] expected={"Stone","Stone","Wood","Wood","Stone"};
   for(int i=0;i<samples.Length;i++)Check(sound.SurfaceAt(samples[i])==expected[i],"surface "+samples[i]+" -> "+sound.SurfaceAt(samples[i])+" expected "+expected[i]);
   int grass=0,stone=0;var grid=new List<string>();for(float x=5.8f;x<=12.2f;x+=.4f)for(float z=-3.2f;z<=3.2f;z+=.4f){var pos=new Vector3(x,.3f,z);string surface=sound.SurfaceAt(pos);if(surface=="Grass")grass++;if(surface=="Stone")stone++;grid.Add(x.ToString("F1")+","+z.ToString("F1")+":"+surface);}
   File.WriteAllLines(Path.Combine(folder,"tree-surface-grid.txt"),grid);Check(grass>30&&stone>10,"tree island grass="+grass+" stone="+stone);
   for(int s=0;s<3;s++)for(int v=0;v<4;v++){var clip=sound.PreviewStep(s,v);Check(Valid(clip),clip.name+" finite, audible, unclipped");Save(clip,clip.name);}
   for(int k=0;k<11;k++){Check(Valid(sound.PreviewCue(k)),"cue "+k+" finite, audible, unclipped");Save(sound.PreviewCue(k),"Cue-"+k);}
   var flower=FindObjectsOfType<GardenInteractable>().First(x=>x.Action==GardenAction.FlowerTouch);flower.Use(g.Player);Check(sound.LastCue==5,"flower triggers rustle");
   yield return new WaitForSeconds(.3f);
   g.Can.Use(g.Player);Check(sound.LastCue==0,"pickup cue");g.Mirror.Use(g.Player);Check(sound.LastCue==2,"mirror mechanism cue");g.Mirror.Use(g.Player);g.Mirror.Use(g.Player);Check(sound.LastCue==3,"alignment change cue");
   g.Crystal.Use(g.Player);Check(sound.LastCue==8,"tree awakening cue");
   var lantern=FindObjectsOfType<GardenInteractable>().First(x=>x.Action==GardenAction.Lantern);lantern.Use(g.Player);Check(sound.LastCue==6,"lantern click cue");
   g.Flowers.Use(g.Player);yield return new WaitForSeconds(1.9f);Check(g.Watered&&sound.LastCue==3,"watering completion cue");
   g.Telescope.Use(g.Player);Check(g.Completed&&sound.LastCue==4,"final visit completion phrase");g.Player.SetInspect(false);
   float[] output=new float[1024];var source=sound.GetComponents<AudioSource>().Last();bool audible=false,playing=false;
   for(int trial=0;trial<3;trial++){sound.Step(samples[2]);for(float t=0;t<.3f;t+=Time.deltaTime){yield return null;playing|=source.isPlaying;source.GetOutputData(output,0);audible|=output.Any(x=>Mathf.Abs(x)>.000001f);}}
   Check(playing&&audible,"footstep source emits nonzero output playing="+playing+" audible="+audible);
   sound.ToggleMute();Check(sound.GetComponents<AudioSource>().All(x=>x.mute),"mute covers all garden sound sources");sound.ToggleMute();
   report.pass=report.errors.Count==0;File.WriteAllText(Path.Combine(folder,"report.json"),JsonUtility.ToJson(report,true));Application.Quit(report.pass?0:1);
  }
  bool Valid(AudioClip clip){float[] d=new float[clip.samples];clip.GetData(d,0);return d.All(x=>!float.IsNaN(x)&&!float.IsInfinity(x)&&Mathf.Abs(x)<.98f)&&d.Sum(x=>(double)x*x)/d.Length>.000001;}
  void Save(AudioClip clip,string name){float[] d=new float[clip.samples];clip.GetData(d,0);using(var w=new BinaryWriter(File.Create(Path.Combine(folder,name+".wav")))){w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));w.Write(36+d.Length*2);w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));w.Write(16);w.Write((short)1);w.Write((short)1);w.Write(clip.frequency);w.Write(clip.frequency*2);w.Write((short)2);w.Write((short)16);w.Write(System.Text.Encoding.ASCII.GetBytes("data"));w.Write(d.Length*2);foreach(float x in d)w.Write((short)(Mathf.Clamp(x,-1,1)*32767));}}
 }
}
