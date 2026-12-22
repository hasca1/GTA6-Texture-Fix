using System;
using System.IO;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("Texture Fix для VODKA")]
[assembly: AssemblyDescription("Запуск VODKA с параметром подгрузки текстур или без него")]
[assembly: AssemblyProduct("Texture Fix")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

internal static class Launcher
{
    internal const string Name = "vodka-launcher.exe";
    internal const string Key = "LARP_DEFER_LISTS";
    internal static string Find(string local, string here)
    {
        foreach(string path in new [] {Path.Combine(local,"VODKA",Name),Path.Combine(here,Name)})
            if (Validate(path)==null) return path;
        return "";
    }
    internal static string Validate(string path)
    {
        if (String.IsNullOrWhiteSpace(path) || !Path.IsPathRooted(path) ||
            !String.Equals(Path.GetFileName(path),Name,StringComparison.OrdinalIgnoreCase))
            return "Укажи файл vodka-launcher.exe из папки VODKA.";
        if (!File.Exists(path)) return "Файл запуска не найден. Выбери vodka-launcher.exe.";
        if (!File.Exists(Path.Combine(Path.GetDirectoryName(path),"vodka.exe")))
            return "Рядом нет vodka.exe. Выбери папку с полной установкой VODKA.";
        return null;
    }
    internal static bool Busy()
    {
        foreach (string name in new[]{"vodka-launcher","vodka"})
        {
            Process[] list=Process.GetProcessesByName(name);
            foreach(Process p in list) p.Dispose();
            if(list.Length>0) return true;
        }
        return false;
    }
    internal static ProcessStartInfo Options(string path,bool fix)
    {
        string error=Validate(path);
        if(error!=null) throw new InvalidOperationException(error);
        var info=new ProcessStartInfo(Path.GetFullPath(path));
        info.WorkingDirectory=Path.GetDirectoryName(info.FileName);
        info.UseShellExecute=false;
        if(fix) info.EnvironmentVariables[Key]="0";
        else info.EnvironmentVariables.Remove(Key);
        return info;
    }
    internal static Process Run(string path,bool fix)
    {
        if(Busy()) throw new InvalidOperationException("Сначала закрой игру и все окна VODKA.");
        return Process.Start(Options(path,fix));
    }
}

internal sealed class MainWindow:Form
{
    static Color C(string hex){return ColorTranslator.FromHtml("#"+hex);}
    readonly Color bg=C("0B1322"), panel=C("152337"), teal=C("6AEBD1"),
          light=C("F3F7FF"), dim=C("B3C5DC"), warn=C("FFD38A");
    Label location, state, details;
    Button choose, improved, normal;
    string selected="";
    ToolTip tips=new ToolTip(){AutoPopDelay=15000};
    Label Write(string message,int x,int y,int width,int height,float size,Color color,bool bold=false)
    {
        Label l=new Label{Text=message,AutoSize=false,Bounds=new Rectangle(x,y,width,height),
            Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel),
            TextAlign=ContentAlignment.MiddleLeft,ForeColor=color,BackColor=bg,UseMnemonic=false};
        Controls.Add(l);return l;
    }
    Button ActionButton(string message,int x,int y,int w,int h,bool main=false)
    {
        var b=new Button{Text=message,Bounds=new Rectangle(x,y,w,h),FlatStyle=FlatStyle.Flat,
            BackColor=main?teal:C("22354D"),ForeColor=main?bg:light,
            Font=new Font("Segoe UI",16,FontStyle.Bold,GraphicsUnit.Pixel),Cursor=Cursors.Hand,
            UseVisualStyleBackColor=false};
        b.FlatAppearance.BorderSize=0;
        b.FlatAppearance.MouseOverBackColor=main?C("94F5DF"):C("304968");
        b.FlatAppearance.MouseDownBackColor=main?C("50C8B3"):C("3A5471");
        Controls.Add(b);return b;
    }
    internal MainWindow(string path)
    {
        SuspendLayout();
        AutoScaleDimensions=new SizeF(96,96);
        AutoScaleMode=AutoScaleMode.Dpi;
        ClientSize=new Size(650,485);
        FormBorderStyle=FormBorderStyle.FixedSingle;
        StartPosition=FormStartPosition.CenterScreen;
        MaximizeBox=false;
        BackColor=bg; ForeColor=light;
        Text="Texture Fix  •  VODKA";
        Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        Write("GTA VI    /    VODKA",32,21,370,24,14,teal,true);
        Write("Подгрузка текстур",30,47,594,52,34,light,true);
        Write("Если на скорости пропадают дороги или здания, сравни два режима.",32,103,590,32,16,dim);
        location=Write("",45,180,425,57,15,light);
        location.BackColor=panel;location.AutoEllipsis=true;
        choose=ActionButton("Выбрать…",481,180,122,57);
        choose.Click+=Browse;
        state=Write("",45,145,566,33,15,teal,true);
        state.BackColor=panel;
        var card=new Panel{Bounds=new Rectangle(32,143,586,111),BackColor=panel};
        Controls.Add(card);card.SendToBack();
        improved=ActionButton("Запустить с фиксом",32,276,298,58,true);
        normal=ActionButton("Обычный запуск",344,276,274,58);
        improved.Click+=delegate { StartGame(true); };
        normal.Click+=delegate { StartGame(false); };
        tips.SetToolTip(improved,"Задаёт LARP_DEFER_LISTS=0 только для нового процесса VODKA.");
        tips.SetToolTip(normal,"Запускает VODKA без LARP_DEFER_LISTS.");
        details=Write("",32,349,588,60,16,dim);
        Write("Фикс на один запуск. Утилита не меняет файлы игры и сохранения.",32,422,588,40,15,dim);
        var rule=new Panel{Bounds=new Rectangle(32,417,586,1),BackColor=C("2A394E")};
        Controls.Add(rule);
        UpdatePath(path);
        ResumeLayout(true);
    }
    internal void UpdatePath(string path)
    {
        string err=Launcher.Validate(path);
        selected=err==null?path:"";
        location.Text=err==null?path:"Путь к лаунчеру не выбран.";
        tips.SetToolTip(location,location.Text);
        improved.Enabled=normal.Enabled=(err==null);
        improved.BackColor=err==null?teal:C("91A4BA");
        normal.BackColor=err==null?C("22354D"):C("91A4BA");
        state.ForeColor=err==null?teal:warn;
        string version="";
        if(err==null) {
            try { version=FileVersionInfo.GetVersionInfo(path).ProductVersion??""; }catch(Exception){}
            state.Text="VODKA "+version+"  •  Лаунчер найден";
            if(Launcher.Busy()) Notice("Сначала закрой игру и все окна VODKA. Затем выбери режим запуска.",true);
            else Notice("После запуска нажми «Играть» в VODKA. Сравни подгрузку на том же маршруте. С фиксом FPS может снизиться.",false);
        } else {
            state.Text="Укажи путь к VODKA";
            Notice(String.IsNullOrEmpty(path) ? "Нажми «Выбрать…». В папке установки должны быть оба файла — vodka-launcher.exe и vodka.exe." : err,true);
        }
        ActiveControl=err==null?improved:choose;
    }
    void Notice(string text,bool issue){ details.ForeColor=issue?warn:dim;details.Text=text; }
    void Browse(object sender,EventArgs args)
    {
        using(var dialog=new OpenFileDialog{Title="Выбери vodka-launcher.exe из установленной VODKA",
            Filter="Лаунчер VODKA|vodka-launcher.exe",CheckFileExists=true,RestoreDirectory=true,
            FileName=Launcher.Name,Multiselect=false})
        {
            if(selected!="")dialog.InitialDirectory=Path.GetDirectoryName(selected);
            if(dialog.ShowDialog(this)!=DialogResult.OK)return;
            UpdatePath(dialog.FileName);
        }
    }
    void StartGame(bool fix)
    {
        improved.Enabled=normal.Enabled=choose.Enabled=false;
        try {
            using(var child=Launcher.Run(selected,fix)) {
                if(child==null)throw new InvalidOperationException("Не удалось запустить VODKA.");
                if(child.WaitForExit(350) && child.ExitCode!=0)
                    throw new InvalidOperationException("VODKA завершилась с ошибкой "+child.ExitCode+". Проверь обычный запуск.");
            }
            Close();
        } catch(Exception e) {
            Notice(e.Message,true);
            choose.Enabled=true;
            improved.Enabled=normal.Enabled=Launcher.Validate(selected)==null;
        }
    }
    protected override void Dispose(bool disposing)
    {
        if(disposing)tips.Dispose();
        base.Dispose(disposing);
    }
}
internal static class App
{
    [STAThread] static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        try {
            var path=Launcher.Find(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                   AppDomain.CurrentDomain.BaseDirectory);
            Application.Run(new MainWindow(path));
        } catch(Exception e) { MessageBox.Show(e.Message,"Texture Fix",MessageBoxButtons.OK,MessageBoxIcon.Error); }
    }
}


