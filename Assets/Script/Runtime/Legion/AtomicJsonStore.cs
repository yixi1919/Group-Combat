using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace Legion
{
    /// <summary>Checksummed documents, flushed temporary writes, atomic replace and previous-good backup.</summary>
    public static class AtomicJsonStore
    {
        [Serializable] private sealed class Envelope { public int schemaVersion=1; public string checksum,payload; }
        public static string Hash(string text)
        { using(var hash=SHA256.Create()) return BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(text))).Replace("-","").ToLowerInvariant(); }
        public static bool TryRead<T>(string path,out T data,out bool recovered) where T:class
        {return TryRead(path,out data,out recovered,null);}
        public static bool TryRead<T>(string path,out T data,out bool recovered,Func<T,bool> validate) where T:class
        {
            recovered=false;
            if(ReadOne(path,out data)&&Accept(data,validate))return true;
            if(ReadOne(path+".bak",out data)&&Accept(data,validate)){recovered=true;return true;}
            // A flushed first save interrupted before rename is also recoverable.
            if(ReadOne(path+".tmp",out data)&&Accept(data,validate)){recovered=true;return true;}
            data=null;
            return false;
        }
        private static bool Accept<T>(T data,Func<T,bool> validate)
        {try{return validate==null||validate(data);}catch(Exception){return false;}}
        private static bool ReadOne<T>(string path,out T data) where T:class
        {
            data=null;
            if(!File.Exists(path))return false;
            try
            {
                var e=JsonUtility.FromJson<Envelope>(File.ReadAllText(path,Encoding.UTF8));
                if(e==null||e.schemaVersion!=1||string.IsNullOrEmpty(e.payload)||e.checksum!=Hash(e.payload))return false;
                data=JsonUtility.FromJson<T>(e.payload);return data!=null;
            }
            catch(Exception){return false;}
        }
        public static void Write<T>(string path,T data,Func<T,bool> validate=null) where T:class
        {
            if(data==null||!Accept(data,validate))throw new InvalidDataException("Refusing invalid save data.");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string payload=JsonUtility.ToJson(data);
            var bytes=Encoding.UTF8.GetBytes(JsonUtility.ToJson(new Envelope{checksum=Hash(payload),payload=payload},true));
            using(var stream=new FileStream(path+".tmp",FileMode.Create,FileAccess.Write,FileShare.None))
            {stream.Write(bytes,0,bytes.Length);stream.Flush(true);}
            if(File.Exists(path))
            {
                bool primaryGood=ReadOne<T>(path,out var previous)&&Accept(previous,validate);
                // Keep an existing good backup when repairing a corrupt primary.
                File.Replace(path+".tmp",path,primaryGood?path+".bak":null);
            }
            else File.Move(path+".tmp",path);
        }
    }
}
