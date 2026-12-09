using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace WitchGarden.V2.Editor {
 public static class LumiRigBuilder {
  const string Root="Assets/WitchGardenV2/LumiReplacement";
  public static void BuildAndPlayer(){BuildRig();GardenBuildDelivery.QueueBuild();}
  static Vector3 Vec(BinaryReader b)=>new Vector3(b.ReadSingle(),b.ReadSingle(),b.ReadSingle());
  public static void BuildRig(){
   EditorSceneManager.OpenScene(GardenSceneBuilder.ScenePath);
   Apply();
  }
  public static void Apply(){
   var guide=UnityEngine.Object.FindObjectOfType<GardenGuide>();if(!guide)throw new Exception("Missing guide");
   var old=guide.transform.Find("Lumi animated companion");if(old)UnityEngine.Object.DestroyImmediate(old.gameObject);
   var visual=new GameObject("Lumi animated companion").transform;visual.SetParent(guide.transform,false);visual.localScale=Vector3.one/guide.transform.lossyScale.x;
   var mesh=new Mesh{name="Lumi rigged mesh",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
   using(var b=new BinaryReader(File.OpenRead(Root+"/LumiRig.bytes"),Encoding.UTF8)){
    int count=b.ReadInt32(),indexCount=b.ReadInt32(),subCount=b.ReadInt32();var vertices=new Vector3[count];var normals=new Vector3[count];var uv=new Vector2[count];var weights=new BoneWeight[count];
    for(int i=0;i<count;i++){
     vertices[i]=Vec(b);normals[i]=Vec(b);uv[i]=new Vector2(b.ReadSingle(),b.ReadSingle());
     weights[i]=new BoneWeight{boneIndex0=Mathf.Max(0,b.ReadInt32()),boneIndex1=Mathf.Max(0,b.ReadInt32()),boneIndex2=Mathf.Max(0,b.ReadInt32()),boneIndex3=Mathf.Max(0,b.ReadInt32()),weight0=b.ReadSingle(),weight1=b.ReadSingle(),weight2=b.ReadSingle(),weight3=b.ReadSingle()};
    }
    var indices=new int[indexCount];for(int i=0;i<indexCount;i++)indices[i]=b.ReadInt32();var sizes=new int[subCount];for(int i=0;i<subCount;i++)sizes[i]=b.ReadInt32();
    int boneCount=b.ReadInt32();var bones=new Transform[boneCount];var parents=new int[boneCount];
    for(int i=0;i<boneCount;i++){string name=Encoding.UTF8.GetString(b.ReadBytes(b.ReadInt32()));parents[i]=b.ReadInt32();bones[i]=new GameObject(name).transform;bones[i].SetParent(visual,false);bones[i].localPosition=Vec(b);}
    for(int i=0;i<boneCount;i++)if(parents[i]>=0)bones[i].SetParent(bones[parents[i]],true);
    mesh.vertices=vertices;mesh.normals=normals;mesh.uv=uv;mesh.boneWeights=weights;mesh.bindposes=bones.Select(t=>t.worldToLocalMatrix*visual.localToWorldMatrix).ToArray();mesh.subMeshCount=subCount;
    int start=0;for(int i=0;i<subCount;i++){mesh.SetTriangles(indices.Skip(start).Take(sizes[i]).ToArray(),i);start+=sizes[i];}mesh.RecalculateBounds();
    string path=Root+"/LumiRigged.asset";var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(existing){EditorUtility.CopySerialized(mesh,existing);UnityEngine.Object.DestroyImmediate(mesh);mesh=existing;}else AssetDatabase.CreateAsset(mesh,path);
    var skin=visual.gameObject.AddComponent<SkinnedMeshRenderer>();skin.sharedMesh=mesh;skin.bones=bones;skin.rootBone=visual;skin.quality=SkinQuality.Bone4;skin.updateWhenOffscreen=true;skin.localBounds=new Bounds(new Vector3(0,.45f,0),new Vector3(1.5f,1.7f,1.5f));skin.sharedMaterials=Enumerable.Range(0,subCount).Select(i=>AssetDatabase.LoadAssetAtPath<Material>(Root+"/LumiMat"+i+".mat")).ToArray();
    if(skin.sharedMaterials.Any(m=>!m)||mesh.boneWeights.Any(w=>Mathf.Abs(w.weight0+w.weight1+w.weight2+w.weight3-1)>.01f))throw new Exception("Rig validation failed");
    Debug.Log("LUMI_RIG_VALID bones="+bones.Length+" vertices="+vertices.Length+" materialSlots="+subCount);
   }
   foreach(var renderer in guide.GetComponentsInChildren<Renderer>(true))if(!renderer.transform.IsChildOf(visual))renderer.enabled=false;
   var wingMat=AssetDatabase.LoadAssetAtPath<Material>(Root+"/LumiMat20.mat");wingMat.shader=Shader.Find("WitchGarden/V2/LumiWing");wingMat.SetColor("_Color",new Color(.85f,.8f,1,.9f));EditorUtility.SetDirty(wingMat);
   visual.localRotation=Quaternion.Euler(0,180,0);
   visual.gameObject.AddComponent<LumiFlightMotion>();
   EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());AssetDatabase.SaveAssets();
  }
 }
}
