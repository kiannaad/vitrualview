using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace WitchGarden.V2 {
 public class LumiMotionReview:MonoBehaviour {
  [Serializable]class Report{public bool pass;public List<string> checks=new List<string>(),errors=new List<string>();}
  Report report=new Report();const string Folder="D:/大肥鱼/Media/LumiMotion";
  void Check(bool ok,string s){(ok?report.checks:report.errors).Add(s);Debug.Log("LUMI_MOTION "+ok+" "+s);}
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Boot(){if(Environment.GetCommandLineArgs().Contains("-lumiMotionReview"))new GameObject("Lumi motion review").AddComponent<LumiMotionReview>();}
  IEnumerator Start(){
   Directory.CreateDirectory(Folder);yield return new WaitForSeconds(1.1f);var g=GardenGame.Instance;g.Player.InputEnabled=false;g.Player.SetPaused(false);g.Companion.enabled=false;foreach(var hand in g.Player.RightHand.GetComponentsInChildren<Renderer>())hand.enabled=false;var m=g.Companion.GetComponentInChildren<LumiFlightMotion>();
   Check(m!=null,"motion component");if(!m){Finish();yield break;}var skin=m.GetComponent<SkinnedMeshRenderer>();Check(skin&&skin.bones.Length==473,"473 bone skin restored");Check(g.Companion.Voice&&g.Companion.Voice.isPlaying,"guide voice retained");
   foreach(var r in g.Companion.GetComponentsInChildren<Renderer>())if(r!=skin)Check(!r.enabled,"old visual hidden: "+r.name);
   var mesh=new Mesh();var wingIndices=skin.sharedMesh.GetTriangles(20).Distinct().ToArray();
   foreach(float speed in new[]{0f,3f}){
    m.PreviewSpeed=speed;m.PreviewTime=.07f;yield return null;yield return new WaitForEndOfFrame();skin.BakeMesh(mesh);var a=mesh.vertices;m.PreviewTime=.23f;yield return null;yield return new WaitForEndOfFrame();skin.BakeMesh(mesh);var b=mesh.vertices;
    float delta=wingIndices.Max(i=>Vector3.Distance(a[i],b[i]));Check(delta>.025f,"wing mesh moves speed="+speed+" delta="+delta);
   }
   m.PreviewSpeed=0;var camera=g.Player.View;camera.fieldOfView=38;
   var rt=new RenderTexture(640,720,24);rt.Create();var image=new Texture2D(640,720,TextureFormat.RGB24,false);
   var prev=camera.targetTexture;var active=RenderTexture.active;
   for(int i=0;i<144;i++){
    m.PreviewTime=i/12f;m.PreviewSpeed=i<96?0:3;
    camera.fieldOfView=38;float angle=i<120?0:55;Vector3 eye=Quaternion.Euler(0,angle,0)*new Vector3(0,.48f,1.4f);camera.transform.position=m.transform.TransformPoint(eye);camera.transform.LookAt(m.transform.TransformPoint(new Vector3(0,.48f,0)));
    yield return null;yield return new WaitForEndOfFrame();camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,640,720),0,0);image.Apply();File.WriteAllBytes(Folder+"/frame-"+i.ToString("D3")+".png",image.EncodeToPNG());
    if(i==0||i==108||i==135){skin.BakeMesh(mesh);Check(mesh.vertices.All(v=>!float.IsNaN(v.x)&&!float.IsInfinity(v.x)&&v.magnitude<3),"bounded mesh pose "+i);}
   }
   camera.targetTexture=prev;RenderTexture.active=active;Destroy(image);Destroy(rt);Destroy(mesh);Finish();
  }
  void Finish(){report.pass=report.errors.Count==0;File.WriteAllText(Folder+"/motion-report.json",JsonUtility.ToJson(report,true));Application.Quit(report.pass?0:1);}
 }
}
