using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
namespace OmegaDeutsch {
 sealed class Fenster:Form {
  sealed class SetupButton:Button {
   protected override void OnPaint(PaintEventArgs e){
    if(Enabled){base.OnPaint(e);return;}
    e.Graphics.Clear(Color.FromArgb(29,40,52));
    TextRenderer.DrawText(e.Graphics,Text,Font,ClientRectangle,Color.FromArgb(160,177,193),
     TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine);
   }
  }
  readonly Label folder=new Label(),status=new Label(),fixStatus=new Label();
  readonly Button fixOn,fixOff;
  readonly Panel controls=new Panel();
  string path; bool busy;
  static Color gold=Color.FromArgb(255,199,112);
  Label TextAt(string s,int y,int size,Color c,int height){
   var l=new Label{Text=s,Location=new Point(24,y),Size=new Size(572,height),ForeColor=c,Font=new Font("Segoe UI",size)};
   Controls.Add(l);return l;
  }
  Button ButtonAt(string title,int x,int y,int width,string mode){
   var b=new SetupButton{Text=title,Location=new Point(x,y),Size=new Size(width,44),FlatStyle=FlatStyle.Flat,BackColor=mode=="an"?gold:Color.FromArgb(39,53,69),ForeColor=mode=="an"?Color.Black:Color.White,Font=new Font("Segoe UI",10)};
   b.FlatAppearance.BorderSize=0;
   b.Click+=async(s,e)=>{if(mode=="wahl")Choose();else await Change(mode,title);};controls.Controls.Add(b);return b;
  }
  void ShowFix(){
   fixOn.Enabled=fixOff.Enabled=false;
   fixStatus.Text="Nach der Ordnerwahl prüft das Setup die Spielversion.";
   if(path==null)return;
   try{
    var st=new Patch(path).Detect();
    fixStatus.Text=Patch.Description(st);
    fixOn.Enabled=st==Patch.FixState.Known||st==Patch.FixState.Candidate;
    fixOff.Enabled=st==Patch.FixState.Installed;
   }catch(IOException){fixStatus.Text="Startfix nicht verfügbar. Dateien oder Ordner prüfen.";}
    catch(UnauthorizedAccessException){fixStatus.Text="Startfix nicht verfügbar. Lesezugriff fehlt.";}
  }
  Form FixDialog(bool uncertain){
    var dlg=new Form{Text="Startfix für Steam und EA App",ClientSize=new Size(572,444),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,Font=new Font("Segoe UI",10)};
    var message=new Label{Left=18,Top=15,Width=536,Height=88,Text=
     (uncertain?"Spielversion nicht eindeutig erkannt. Nur fortfahren, wenn du die Steam- oder EA-App-Fassung verwendest.":"Für Mental Omega 3.3.6 mit der Steam- oder EA-App-Fassung von Yuris Rache.")+
     "\nDie bisherige Syringe.exe wird gesichert und durch die MO-Fassung von AlexB ersetzt. Das Setup startet das Spiel nicht."};
    var license=new TextBox{Left=18,Top=107,Width=536,Height=203,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Text=Patch.License().Replace("\r\n","\n").Replace("\n",Environment.NewLine)};
    var accept=new CheckBox{Left=18,Top=319,Width=536,Height=56,Text="Ich nutze Steam oder die EA App und akzeptiere für Syringe die Lizenz CC BY-NC-SA 3.0."};
    var ok=new Button{Left=18,Top=385,Width=260,Height=40,Text="Startfix installieren",Enabled=false,DialogResult=DialogResult.OK};
    var cancel=new Button{Left=294,Top=385,Width=260,Height=40,Text="Abbrechen",DialogResult=DialogResult.Cancel};
    accept.CheckedChanged+=(s,e)=>ok.Enabled=accept.Checked;
    dlg.Controls.AddRange(new Control[]{message,license,accept,ok,cancel});dlg.CancelButton=cancel;
    return dlg;
  }
  bool ConfirmFix(bool uncertain){
   using(var dlg=FixDialog(uncertain))return dlg.ShowDialog(this)==DialogResult.OK;
  }
  void Choose(){
   using(var dlg=new OpenFileDialog{Title="Mental Omega 3.3.6 auswählen",Filter="Mental Omega|MentalOmegaClient.exe",CheckFileExists=true}){
    if(dlg.ShowDialog()!=DialogResult.OK)return;
    try{var p=Path.GetDirectoryName(dlg.FileName);new Patch(p);path=p;folder.Text=p;status.Text="Ordner gewählt. Bitte Spiel und Launcher schließen.";}
    catch(Exception e){path=null;folder.Text="Kein Spiel gewählt";status.Text=e.Message;}
    ShowFix();
   }
  }
  async Task Change(string mode,string title){
   if(path==null){Choose();if(path==null)return;}
   try{
    var patch=new Patch(path);
    if(mode=="fix-an"){
     var st=patch.Detect();
     if(st!=Patch.FixState.Known && st!=Patch.FixState.Candidate){status.Text=Patch.Description(st);return;}
     if(!ConfirmFix(st==Patch.FixState.Candidate))return;
     if(st==Patch.FixState.Candidate)mode="fix-bestaetigt-an";
    }else{
     var question=title+"?\n\n"+path;
     if(mode=="aus" && patch.Detect()==Patch.FixState.Installed)question+="\n\nAuch der von YSD installierte Startfix wird entfernt.";
     if(MessageBox.Show(question,Text,MessageBoxButtons.OKCancel,MessageBoxIcon.Question)!=DialogResult.OK)return;
    }
    busy=true;controls.Enabled=false;var progress=new Progress<string>(s=>status.Text=s);
    await Task.Run(()=>patch.Apply(mode,((IProgress<string>)progress).Report));
   }
   catch(Exception e){status.Text="Vorgang angehalten.";MessageBox.Show(e.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
   finally{busy=false;controls.Enabled=true;ShowFix();}
  }
  Fenster(){
   Text="Mental Omega · Deutsch "+Patch.Version;StartPosition=FormStartPosition.CenterScreen;
   ClientSize=new Size(620,590);AutoScaleMode=AutoScaleMode.Dpi;FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;
   BackColor=Color.FromArgb(16,24,34);ForeColor=Color.White;
   TextAt("MENTAL OMEGA    /    3.3.6                                    DEUTSCH  "+Patch.Version,18,10,gold,26);
   TextAt("Yuri spricht Deutsch",44,19,Color.White,44);
   TextAt("Texte und Stimmen lassen sich einzeln umschalten. Der Startfix ist optional.",91,10,Color.LightGray,29);
   folder=TextAt("MentalOmegaClient.exe auswählen",122,10,gold,43);
   folder.AutoEllipsis=true;
   controls.SetBounds(24,170,572,350);Controls.Add(controls);
   ButtonAt("Spiel wählen …",0,0,572,"wahl");
   ButtonAt("Deutsch installieren",0,56,280,"an");ButtonAt("Alles zurücksetzen",292,56,280,"aus");
   ButtonAt("Deutsche Stimmen einschalten",0,112,280,"stimmen-an");ButtonAt("Deutsche Stimmen ausschalten",292,112,280,"stimmen-aus");
   ButtonAt("Deutsche Texte einschalten",0,168,280,"texte-an");ButtonAt("Deutsche Texte ausschalten",292,168,280,"texte-aus");
   controls.Controls.Add(new Label{Left=0,Top=231,Width=572,Height=24,Font=new Font("Segoe UI",10,FontStyle.Bold),ForeColor=gold,Text="Startfix für Steam und EA App"});
   fixStatus.SetBounds(0,258,572,30);fixStatus.Font=new Font("Segoe UI",10);controls.Controls.Add(fixStatus);
   fixOn=ButtonAt("Startfix installieren",0,296,280,"fix-an");
   fixOff=ButtonAt("Startfix entfernen",292,296,280,"fix-aus");
   status=TextAt("Das Setup kann jederzeit erneut geöffnet werden.",531,10,Color.LightGray,50);
   ShowFix();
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
