using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
namespace OmegaDeutsch {
 sealed class Fenster:Form {
  readonly Label folder=new Label(),status=new Label();
  readonly Panel controls=new Panel();
  string path; bool busy;
  static Color gold=Color.FromArgb(255,199,112);
  Label TextAt(string s,int y,int size,Color c,int height){
   var l=new Label{Text=s,Location=new Point(24,y),Size=new Size(572,height),ForeColor=c,Font=new Font("Segoe UI",size)};
   Controls.Add(l);return l;
  }
  void ButtonAt(string title,int x,int y,int width,string mode){
   var b=new Button{Text=title,Location=new Point(x,y),Size=new Size(width,44),FlatStyle=FlatStyle.Flat,BackColor=mode=="an"?gold:Color.FromArgb(39,53,69),ForeColor=mode=="an"?Color.Black:Color.White,Font=new Font("Segoe UI",10)};
   b.FlatAppearance.BorderSize=0;
   b.Click+=async(s,e)=>{if(mode=="wahl")Choose();else await Change(mode,title);};controls.Controls.Add(b);
  }
  void Choose(){
   using(var dlg=new OpenFileDialog{Title="Mental Omega 3.3.6 auswählen",Filter="Mental Omega|MentalOmegaClient.exe",CheckFileExists=true}){
    if(dlg.ShowDialog()!=DialogResult.OK)return;
    try{var p=Path.GetDirectoryName(dlg.FileName);new Patch(p);path=p;folder.Text=p;status.Text="Ordner gewählt. Bitte Spiel und Launcher schließen.";}
    catch(Exception e){path=null;folder.Text="Kein Spiel gewählt";status.Text=e.Message;}
   }
  }
  async Task Change(string mode,string title){
   if(path==null){Choose();if(path==null)return;}
   if(MessageBox.Show(title+"?\n\n"+path,Text,MessageBoxButtons.OKCancel,MessageBoxIcon.Question)!=DialogResult.OK)return;
   busy=true;controls.Enabled=false;var progress=new Progress<string>(s=>status.Text=s);
   try{await Task.Run(()=>new Patch(path).Apply(mode,((IProgress<string>)progress).Report));}
   catch(Exception e){status.Text="Vorgang angehalten.";MessageBox.Show(e.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
   finally{busy=false;controls.Enabled=true;}
  }
  Fenster(){
   Text="Mental Omega · Deutsch "+Patch.Version;StartPosition=FormStartPosition.CenterScreen;
   ClientSize=new Size(620,492);AutoScaleMode=AutoScaleMode.Dpi;FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;
   BackColor=Color.FromArgb(16,24,34);ForeColor=Color.White;
   TextAt("MENTAL OMEGA    /    3.3.6                                    DEUTSCH  "+Patch.Version,20,10,gold,26);
   TextAt("Sprachausgabe und Texte",46,19,Color.White,46);
   TextAt("Deutsche Einheitensprüche und Meldungen. Die Texte sind teilweise übersetzt. Filmton, Musik und Spielstände bleiben erhalten.",98,10,Color.LightGray,50);
   folder=TextAt("MentalOmegaClient.exe auswählen",153,10,gold,40);
   controls.SetBounds(24,198,572,228);Controls.Add(controls);
   ButtonAt("Spiel wählen …",0,0,572,"wahl");
   ButtonAt("Deutsch installieren",0,56,280,"an");ButtonAt("Alles zurücksetzen",292,56,280,"aus");
   ButtonAt("Deutsche Stimmen einschalten",0,112,280,"stimmen-an");ButtonAt("Deutsche Stimmen ausschalten",292,112,280,"stimmen-aus");
   ButtonAt("Deutsche Texte einschalten",0,168,280,"texte-an");ButtonAt("Deutsche Texte ausschalten",292,168,280,"texte-aus");
   status=TextAt("Das Setup kann jederzeit erneut geöffnet werden.",428,10,Color.LightGray,55);
   FormClosing+=(s,e)=>{if(busy)e.Cancel=true;};
  }
  [STAThread] static int Main(string[] args){
   if(args.Length==2){
    try{new Patch(args[1]).Apply(args[0],Console.WriteLine);return 0;}
    catch(Exception e){Console.Error.WriteLine(e.Message);return 1;}
   }
   if(args.Length!=0)return 2;
   Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new Fenster());return 0;
  }
 }
}
