using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
namespace WitchGarden.V2.Editor
{
    public static class GardenEntranceCanopy
    {
        const string Root="Assets/WitchGardenV2";
        public static void ExpandLanding()
        {
            var o=new GameObject("Conservatory · expanded entry terrace");o.transform.position=new Vector3(-9,0,0);
            Vector2[] edge={new Vector2(-2.8f,3.65f),new Vector2(2.8f,3.65f),new Vector2(2.8f,5.8f),new Vector2(2.2f,6.45f),new Vector2(-2.2f,6.45f),new Vector2(-2.8f,5.8f)};
            var vertices=new List<Vector3>();foreach(float y in new[]{.11f,-.43f})foreach(var p in edge)vertices.Add(new Vector3(p.x,y,p.y));
            var tris=new List<int>();int n=edge.Length;
            for(int i=1;i<n-1;i++){tris.AddRange(new[]{0,i+1,i,n,n+i,n+i+1});}
            for(int i=0;i<n;i++){int j=(i+1)%n;tris.AddRange(new[]{i,j,n+i,j,n+j,n+i});}
            var mesh=new Mesh{name="Beveled entry terrace"};mesh.SetVertices(vertices);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
            string path=Root+"/Generated/Beveled entry terrace.asset";var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(old){EditorUtility.CopySerialized(mesh,old);Object.DestroyImmediate(mesh);mesh=old;}else AssetDatabase.CreateAsset(mesh,path);
            var stone=AssetDatabase.LoadAssetAtPath<Material>(Root+"/Materials/Entry terrace limestone.mat");
            if(!stone){stone=new Material(Shader.Find("WitchGarden/V2/Toon"));AssetDatabase.CreateAsset(stone,Root+"/Materials/Entry terrace limestone.mat");}
            stone.color=new Color(.65f,.68f,.72f);stone.SetFloat("_OutlineWidth",.001f);EditorUtility.SetDirty(stone);
            o.AddComponent<MeshFilter>().sharedMesh=mesh;o.AddComponent<MeshRenderer>().sharedMaterial=stone;o.AddComponent<MeshCollider>().sharedMesh=mesh;
            // A broad apron remains empty for arrival and turning; only low edge trims frame it.
            for(int side=-1;side<=1;side+=2)
            {
                var curb=GameObject.CreatePrimitive(PrimitiveType.Cube);curb.name="Entry terrace side curb";curb.transform.SetParent(o.transform,false);curb.transform.localPosition=new Vector3(side*2.72f,.17f,4.7f);curb.transform.localScale=new Vector3(.16f,.18f,2.05f);curb.GetComponent<Renderer>().sharedMaterial=stone;
            }
        }
        public static void EnrichCanopy(GardenGame game)
        {
            var root=game.TreeVisual.transform;
            var source=root.GetComponentsInChildren<MeshRenderer>().Where(r=>r.sharedMaterials.Any(m=>m&&m.name.ToLowerInvariant().Contains("sakura"))).ToArray();
            if(source.Length==0)throw new System.InvalidOperationException("Missing blossom meshes");
            Bounds bounds=source[0].bounds;foreach(var r in source)bounds.Encapsulate(r.bounds);Vector3 anchor=bounds.center;
            var group=new GameObject("Sakura · layered full canopy").transform;group.SetParent(root,true);group.position=root.position;
            Vector3[] offsets={new Vector3(-.5f,.35f,-.25f),new Vector3(.6f,-.25f,.45f),new Vector3(-.15f,-.9f,.2f),new Vector3(.15f,-1.35f,-.2f)};
            Vector3[] scales={new Vector3(1.27f,1.07f,1.22f),new Vector3(1.23f,1.02f,1.28f),new Vector3(1.12f,.78f,1.15f),new Vector3(.92f,.65f,.94f)};
            for(int layer=0;layer<offsets.Length;layer++)foreach(var renderer in source)
            {
                var copy=new GameObject("Sakura blossom layer "+layer);copy.transform.SetParent(group,true);
                Quaternion rotation=Quaternion.Euler(0,13+layer*37,0);
                copy.transform.position=anchor+rotation*Vector3.Scale(renderer.transform.position-anchor,scales[layer])+offsets[layer];
                copy.transform.rotation=rotation*renderer.transform.rotation;copy.transform.localScale=Vector3.Scale(renderer.transform.lossyScale,scales[layer]);
                copy.AddComponent<MeshFilter>().sharedMesh=renderer.GetComponent<MeshFilter>().sharedMesh;var paint=copy.AddComponent<MeshRenderer>();paint.sharedMaterials=renderer.sharedMaterials;paint.shadowCastingMode=ShadowCastingMode.Off;
            }
        }
    }
}
