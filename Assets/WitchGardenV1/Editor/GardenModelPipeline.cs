using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace WitchGarden.V1.Editor
{
    public class GardenModelPipeline : AssetPostprocessor
    {
        public const string Root = "Assets/WitchGardenV1";
        [Serializable] public class Palette { public Entry[] materials; }
        [Serializable] public class Entry { public string name; public float[] color; public float metallic, roughness, emission, transmission; }
        public static string MaterialPath(string name) => Root + "/Materials/" + Regex.Replace(name, "[^a-zA-Z0-9_-]", "_") + ".mat";

        void OnPreprocessModel()
        {
            if (!assetPath.StartsWith(Root + "/Models/")) return;
            var importer = (ModelImporter)assetImporter;
            importer.importAnimation = false;
            importer.importBlendShapes = false;
            importer.bakeAxisConversion = true;
            importer.isReadable = true;
            importer.addCollider = false;
            importer.importCameras = importer.importLights = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            importer.meshCompression = ModelImporterMeshCompression.Off;
        }
        Material OnAssignMaterialModel(Material material, Renderer renderer)
        {
            if (!assetPath.StartsWith(Root + "/Models/")) return null;
            return AssetDatabase.LoadAssetAtPath<Material>(MaterialPath(material.name));
        }
        [MenuItem("Witch Garden/V1/1 - Prepare Materials")]
        public static void PrepareMaterials()
        {
            Directory.CreateDirectory(Root + "/Materials");
            string sourcePalette="ArtSource/WitchGarden/UnityExports/palette.json";
            string json = File.ReadAllText(File.Exists(sourcePalette)?sourcePalette:Root+"/Models/palette.json");
            var palette = JsonUtility.FromJson<Palette>(json);
            foreach (var entry in palette.materials)
            {
                if (entry.color == null || entry.color.Length < 3) continue;
                string n = entry.name.ToLowerInvariant();
                bool glass = n.Contains("glass") || n.Contains("opal wing");
                bool leaf = n.Contains("petal") || n.Contains("blossom") || n.Contains("sakura") || n.Contains("wisteria lavender") || n.Contains("green") || n.Contains("stem jade") || n.Contains("veins") || n.Contains("hair ribbon");
                bool bark = n.Contains("bark");
                Shader shader = Shader.Find(glass ? "WitchGarden/Glass" : leaf || bark ? "WitchGarden/Foliage" : "Standard");
                if (!shader) throw new InvalidOperationException("Missing garden shader: " + entry.name);
                string path = MaterialPath(entry.name);
                Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (!m) { m = new Material(shader); AssetDatabase.CreateAsset(m,path); }
                m.shader = shader;
                Color c = new Color(entry.color[0],entry.color[1],entry.color[2]);
                if (n.Contains("brass")) c = n.Contains("recess") ? new Color(.43f,.27f,.12f) : new Color(.86f,.65f,.32f);
                if (n.Contains("botanical green")) c = new Color(.27f,.46f,.18f);
                if (n.Contains("limestone")) c = new Color(.79f,.74f,.65f);
                if (n.Contains("shale")) c = new Color(.4f,.32f,.47f);
                if (n.Contains("moss")) c = new Color(.36f,.48f,.23f);
                if (n.Contains("petal blue")) c = new Color(.43f,.41f,.88f);
                if (n.Contains("sakura blush")) c = new Color(.88f,.43f,.72f);
                if (n.Contains("sakura pearl")) c = new Color(.97f,.69f,.85f);
                if (glass) c.a = n.Contains("wing") ? .24f : .10f;
                m.color = c;
                if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", Mathf.Min(.72f,entry.metallic));
                if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness",Mathf.Clamp01(1-entry.roughness));
                Color emission = c * Mathf.Min(entry.emission, 1.8f);
                if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor",emission);
                if (entry.emission > 0) m.EnableKeyword("_EMISSION");
                if (m.HasProperty("_WindStrength")) { m.SetFloat("_WindStrength",bark ? .003f : .014f); m.SetFloat("_PlantHeight",bark ? 7 : 1); }
                m.enableInstancing=true; EditorUtility.SetDirty(m);
            }
            AssetDatabase.SaveAssets();
            Debug.Log("GARDEN_V1_MATERIALS_READY " + palette.materials.Length);
        }
        [MenuItem("Witch Garden/V1/2 - Import Models")]
        public static void ImportModels()
        {
            PrepareMaterials();Directory.CreateDirectory(Root+"/Models");
            string sourceDirectory=Directory.Exists("ArtSource/WitchGarden/UnityExports")?"ArtSource/WitchGarden/UnityExports":Root+"/Models";
            foreach (string src in Directory.GetFiles(sourceDirectory,"*.fbx"))
            {
                string dst=Root+"/Models/"+Path.GetFileName(src);if(Path.GetFullPath(src)!=Path.GetFullPath(dst))File.Copy(src,dst,true);
                AssetDatabase.ImportAsset(dst,ImportAssetOptions.ForceUpdate);
                NormalizeModel(dst);
            }
            AssetDatabase.SaveAssets();
            var summary=Directory.GetFiles(Root+"/Models","*.fbx").Select(p=>{
                var go=AssetDatabase.LoadAssetAtPath<GameObject>(p.Replace('\\','/'));
                var renderers=go.GetComponentsInChildren<Renderer>(true);
                int missing=renderers.Sum(r=>r.sharedMaterials.Count(m=>m==null || m.shader==null || m.shader.name=="Hidden/InternalErrorShader"));
                int tris=go.GetComponentsInChildren<MeshFilter>(true).Sum(f=>f.sharedMesh.triangles.Length/3);
                return new ModelRecord{name=go.name,renderers=renderers.Length,triangles=tris,missingMaterials=missing};
            }).ToArray();
            File.WriteAllText("UserSettings/GardenWork/import-report.json",JsonUtility.ToJson(new ModelReport{models=summary},true));
            Debug.Log("GARDEN_V1_MODELS_READY "+summary.Length);
        }
        static void NormalizeModel(string path)
        {
            Directory.CreateDirectory(Root+"/Prefabs");Directory.CreateDirectory(Root+"/Generated/Models");
            var source=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path));
            var root=new GameObject(Path.GetFileNameWithoutExtension(path));
            var pivots=new System.Collections.Generic.Dictionary<Transform,Transform>();
            foreach(var t in source.GetComponentsInChildren<Transform>())
            {
                if(!t.name.Contains("TILT")&&!t.name.Contains("ALTITUDE"))continue;
                var pivot=new GameObject(t.name).transform;pivot.SetParent(root.transform);pivot.position=t.position;pivot.rotation=t.rotation;pivots[t]=pivot;
            }
            int index=0;
            foreach(var filter in source.GetComponentsInChildren<MeshFilter>())
            {
                var parent=root.transform;var ancestor=filter.transform.parent;
                while(ancestor){if(pivots.ContainsKey(ancestor)){parent=pivots[ancestor];break;}ancestor=ancestor.parent;}
                var go=new GameObject(filter.name);go.transform.SetParent(parent,false);
                var mesh=UnityEngine.Object.Instantiate(filter.sharedMesh);
                Matrix4x4 transform=parent.worldToLocalMatrix*filter.transform.localToWorldMatrix;
                var vertices=mesh.vertices;for(int i=0;i<vertices.Length;i++)vertices[i]=transform.MultiplyPoint3x4(vertices[i]);mesh.vertices=vertices;
                var normals=mesh.normals;var normalMatrix=transform.inverse.transpose;for(int i=0;i<normals.Length;i++)normals[i]=normalMatrix.MultiplyVector(normals[i]).normalized;mesh.normals=normals;mesh.RecalculateBounds();
                string meshPath=Root+"/Generated/Models/"+root.name+"-"+index+++".asset";
                var previous=AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
                if(previous){EditorUtility.CopySerialized(mesh,previous);UnityEngine.Object.DestroyImmediate(mesh);mesh=previous;}else AssetDatabase.CreateAsset(mesh,meshPath);
                go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterials=filter.GetComponent<Renderer>().sharedMaterials;
            }
            PrefabUtility.SaveAsPrefabAsset(root,Root+"/Prefabs/"+root.name+".prefab");UnityEngine.Object.DestroyImmediate(source);UnityEngine.Object.DestroyImmediate(root);
        }
        [Serializable] public class ModelRecord {public string name;public int renderers,triangles,missingMaterials;}
        [Serializable] public class ModelReport {public ModelRecord[] models;}
    }
}
