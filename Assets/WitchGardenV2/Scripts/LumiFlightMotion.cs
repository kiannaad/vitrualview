using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace WitchGarden.V2 {
 // Lightweight reference-inspired hover. Wings are a continuous layer, independent of gestures.
 public class LumiFlightMotion:MonoBehaviour {
  public float WingFrequency=2.7f,WingAmplitude=32;
  public float PreviewTime=-1,PreviewSpeed=-1;
  public float FlapAngle {get;private set;} public float GestureWeight {get;private set;}
  Dictionary<string,Transform> bones;Dictionary<Transform,Quaternion> rest;GardenGuide guide;
  Vector3 lastPosition;float speed;
  void Awake(){bones=GetComponentsInChildren<Transform>().GroupBy(t=>t.name).ToDictionary(g=>g.Key,g=>g.First());rest=bones.Values.ToDictionary(t=>t,t=>t.localRotation);guide=GetComponentInParent<GardenGuide>();lastPosition=transform.position;}
  Transform Bone(string n)=>bones.TryGetValue(n,out var t)?t:null;
  void Rotate(string n,Vector3 angles){var t=Bone(n);if(t)t.localRotation=rest[t]*Quaternion.Euler(angles);}
  void LateUpdate(){
   if(GardenGame.Instance&&GardenGame.Instance.Player.Paused)return;
   float t=PreviewTime>=0?PreviewTime:Time.time;float dt=Mathf.Max(.001f,Time.deltaTime);
   speed=Mathf.Lerp(speed,PreviewSpeed>=0?PreviewSpeed:(transform.position-lastPosition).magnitude/dt,dt*4);lastPosition=transform.position;
   foreach(var entry in rest)if(entry.Key!=transform)entry.Key.localRotation=entry.Value;
   float flying=Mathf.Clamp01((speed-.25f)/2.5f);
   float phase=t*2*Mathf.PI*WingFrequency;
   FlapAngle=Mathf.Sin(phase)*WingAmplitude;
   // Both sides mirror. Upper/lower lobes keep moving even during talking/turning.
   foreach(int side in new[]{-1,1}){
    string s=side>0?"左":"右";
    Rotate(s+"翅膀亲",new Vector3(0,side*(FlapAngle-8),side*(3+Mathf.Sin(phase)*6)));
    Rotate(s+"上翅膀1",new Vector3(0,side*Mathf.Sin(phase-.2f)*7,side*Mathf.Cos(phase)*4));
    Rotate(s+"下翅膀1",new Vector3(0,side*Mathf.Sin(phase-.5f)*12,side*Mathf.Cos(phase-.4f)*5));
    foreach(string suffix in new[]{"","D"}){
     Rotate(s+"足"+suffix,new Vector3(8+flying*9+Mathf.Sin(t*1.7f+side)*3,0,side*2));
     Rotate(s+"ひざ"+suffix,new Vector3(-17-flying*10+Mathf.Sin(t*1.7f+side+.5f)*4,0,0));
     Rotate(s+"足首"+suffix,new Vector3(9+Mathf.Sin(t*1.7f+side)*3,0,0));
    }
   }
   Rotate("上半身",new Vector3(-flying*7+Mathf.Sin(t*1.8f)*1.3f,Mathf.Sin(t*.7f)*2,Mathf.Sin(t*1.1f)*1.8f));
   Rotate("頭",new Vector3(Mathf.Sin(t*.9f)*2,Mathf.Sin(t*.6f)*3,Mathf.Sin(t*.8f)*2));
   float cycle=t%12;GestureWeight=Mathf.SmoothStep(0,1,Mathf.Clamp01((cycle-7.5f)/.9f))*Mathf.SmoothStep(0,1,Mathf.Clamp01((11-cycle)/1.2f));
   float chest=transform.InverseTransformPoint(Bone("首").position).y;
   float breath=Mathf.Sin(t*1.8f)*.004f;
   for(int side=-1;side<=1;side+=2){
    float open=side<0?GestureWeight:GestureWeight*.2f;
    Vector3 clasp=new Vector3(side*.023f,chest-.055f+breath,.095f);
    Vector3 presentation=new Vector3(side*.145f,chest-.105f+breath,.09f);
    Vector3 target=Vector3.Lerp(clasp,presentation,open);target.z-=flying*.015f;
    SolveArm(side,transform.TransformPoint(target));
   }
  }
  void SolveArm(int side,Vector3 target){
   string s=side>0?"左":"右";var upper=Bone(s+"腕");var lower=Bone(s+"ひじ");var hand=Bone(s+"手首");if(!upper||!lower||!hand)return;
   Vector3 start=upper.position,dir=target-start;float a=Vector3.Distance(start,lower.position),b=Vector3.Distance(lower.position,hand.position),d=Mathf.Clamp(dir.magnitude,.005f,(a+b)*.98f);dir.Normalize();target=start+dir*d;
   Vector3 pole=transform.TransformDirection(new Vector3(side,-.65f,.05f));pole=(pole-dir*Vector3.Dot(pole,dir)).normalized;
   float along=(a*a+d*d-b*b)/(2*d);Vector3 elbow=start+dir*along+pole*Mathf.Sqrt(Mathf.Max(0,a*a-along*along));
   upper.rotation=Quaternion.FromToRotation(lower.position-start,elbow-start)*upper.rotation;
   lower.rotation=Quaternion.FromToRotation(hand.position-lower.position,target-lower.position)*lower.rotation;
  }
 }
}
