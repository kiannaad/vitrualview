using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace WitchGarden.V2.Editor {
 public static class LumiQuickReplace {
  [Serializable]class Data{public Item[] materials;}[Serializable]class Item{public string name;public float[] color;public int texture;}
  public static void Run(){
   const string root="Assets/WitchGardenV2/LumiReplacement";
   EditorSceneManager.OpenScene(GardenSceneBuilder.ScenePath);
   string backup="UserSettings/GardenV2Work/before-lumi-scene.unity";if(!File.Exists(backup))File.Copy(GardenSceneBuilder.ScenePath,backup);
   var model=AssetDatabase.LoadAssetAtPath<GameObject>(root+"/Lumi.obj");if(!model)throw new Exception("OBJ import failed");
   var guide=UnityEngine.Object.FindObjectOfType<GardenGuide>();if(!guide)throw new Exception("Guide missing");
   var previous=guide.transform.Find("Lumi replacement · static floating");if(previous)UnityEngine.Object.DestroyImmediate(previous.gameObject);
   var visual=(GameObject)PrefabUtility.InstantiatePrefab(model);visual.name="Lumi replacement · static floating";visual.transform.SetParent(guide.transform,false);visual.transform.localScale=Vector3.one/guide.transform.lossyScale.x;
   var data=JsonUtility.FromJson<Data>(File.ReadAllText(root+"/materials.json"));
   foreach(var renderer in visual.GetComponentsInChildren<Renderer>()){
    var mats=renderer.sharedMaterials;
    for(int i=0;i<mats.Length;i++){
     string label=mats[i]?mats[i].name:"";int id;if(!int.TryParse(label.Replace("LumiMat",""),out id)||id>=data.materials.Length)continue;
     var item=data.materials[id];var mat=AssetDatabase.LoadAssetAtPath<Material>(root+"/LumiMat"+id+".mat");bool create=!mat;if(create)mat=new Material(Shader.Find("Unlit/Transparent Cutout"));mat.shader=Shader.Find(item.name.Contains("eye+")?"Unlit/Transparent":"Unlit/Transparent Cutout");mat.SetFloat("_Cutoff",.2f);mat.name="Lumi "+item.name;
     if(item.texture>=0){string[] files=Directory.GetFiles(root,"Tex"+item.texture+".*");foreach(var file in files)if(!file.EndsWith(".meta")){mat.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(file.Replace('\\','/'));break;}}
     if(create)AssetDatabase.CreateAsset(mat,root+"/LumiMat"+id+".mat");else EditorUtility.SetDirty(mat);mats[i]=mat;
    }
    renderer.sharedMaterials=mats;
   }
   foreach(var renderer in guide.GetComponentsInChildren<Renderer>())if(!renderer.transform.IsChildOf(visual.transform))renderer.enabled=false;
   EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());AssetDatabase.SaveAssets();
   File.WriteAllText("UserSettings/GardenV2Work/lumi-replacement-result.txt","Scene saved; renderers="+visual.GetComponentsInChildren<Renderer>().Length);
   GardenBuildDelivery.QueueBuild();
  }
 }
}
