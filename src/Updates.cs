using System;
using System.Threading;
using System.IO;
using System.Net;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

internal static class Updates {
    const string Repo="https://github.com/thiagoazevedo86/veeduplex/releases/download/";
    const string Setup="VeeDuplex-Setup.exe", Zip="VeeDuplex-Portable.zip";
    const int Limit=16*1024*1024;

    [DataContract]
    sealed class Release {
        [DataMember(IsRequired=true)] public string tag_name {get;set;}
        [DataMember(IsRequired=true)] public bool draft {get;set;}
        [DataMember] public Asset[] assets {get;set;}
    }
    [DataContract]
    sealed class Asset {
        [DataMember] public string name {get;set;}
        [DataMember] public string state {get;set;}
        [DataMember] public string digest {get;set;}
        [DataMember] public string browser_download_url {get;set;}
        [DataMember] public long size {get;set;}
    }
    internal sealed class Offer {
        internal Version Version;
        internal string Url,Hash;
        internal int Size;
        internal bool Portable;
    }
    internal static Version Latest(Stream input){return Read(input,false).Version;}
    internal static Offer Read(Stream input,bool portable){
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
        Release selected=null;
        foreach(var row in rows){
            if(row.draft)continue;
            var m=Regex.Match(row.tag_name??"",@"\Av([0-9]{1,5}\.[0-9]{1,5}\.[0-9]{1,5})(?:-preview|-beta)?\z");
            if(!m.Success)continue;
            var v=new Version(m.Groups[1].Value);
            if(v.ToString()!=m.Groups[1].Value)continue;
            if(best==null||v>best){best=v;selected=row;}
        }
        if(best==null)throw new InvalidDataException();
        var offer=new Offer{Version=best,Portable=portable};
        string name=portable?Zip:Setup;
        foreach(var asset in selected.assets??new Asset[0]){
            if(asset.name!=name)continue;
            string expected=Repo+selected.tag_name+"/"+name;
            if(asset.state!="uploaded"||asset.browser_download_url!=expected||
                asset.size<=0||asset.size>Limit||offer.Url!=null||
                !Regex.IsMatch(asset.digest??"",@"\Asha256:[a-f0-9]{64}\z"))throw new InvalidDataException();
            offer.Url=expected;offer.Hash=asset.digest.Substring(7);offer.Size=(int)asset.size;
        }
        return offer;
    }
    static HttpWebRequest Request(string url){
        ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
        var req=(HttpWebRequest)WebRequest.Create(url);
        req.UserAgent="VeeDuplex";req.AllowAutoRedirect=false;req.Timeout=15000;req.ReadWriteTimeout=15000;
        req.CachePolicy=new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore);
        return req;
    }
    internal static Offer Check(bool portable){
        var req=Request("https://api.github.com/repos/thiagoazevedo86/veeduplex/releases?per_page=30");
        using(var res=(HttpWebResponse)req.GetResponse()){
            if(res.StatusCode!=HttpStatusCode.OK)throw new InvalidDataException();
            using(var stream=res.GetResponseStream())return Read(stream,portable);
        }
    }
    internal static bool AllowedRedirect(Uri uri){
        return uri!=null&&uri.IsAbsoluteUri&&uri.Scheme=="https"&&uri.IsDefaultPort&&
            uri.UserInfo==""&&uri.Host=="release-assets.githubusercontent.com";
    }
    static HttpWebResponse Download(string url){
        var res=(HttpWebResponse)Request(url).GetResponse();
        if(res.StatusCode==HttpStatusCode.OK)return res;
        using(res){
            Uri target;
            if(res.StatusCode!=HttpStatusCode.Redirect||
                !Uri.TryCreate(res.Headers["Location"],UriKind.Absolute,out target)||!AllowedRedirect(target))
                throw new InvalidDataException();
            return (HttpWebResponse)Request(target.AbsoluteUri).GetResponse();
        }
    }
    internal static void Verify(Stream file,Offer offer){
        if(file.Length!=offer.Size)throw new InvalidDataException();
        file.Position=0;
        using(var sha=SHA256.Create()){
            var hash=BitConverter.ToString(sha.ComputeHash(file)).Replace("-","").ToLowerInvariant();
            if(hash!=offer.Hash)throw new InvalidDataException();
        }
    }
    internal static void CopyVerified(Stream src,Stream file,Offer offer,CancellationToken token,Action<int> report){
        var buf=new byte[65536];
        var timer=Stopwatch.StartNew();
        int last=-1;
        while(true){
            token.ThrowIfCancellationRequested();
            int n=src.Read(buf,0,buf.Length);
            token.ThrowIfCancellationRequested();
            if(file.Length+n>offer.Size||timer.Elapsed.TotalSeconds>60)throw new InvalidDataException();
            if(n==0)break;
            file.Write(buf,0,n);
            int percent=(int)(100L*file.Length/offer.Size);
            if(report!=null&&percent!=last)report(percent);
            last=percent;
        }
        if(file.Length!=offer.Size)throw new InvalidDataException();
        if(report!=null)report(-1); // Verification has no measurable percentage.
        token.ThrowIfCancellationRequested();
        Verify(file,offer);
    }
    internal static string Stage(Offer offer,Version current,CancellationToken token=default(CancellationToken),Action<int> report=null){
        if(offer.Portable||offer.Version<=current||offer.Url==null)throw new InvalidDataException();
        var root=Path.GetTempPath();
        if(new DriveInfo(Path.GetPathRoot(root)).DriveType!=DriveType.Fixed)throw new IOException();
        ProfileStore.DirectoryCheck(root);
        var folder=Path.Combine(root,"VeeDuplex-update-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        ProfileStore.DirectoryCheck(folder);
        string path=Path.Combine(folder,Setup);
        try{
            token.ThrowIfCancellationRequested();
            using(var res=Download(offer.Url)){
                if(res.StatusCode!=HttpStatusCode.OK||res.ContentLength!=offer.Size)throw new InvalidDataException();
                using(var src=res.GetResponseStream())
                using(var file=new FileStream(path,FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None)){
                    CopyVerified(src,file,offer,token,report);
                }
            }
            ValidateSetup(path,offer);
            return path;
        }catch{Discard(path);token.ThrowIfCancellationRequested();throw;}
    }
    internal static void ValidateSetup(string path,Offer offer){
        ProfileStore.DirectoryCheck(Path.GetDirectoryName(path));
        ProfileStore.CheckFile(path,Limit);
        var info=FileVersionInfo.GetVersionInfo(path);
        if(info.ProductName!="VeeDuplex"||info.CompanyName!="Veelix"||info.OriginalFilename!=Setup||
            info.FileVersion!=offer.Version+".0")throw new InvalidDataException();
    }
    internal static void Discard(string path){
        try{
            ProfileStore.DirectoryCheck(Path.GetDirectoryName(path));
            File.Delete(path);Directory.Delete(Path.GetDirectoryName(path),false);
        }catch(Exception){ /* Do not remove other files or follow redirected directories. */ }
    }

    // IAttachmentExecute vtable through Execute. Windows owns policy, prompts and scanning.
    [ComImport,Guid("73DB1241-1E85-4581-8E4F-A81E1D0F8C57"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface Attachment {
        void SetClientTitle([MarshalAs(UnmanagedType.LPWStr)]string title);
        void SetClientGuid(ref Guid id);
        void SetLocalPath([MarshalAs(UnmanagedType.LPWStr)]string path);
        void SetFileName([MarshalAs(UnmanagedType.LPWStr)]string name);
        void SetSource([MarshalAs(UnmanagedType.LPWStr)]string url);
        void SetReferrer([MarshalAs(UnmanagedType.LPWStr)]string url);
        void CheckPolicy();
        void Prompt(IntPtr hwnd,int prompt,out int action);
        [PreserveSig] int Save();
        [PreserveSig] int Execute(IntPtr hwnd,[MarshalAs(UnmanagedType.LPWStr)]string verb,out IntPtr handle);
    }
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr handle);
    internal static void StartSetup(string path,Offer offer,IntPtr owner){
        var type=Type.GetTypeFromCLSID(new Guid("4125DD96-E03A-4103-8F70-E0597D803B9C"),true);
        var service=(Attachment)Activator.CreateInstance(type);
        IntPtr handle=IntPtr.Zero;
        try{
            service.SetLocalPath(path);service.SetSource(offer.Url);
            if(service.Save()!=0)throw new IOException();
            using(var file=File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
                Verify(file,offer);
                ValidateSetup(path,offer);
                if(service.Execute(owner,"open",out handle)!=0||handle==IntPtr.Zero)throw new IOException();
            }
        }finally{
            if(handle!=IntPtr.Zero)CloseHandle(handle);
            Marshal.FinalReleaseComObject(service);
        }
    }
}
