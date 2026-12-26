using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
class Test {
 static void Check(bool v){if(!v)throw new Exception("check failed");}
 static void Reject(Action a){try{a();}catch(IOException e){Console.WriteLine(e.Message);return;}throw new Exception("expected rejection");}
 [STAThread] static void Main(string[] args){
  string root=Path.GetFullPath("test"),pc=Path.Combine(root,@"ContentBaked\pc"),ini=Path.Combine(root,"Bioshock.ini"),exe=Path.Combine(root,Patch.Exe);
  Directory.CreateDirectory(Path.GetDirectoryName(exe));
  File.Copy(Path.Combine(args[0],Patch.Exe),exe,true);File.Copy(Patch.Ini,ini,true);
  string h=Patch.Hash(ini);
  foreach(var line in File.ReadAllLines("checks.txt")){
   var r=line.Split('|');string dest=Path.Combine(pc,r[1]);Directory.CreateDirectory(Path.GetDirectoryName(dest));File.Copy(Path.Combine("base",r[1]),dest,true);
  }
  Application.EnableVisualStyles();
  using(var w=new Window()){
   Check(w.text.Checked&&w.audio.Checked);Console.WriteLine(w.folder.Text==args[0]);
   w.profile.SelectedIndex=1;w.fix.Checked=true;
   w.Show();Application.DoEvents();
   using(var b=new Bitmap(w.Width,w.Height)){w.DrawToBitmap(b,new Rectangle(0,0,w.Width,w.Height));b.Save("preview.png");}
  }
  Action<bool,bool,int,bool> run=(t,a,f,u)=>Patch.Run(root,ini,t,a,f,"BioShock-Legacy-Fix.exe",u,s=>{});
  Action apply=()=>run(true,true,75,false), undo=()=>run(false,false,0,true);
  File.AppendAllText(exe,"x");Reject(apply);File.Copy(Path.Combine(args[0],Patch.Exe),exe,true);
  Scenes.Set(root,false);Reject(()=>Scenes.Set(root,false));Scenes.Set(root,true);Check(Patch.Hash(exe)==Scenes.Original);
  string text=Path.Combine(pc,"Localizedint.lbf");File.AppendAllText(text,"x");Reject(apply);File.Copy(@"base\Localizedint.lbf",text,true);
  using(File.Open(text,FileMode.Open,FileAccess.Read,FileShare.Read))Reject(()=>run(true,false,0,false));
  Check(!Patch.Installed(root));
  Console.WriteLine("full");apply();Reject(apply);
  string shop=Path.Combine(pc,"FlashMovies/craftingStation.swf");
  var before=File.ReadAllBytes("base/FlashMovies/craftingStation.swf");var after=File.ReadAllBytes(shop);
  Check(before[8480075]==112 && after[8480075]==57 && !File.Exists(shop+".gsc"));
  after[8480075]=before[8480075];Check(System.Linq.Enumerable.SequenceEqual(before,after));Check(File.ReadAllText(ini).Contains("HorizontalFOV=116"));
  undo();Check(Patch.Hash(ini)==h);
  foreach(var line in File.ReadAllLines("checks.txt")){var r=line.Split('|');Check(Patch.Hash(Path.Combine(pc,r[1]))==r[2]);}
  run(false,false,98,false);Check(File.ReadAllText(ini).Contains("HorizontalFOV=134"));undo();
  string prior=Path.Combine(root,"BioShockLegacyRU.Backup");
  Directory.CreateDirectory(prior);
  File.Copy(text,Path.Combine(prior,"Localizedint.lbf"),true);
  using(var zip=System.IO.Compression.ZipFile.OpenRead(args[1])){
   foreach(var e in zip.Entries)if(e.FullName!="manifest")using(var input=e.Open())using(var dst=File.Create(Path.Combine(pc,e.FullName)))input.CopyTo(dst);
  }
  File.Delete(Path.Combine(pc,"FlashMovies/fonts.swf.gsc"));
  string prev=Patch.Hash(text);
  run(true,true,0,false);Check(Patch.Hash(text)!=prev);
  run(false,false,75,false);undo();undo();Check(Patch.Hash(text)==prev);
  Console.WriteLine("UPGRADE PASS");
 }
}
