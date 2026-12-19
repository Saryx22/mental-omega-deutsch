using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Diagnostics;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace OmegaDeutsch {
 internal sealed class Patch {
  internal const string Version="0.9.0";
  const string Payload="42a312a1607616df72b40cb8fc3c3ecab9ced7f5785c84578e01e3a193867554";
  const string Missing="-";
  readonly string dir;
  internal Patch(string path) {
   dir=Path.GetFullPath(path);
   if(!File.Exists(At("MentalOmegaClient.exe")) || !File.Exists(At("version")) ||
      !File.ReadLines(At("version")).Take(6).Any(s=>s.Trim()=="Version=3.3.6"))
    throw new Exception("Bitte den Ordner von Mental Omega 3.3.6 mit MentalOmegaClient.exe wählen.");
  }
  string At(string name) {
   var full=Path.GetFullPath(Path.Combine(dir,name));
   if(!full.StartsWith(dir.TrimEnd('\\')+"\\",StringComparison.OrdinalIgnoreCase))throw new IOException("Ungültiger Pfad.");
   for(string p=full;p!=null && p.Length>=dir.Length;p=Path.GetDirectoryName(p))
    if((File.Exists(p)||Directory.Exists(p)) && (File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0)
     throw new IOException("Verknüpften Pfad übersprungen. "+name);
   return full;
  }
  static string Hash(Stream f){
   using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(f)).Replace("-","").ToLowerInvariant();
  }
  static string Hash(byte[] bytes){using(var f=new MemoryStream(bytes))return Hash(f);}
  static string FileHash(string path){
   if(Directory.Exists(path))throw new IOException("Ordner statt Datei gefunden. "+path);
   if(!File.Exists(path))return Missing;
   using(var f=File.OpenRead(path))return Hash(f);
  }
  static byte[] Load(ZipArchive z,string name){
   var e=z.GetEntry(name);if(e==null)throw new IOException("Setup unvollständig.");
   using(var s=e.Open()){
    var b=new byte[checked((int)e.Length)];Read(s,b,0,b.Length);return b;
   }
  }
  static void Read(Stream f,byte[] buf,int start,int len){
   while(len>0){int n=f.Read(buf,start,len);if(n==0)throw new EndOfStreamException();len-=n;start+=n;}
  }
  static string[][] ListOf(ZipArchive z,string name){
   return Encoding.UTF8.GetString(Load(z,name+".tsv")).Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries).Select(l=>l.Split('\t')).ToArray();
  }
  static byte[] Slice(string path,int off,int len){
   using(var f=File.OpenRead(path)){
    var buf=new byte[len];f.Position=off;Read(f,buf,0,len);return buf;
   }
  }
  byte[] Text(byte[] diff,string backup){
   using(var br=new BinaryReader(new MemoryStream(diff)))
   using(var result=new MemoryStream())
   using(var local=backup==null?null:File.OpenRead(backup))
   using(var lang=backup==null?File.OpenRead(At("langmd.mix")):null)
   using(var mod=backup==null?File.OpenRead(At("expandmo97.mix")):null){
    while(br.BaseStream.Position<br.BaseStream.Length){
     var t=br.ReadByte();var n=br.ReadInt32();
     Stream s=t==0?br.BaseStream:t==1?local:t==2?lang:mod;
     if(t!=0)s.Position=br.ReadInt32();
     var b=new byte[n];Read(s,b,0,n);result.Write(b,0,n);
    }
    return result.ToArray();
   }
  }
  // IMA ADPCM, mono, low nibble first. Reconstruct the six archived sounds locally.
  static readonly int[] Steps={7,8,9,10,11,12,13,14,16,17,19,21,23,25,28,31,34,37,41,45,50,55,60,66,73,80,88,97,107,118,130,143,157,173,190,209,230,253,279,307,337,371,408,449,494,544,598,658,724,796,876,963,1060,1166,1282,1411,1552,1707,1878,2066,2272,2499,2749,3024,3327,3660,4026,4428,4871,5358,5894,6484,7132,7845,8630,9493,10442,11487,12635,13899,15289,16818,18500,20350,22385,24623,27086,29794,32767};
  static readonly int[] Shift={-1,-1,-1,-1,2,4,6,8};
  static IEnumerable<int> Samples(byte[] a){
   for(int p=0;p<a.Length;p+=512){
    int v=BitConverter.ToInt16(a,p),i=a[p+2];yield return v;
    for(int j=p+4;j<Math.Min(a.Length,p+512);j++){
     for(int b=0;b<=4;b+=4){
      int n=(a[j]>>b)&15,step=Steps[i],d=step>>3;
      if((n&4)>0)d+=step;if((n&2)>0)d+=step>>1;if((n&1)>0)d+=step>>2;
      i=Math.Max(0,Math.Min(88,i+Shift[n&7]));
      v=Math.Max(-32768,Math.Min(32767,v+((n&8)>0?-d:d)));yield return v;
     }
    }
   }
  }
  void Sound(byte[] data,string[] row){
   var bytes=Slice(At("langmd.mix"),int.Parse(row[1]),int.Parse(row[2]));
   if(Hash(bytes)!=row[6])throw new IOException("Die deutsche langmd.mix passt nicht zur geprüften Fassung von Yuris Rache.");
   int start=int.Parse(row[3]),j=start,gain=int.Parse(row[5]);
   foreach(int x in Samples(bytes)){
    int y=BitConverter.ToInt16(data,j)+(int)(((long)x*gain)>>16);
    data[j++]=unchecked((byte)y);data[j++]=unchecked((byte)(y>>8));
   }
   if(j-start!=2*int.Parse(row[4]))throw new IOException("Abweichende Tonlänge.");
  }
  static void GameClosed(){
   foreach(var n in new[]{"gamemd","MentalOmegaClient","clientdx","clientogl","clientxna","Syringe"})
    if(Process.GetProcessesByName(n).Length!=0)throw new Exception("Bitte Spiel und Launcher zuerst schließen.");
  }
  sealed class Item {
   public string Name,Path,Backup,Old,New,Now,Target,Next,Undo;
  }
  static void Check(string path,string expected){
   if(FileHash(path)!=expected)throw new IOException("Datei hat sich geändert. "+Path.GetFileName(path));
  }
  internal void Apply(string mode,Action<string> progress){
   if(!new[]{"an","aus","stimmen-an","stimmen-aus","texte-an","texte-aus"}.Contains(mode))throw new ArgumentException("Unbekannte Auswahl.");
   using(var guard=new Mutex(false,@"Local\MentalOmegaDeutsch336")){
    try{if(!guard.WaitOne(0))throw new Exception("Ein anderes Setup arbeitet bereits.");}catch(AbandonedMutexException){}
    try{Run(mode,progress);}finally{guard.ReleaseMutex();}
   }
  }
  void Run(string mode,Action<string> progress){
   GameClosed();progress("Prüfe das Setup …");
   bool install=mode.EndsWith("an");
   using(var input=Assembly.GetExecutingAssembly().GetManifestResourceStream("patch.zip")){
    if(Hash(input)!=Payload)throw new IOException("Das Setup ist beschädigt. Bitte erneut herunterladen.");
    input.Position=0;
    using(var zip=new ZipArchive(input,ZipArchiveMode.Read)){
     var files=ListOf(zip,"Dateien");var waves=ListOf(zip,"Audio");
     if(files.Length!=136 || waves.Length!=6 || files.Select(r=>r[1]).Distinct().Count()!=files.Length)throw new IOException("Dateiliste unvollständig.");
     var todo=new List<Item>();
     foreach(var row in files){
      if(mode.StartsWith("stimmen-")&&row[0]!="S" || mode.StartsWith("texte-")&&row[0]!="T")continue;
      var it=new Item{Name=row[1],Old=row[2],New=row[3],Path=At(row[1]),Target=install?row[3]:row[2]};
      it.Now=FileHash(it.Path);
      if(it.Now!=it.Old && it.Now!=it.New)throw new IOException("Andere Version oder eigene Änderung gefunden. Bitte zuerst zurücksetzen. "+it.Name);
      if(it.Old!=Missing){
       it.Backup=At("MO-Deutsch-Sicherung/"+it.Name);
       var old=FileHash(it.Backup);
       if(old!=it.Old && (old!=Missing || it.Now!=it.Old))throw new IOException("Originalsicherung fehlt oder weicht ab. "+it.Name);
      }
      if(it.Now!=it.Target)todo.Add(it);
     }
     if(todo.Count==0){progress("Die gewählte Einstellung ist bereits aktiv.");return;}
     if(install){
      foreach(string name in new[]{"langmd.mix","expandmo97.mix"}){
       if(name=="expandmo97.mix"&&!todo.Any(t=>t.Name=="expandmo98.mix"))continue;
       var f=new FileInfo(At(name));
       if(!f.Exists||f.Length<(name=="langmd.mix"?96735318L:301654753L))
        throw new IOException("Benötigt wird die geprüfte Fassung von "+name+" aus Mental Omega 3.3.6 mit deutschem Yuris Rache.");
      }
     }
     string stage=At(".mo-de-"+Guid.NewGuid().ToString("N"));
     Directory.CreateDirectory(stage);
     var done=new Stack<Item>();bool keep=false;
     try{
      int i=0;
      foreach(var it in todo){
       progress("Prüfe "+(++i)+" von "+todo.Count+" · "+Path.GetFileName(it.Name));
       it.Next=Path.Combine(stage,"neu"+i);it.Undo=Path.Combine(stage,"alt"+i);
       if(it.Target==Missing)continue;
       if(!install)File.Copy(it.Backup,it.Next);
       else{
        var buf=Load(zip,"D/"+it.Name);
        if(it.Name.EndsWith(".ini")||it.Name.EndsWith(".mix"))buf=Text(buf,it.Backup==null?null:it.Path);
        foreach(var r in waves.Where(r=>r[0]==it.Name))Sound(buf,r);
        if(Hash(buf)!=it.New)throw new IOException("Ausgangsdaten passen nicht zur deutschen Fassung für 3.3.6. "+it.Name);
        File.WriteAllBytes(it.Next,buf);
       }
       Check(it.Next,it.Target);
      }
      foreach(var it in todo.Where(t=>install&&t.Backup!=null)){
       if(!File.Exists(it.Backup)){
        Directory.CreateDirectory(Path.GetDirectoryName(it.Backup));File.Copy(it.Path,it.Backup);
       }
       Check(it.Backup,it.Old);
      }
      GameClosed();progress("Übernehme geprüfte Dateien …");
      foreach(var it in todo.OrderBy(t=>t.Name=="audio99.idx"?(install?1:-1):0)){
       Check(it.Path,it.Now);
       if(it.Now==Missing)File.Move(it.Next,it.Path);
       else if(it.Target==Missing)File.Move(it.Path,it.Undo);
       else File.Replace(it.Next,it.Path,it.Undo);
       done.Push(it);Check(it.Path,it.Target);
      }
      progress("Fertig. "+todo.Count+" Dateien geprüft und umgestellt.");
     }catch(Exception fail){
      var errors=new List<string>();
      foreach(var it in done){
       try{
        Check(it.Path,it.Target);
        if(it.Now==Missing)File.Move(it.Path,it.Next);
        else if(it.Target==Missing)File.Move(it.Undo,it.Path);
        else File.Replace(it.Undo,it.Path,null);
        Check(it.Path,it.Now);
       }catch{keep=true;errors.Add(it.Name);}
      }
      if(keep)throw new IOException("Wiederherstellung unvollständig. Bitte Ordner behalten. "+stage+" · "+String.Join(", ",errors),fail);
      throw;
     }finally{
      if(!keep){
       foreach(var it in todo)foreach(var p in new[]{it.Next,it.Undo})if(p!=null && File.Exists(p))File.Delete(p);
       Directory.Delete(stage,false);
      }
     }
    }
   }
  }
 }
}
