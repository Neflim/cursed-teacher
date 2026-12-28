// Instalador y desinstalador de Cursed Teacher. No pide permisos de administrador: instala solo para el usuario.
// El juego va comprimido al final del .exe: [programa][zip][largo del zip, 8 bytes][marca, 8 bytes].
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Instalador de Cursed Teacher")]
[assembly: AssemblyProduct("Cursed Teacher")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

static class Programa
{
    public const string Nombre = "Cursed Teacher";
    public const string Exe = "Cursed Teacher.exe";
    public const string Lista = "instalado.txt";
    public const string Quitar = "Desinstalar.exe";
    public const string Icono = "Cursed Teacher.ico";
    public const string Version = "1.0";
    const string Clave = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\CursedTeacher";
    static readonly byte[] Marca = Encoding.ASCII.GetBytes("CTJUEGO1");

    [STAThread]
    static int Main(string[] args)
    {
        string carpeta = null; bool callado = false, quitar = false, sinAccesos = false;
        foreach (string a in args)
        {
            if (a == "/quitar") quitar = true;
            else if (a == "/callado") callado = true;
            else if (a == "/sinaccesos") sinAccesos = true;
            else if (a.StartsWith("/carpeta=")) carpeta = a.Substring(9).Trim('"');
        }
        string yo = Assembly.GetExecutingAssembly().Location;
        if (Path.GetFileName(yo).Equals(Quitar, StringComparison.OrdinalIgnoreCase)) quitar = true;
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        try
        {
            if (quitar) return Desinstalar(yo, carpeta, callado);
            if (callado)
            {
                Instalar(carpeta ?? PorDefecto(), !sinAccesos, null);
                return 0;
            }
            Application.Run(new Ventana(carpeta ?? PorDefecto()));
            return 0;
        }
        catch (Exception e)
        {
            if (callado) { File.WriteAllText(Path.Combine(Path.GetTempPath(), "CursedTeacher-error.txt"), e.ToString()); return 1; }
            MessageBox.Show(Motivo(e), Nombre, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }

    public static string Motivo(Exception e)
    {
        if (e is UnauthorizedAccessException) return "Windows no deja escribir en esa carpeta. Elegí otra, por ejemplo la que viene puesta.";
        return e.Message;
    }

    static string PorDefecto()
    {
        object antes = Leer("InstallLocation");
        if (antes != null && File.Exists(Path.Combine(antes.ToString(), Lista))) return antes.ToString();
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", Nombre);
    }

    static object Leer(string que)
    {
        using (RegistryKey k = Registry.CurrentUser.OpenSubKey(Clave)) return k == null ? null : k.GetValue(que);
    }

    static bool Abierto(string carpeta)
    {
        string exe = Path.Combine(carpeta, Exe);
        if (!File.Exists(exe)) return false;
        // Insiste unos segundos: el antivirus tambien lo tiene tomado un momento cuando esta recien copiado.
        for (int i = 0; i < 16; i++)
        {
            try { using (new FileStream(exe, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) return false; }
            catch (IOException) { Thread.Sleep(250); }
        }
        return true;
    }

    // ---------- instalar

    static Stream Paquete(out long programa)
    {
        FileStream f = new FileStream(Assembly.GetExecutingAssembly().Location, FileMode.Open, FileAccess.Read, FileShare.Read);
        byte[] fin = new byte[16];
        f.Seek(-16, SeekOrigin.End);
        f.Read(fin, 0, 16);
        for (int i = 0; i < 8; i++) if (fin[8 + i] != Marca[i]) { f.Dispose(); throw new Exception("El instalador está incompleto. Volvé a bajarlo."); }
        long largo = BitConverter.ToInt64(fin, 0);
        programa = f.Length - 16 - largo;
        return new Tramo(f, programa, largo);
    }

    public static void Instalar(string carpeta, bool accesos, Action<int> avance)
    {
        carpeta = Path.GetFullPath(carpeta);
        if (Abierto(carpeta)) throw new Exception("El juego está abierto. Cerralo y probá de nuevo.");
        string lista = Path.Combine(carpeta, Lista);
        if (Directory.Exists(carpeta) && !File.Exists(lista) && Directory.GetFileSystemEntries(carpeta).Length > 0)
            throw new Exception("Esa carpeta ya tiene otras cosas. Elegí una vacía o una nueva.");
        long programa;
        using (Stream p = Paquete(out programa))
        using (ZipArchive z = new ZipArchive(p, ZipArchiveMode.Read))
        {
            long total = 0, hecho = 0;
            foreach (ZipArchiveEntry e in z.Entries) total += e.Length;
            DriveInfo d = new DriveInfo(Path.GetPathRoot(carpeta));
            if (d.AvailableFreeSpace < total + 50L * 1024 * 1024) throw new Exception("No hay lugar en el disco: hacen falta " + (total / 1048576 + 50) + " MB.");
            if (File.Exists(lista)) Borrar(carpeta);
            Directory.CreateDirectory(carpeta);
            List<string> puestos = new List<string>();
            byte[] buf = new byte[1 << 17];
            string raiz = carpeta.TrimEnd('\\') + "\\";
            foreach (ZipArchiveEntry e in z.Entries)
            {
                string rel = e.FullName.Replace('/', '\\');
                string donde = Path.GetFullPath(Path.Combine(carpeta, rel));
                if (!donde.StartsWith(raiz, StringComparison.OrdinalIgnoreCase)) throw new Exception("El instalador está dañado.");
                if (rel.EndsWith("\\")) { Directory.CreateDirectory(donde); continue; }
                Directory.CreateDirectory(Path.GetDirectoryName(donde));
                puestos.Add(rel);
                using (Stream de = e.Open())
                using (FileStream a = new FileStream(donde, FileMode.Create, FileAccess.Write))
                {
                    int n;
                    while ((n = de.Read(buf, 0, buf.Length)) > 0)
                    {
                        a.Write(buf, 0, n);
                        hecho += n;
                        if (avance != null) avance((int)(hecho * 100 / Math.Max(1, total)));
                    }
                }
                // Lo va anotando: si se corta a la mitad, igual se puede volver a instalar encima.
                if (puestos.Count == 1) File.WriteAllLines(lista, new[] { rel });
            }
            // El desinstalador es este mismo programa, sin el juego.
            using (FileStream de = new FileStream(Assembly.GetExecutingAssembly().Location, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (FileStream a = new FileStream(Path.Combine(carpeta, Quitar), FileMode.Create))
            {
                long falta = programa; int n;
                while (falta > 0 && (n = de.Read(buf, 0, (int)Math.Min(buf.Length, falta))) > 0) { a.Write(buf, 0, n); falta -= n; }
            }
            puestos.Add(Quitar);
            File.WriteAllLines(lista, puestos.ToArray());
            using (RegistryKey k = Registry.CurrentUser.CreateSubKey(Clave))
            {
                k.SetValue("DisplayName", Nombre);
                k.SetValue("DisplayVersion", Version);
                k.SetValue("Publisher", Nombre);
                k.SetValue("DisplayIcon", Path.Combine(carpeta, Icono));
                k.SetValue("InstallLocation", carpeta);
                k.SetValue("UninstallString", "\"" + Path.Combine(carpeta, Quitar) + "\"");
                k.SetValue("EstimatedSize", (int)(total / 1024), RegistryValueKind.DWord);
                k.SetValue("NoModify", 1, RegistryValueKind.DWord);
                k.SetValue("NoRepair", 1, RegistryValueKind.DWord);
            }
        }
        if (accesos) foreach (string a in Accesos()) Acceso(a, carpeta);
    }

    static string[] Accesos()
    {
        return new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), Nombre + ".lnk"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), Nombre + ".lnk")
        };
    }

    static void Acceso(string lnk, string carpeta)
    {
        Type t = Type.GetTypeFromProgID("WScript.Shell");
        dynamic w = Activator.CreateInstance(t);
        dynamic s = w.CreateShortcut(lnk);
        s.TargetPath = Path.Combine(carpeta, Exe);
        s.WorkingDirectory = carpeta;
        s.IconLocation = Path.Combine(carpeta, Icono);
        s.Description = Nombre;
        s.Save();
    }

    // El acceso directo apunta a esta instalacion (y no a otra copia del juego que tenga la persona).
    static bool EsDe(string lnk, string carpeta)
    {
        if (!File.Exists(lnk)) return false;
        dynamic w = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        string a = w.CreateShortcut(lnk).TargetPath;
        return string.Equals(a, Path.Combine(carpeta, Exe), StringComparison.OrdinalIgnoreCase);
    }

    // ---------- desinstalar. Borra solo lo que puso el instalador.

    static void Borrar(string carpeta)
    {
        string lista = Path.Combine(carpeta, Lista);
        string raiz = Path.GetFullPath(carpeta).TrimEnd('\\') + "\\";
        List<string> dirs = new List<string>();
        foreach (string rel in File.ReadAllLines(lista))
        {
            string f = Path.GetFullPath(Path.Combine(carpeta, rel));
            if (rel == "" || !f.StartsWith(raiz, StringComparison.OrdinalIgnoreCase)) continue;
            if (File.Exists(f)) File.Delete(f);
            for (string d = Path.GetDirectoryName(f); d != null && d.Length >= raiz.Length - 1; d = Path.GetDirectoryName(d)) if (!dirs.Contains(d)) dirs.Add(d);
        }
        File.Delete(lista);
        dirs.Sort((a, b) => b.Length.CompareTo(a.Length));
        foreach (string d in dirs)
        {
            // Si la carpeta esta abierta en otra ventana queda vacia, pero no es un error.
            try { if (Directory.Exists(d) && Directory.GetFileSystemEntries(d).Length == 0) Directory.Delete(d); }
            catch (IOException) { }
        }
    }

    static int Desinstalar(string yo, string carpeta, bool callado)
    {
        string aca = Path.GetDirectoryName(yo);
        if (carpeta == null)
        {
            // Un programa abierto no se puede borrar a si mismo: sigue desde una copia en la carpeta temporal.
            if (!File.Exists(Path.Combine(aca, Lista))) throw new Exception("Acá no hay nada instalado.");
            if (!callado && MessageBox.Show("¿Desinstalar " + Nombre + "?\n\nTus notas y opciones quedan guardadas por si lo volvés a instalar.", Nombre, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return 0;
            string copia = Path.Combine(Path.GetTempPath(), "CursedTeacher-desinstalar.exe");
            File.Copy(yo, copia, true);
            Process p = Process.Start(new ProcessStartInfo(copia, "/quitar " + (callado ? "/callado " : "") + "\"/carpeta=" + aca + "\"") { UseShellExecute = false, WorkingDirectory = Path.GetTempPath() });
            return 0;
        }
        for (int i = 0; i < 20; i++)
        {
            try { using (new FileStream(Path.Combine(carpeta, Quitar), FileMode.Open, FileAccess.ReadWrite, FileShare.None)) break; }
            catch (IOException) { Thread.Sleep(250); }
        }
        if (Abierto(carpeta)) throw new Exception("El juego está abierto. Cerralo y probá de nuevo.");
        Borrar(carpeta);
        foreach (string a in Accesos()) if (EsDe(a, carpeta)) File.Delete(a);
        Registry.CurrentUser.DeleteSubKeyTree(Clave, false);
        if (!callado) MessageBox.Show("Listo, " + Nombre + " ya no está en la computadora.", Nombre, MessageBoxButtons.OK, MessageBoxIcon.Information);
        return 0;
    }
}

// Un pedazo de un archivo, como si fuera un archivo entero.
class Tramo : Stream
{
    readonly Stream s; readonly long ini, largo; long pos;
    public Tramo(Stream s, long ini, long largo) { this.s = s; this.ini = ini; this.largo = largo; }
    public override bool CanRead { get { return true; } }
    public override bool CanSeek { get { return true; } }
    public override bool CanWrite { get { return false; } }
    public override long Length { get { return largo; } }
    public override long Position { get { return pos; } set { pos = value; } }
    public override int Read(byte[] b, int o, int n)
    {
        n = (int)Math.Min(n, largo - pos);
        if (n <= 0) return 0;
        s.Position = ini + pos;
        n = s.Read(b, o, n);
        pos += n;
        return n;
    }
    public override long Seek(long o, SeekOrigin d) { pos = d == SeekOrigin.Begin ? o : d == SeekOrigin.Current ? pos + o : largo + o; return pos; }
    public override void Flush() { }
    public override void SetLength(long v) { throw new NotSupportedException(); }
    public override void Write(byte[] b, int o, int n) { throw new NotSupportedException(); }
    protected override void Dispose(bool x) { if (x) s.Dispose(); base.Dispose(x); }
}

class Ventana : Form
{
    readonly TextBox carpeta = new TextBox();
    readonly Button elegir = new Button(), boton = new Button();
    readonly CheckBox accesos = new CheckBox();
    readonly ProgressBar barra = new ProgressBar();
    readonly Label dice = new Label();
    bool trabajando, listo;

    public Ventana(string donde)
    {
        Text = "Instalar " + Programa.Nombre;
        ClientSize = new Size(620, 470);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(18, 18, 20);
        ForeColor = Color.FromArgb(235, 232, 220);
        Font = new Font("Segoe UI", 10f);
        AutoScaleMode = AutoScaleMode.Dpi;
        Icon = Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location);
        PictureBox foto = new PictureBox { Location = new Point(0, 0), Size = new Size(620, 250), SizeMode = PictureBoxSizeMode.Zoom, Image = Image.FromStream(Assembly.GetExecutingAssembly().GetManifestResourceStream("portada.png")) };
        dice.SetBounds(24, 262, 572, 40);
        dice.Text = "Se instala solo para vos y no pide permisos de administrador. Ocupa unos 400 MB.";
        carpeta.SetBounds(24, 308, 460, 27);
        carpeta.Text = donde;
        elegir.SetBounds(494, 306, 102, 30);
        elegir.Text = "Cambiar...";
        elegir.Click += delegate { Elegir(); };
        accesos.SetBounds(24, 344, 572, 26);
        accesos.Text = "Poner el acceso directo en el escritorio y en el menú Inicio";
        accesos.Checked = true;
        barra.SetBounds(24, 384, 572, 14);
        barra.Visible = false;
        boton.SetBounds(396, 412, 200, 42);
        boton.Text = "Instalar";
        boton.FlatStyle = FlatStyle.Flat;
        boton.FlatAppearance.BorderSize = 0;
        boton.BackColor = Color.FromArgb(170, 16, 16);
        boton.ForeColor = Color.White;
        boton.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
        boton.Click += delegate { Apretar(); };
        elegir.FlatStyle = FlatStyle.Flat;
        Controls.AddRange(new Control[] { foto, dice, carpeta, elegir, accesos, barra, boton });
        AcceptButton = boton;
        ActiveControl = boton;
        FormClosing += delegate(object o, FormClosingEventArgs e) { if (trabajando) e.Cancel = true; };
    }

    void Elegir()
    {
        using (FolderBrowserDialog d = new FolderBrowserDialog())
        {
            d.Description = "¿Dónde lo instalo? Se crea una carpeta \"" + Programa.Nombre + "\" ahí adentro.";
            if (d.ShowDialog(this) != DialogResult.OK) return;
            string p = d.SelectedPath;
            carpeta.Text = Path.GetFileName(p).Equals(Programa.Nombre, StringComparison.OrdinalIgnoreCase) ? p : Path.Combine(p, Programa.Nombre);
        }
    }

    void Apretar()
    {
        if (listo)
        {
            Process.Start(new ProcessStartInfo(Path.Combine(carpeta.Text, Programa.Exe)) { WorkingDirectory = carpeta.Text });
            Close();
            return;
        }
        Trabajar(true);
        string donde = carpeta.Text; bool acc = accesos.Checked; int ultimo = -1;
        Thread t = new Thread(delegate()
        {
            Exception mal = null;
            try { Programa.Instalar(donde, acc, delegate(int n) { if (n != ultimo) { ultimo = n; BeginInvoke((Action)delegate { barra.Value = Math.Min(100, n); }); } }); }
            catch (Exception e) { mal = e; }
            BeginInvoke((Action)delegate
            {
                Trabajar(false);
                if (mal != null) { dice.Text = "No se pudo instalar."; MessageBox.Show(this, Programa.Motivo(mal), Programa.Nombre, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                listo = true;
                barra.Visible = true; barra.Value = 100;
                carpeta.Enabled = elegir.Enabled = accesos.Enabled = false;
                dice.Text = "¡Listo! Conviene jugarlo de noche y con auriculares.";
                boton.Text = "Jugar";
            });
        });
        t.IsBackground = true;
        t.Start();
    }

    void Trabajar(bool si)
    {
        trabajando = si;
        boton.Enabled = !si;
        carpeta.Enabled = elegir.Enabled = accesos.Enabled = !si;
        barra.Visible = si;
        if (si) { barra.Value = 0; dice.Text = "Instalando..."; }
    }
}
