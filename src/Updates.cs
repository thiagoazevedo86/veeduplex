using System;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text.RegularExpressions;

internal static class Updates {
    [DataContract]
    sealed class Release {
        [DataMember(IsRequired=true)] public string tag_name {get;set;}
        [DataMember(IsRequired=true)] public bool draft {get;set;}
    }
    internal static Version Latest(Stream input){
        var data=new MemoryStream();
        var chunk=new byte[8192];
        int read;
        while((read=input.Read(chunk,0,chunk.Length))>0){
            if(data.Length+read>1048576)throw new InvalidDataException();
            data.Write(chunk,0,read);
        }
        data.Position=0;
        var rows=(Release[])new DataContractJsonSerializer(typeof(Release[])).ReadObject(data);
        Version best=null;
        foreach(var row in rows){
            if(row.draft)continue;
            var m=Regex.Match(row.tag_name??"",@"\Av([0-9]{1,5}\.[0-9]{1,5}\.[0-9]{1,5})(?:-preview|-beta)?\z");
            if(!m.Success)continue;
            var v=new Version(m.Groups[1].Value);
            if(best==null||v>best)best=v;
        }
        if(best==null)throw new InvalidDataException();
        return best;
    }
    internal static Version Check(){
        ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
        var req=(HttpWebRequest)WebRequest.Create("https://api.github.com/repos/thiagoazevedo86/veeduplex/releases?per_page=30");
        req.UserAgent="VeeDuplex";req.AllowAutoRedirect=false;req.Timeout=9000;req.ReadWriteTimeout=9000;
        req.CachePolicy=new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore);
        using(var res=(HttpWebResponse)req.GetResponse()){
            if(res.StatusCode!=HttpStatusCode.OK)throw new InvalidDataException();
            using(var stream=res.GetResponseStream())return Latest(stream);
        }
    }
}
