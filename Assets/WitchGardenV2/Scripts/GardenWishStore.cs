using System;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace WitchGarden.V2
{
    public static class GardenWishStore
    {
        [Serializable] public class Wish {public int version=1,color,point;public string text="";}
        internal static string AcceptancePath;
        public static string FilePath=>AcceptancePath??Path.Combine(Application.persistentDataPath,"garden-wish-v1.json");
        public static string Limit(string text)
        {
            var elements=StringInfo.ParseCombiningCharacters(text??"");return elements.Length>60?text.Substring(0,elements[60]):text??"";
        }
        public static Wish Load(string path=null)
        {
            path=path??FilePath;if(!File.Exists(path))return new Wish();
            try
            {
                var data=JsonUtility.FromJson<Wish>(File.ReadAllText(path));
                if(data==null||data.version!=1||data.color<0||data.color>2||data.point!=0||data.text==null||data.text!=Limit(data.text))return new Wish();
                return data;
            }
            catch(Exception){return new Wish();}
        }
        public static void Save(Wish wish,string path=null)
        {
            path=path??FilePath;Directory.CreateDirectory(Path.GetDirectoryName(path));
            // Keep a corrupt original rather than silently overwriting it.
            if(File.Exists(path)&&!Valid(path))File.Copy(path,path+".damaged-"+DateTime.UtcNow.Ticks);
            string temp=path+".tmp";File.WriteAllText(temp,JsonUtility.ToJson(wish));
            if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);
        }
        static bool Valid(string path)
        {
            try{var w=JsonUtility.FromJson<Wish>(File.ReadAllText(path));return w!=null&&w.version==1&&w.text!=null&&w.text==Limit(w.text)&&w.color>=0&&w.color<=2&&w.point==0;}catch{return false;}
        }
    }
}
