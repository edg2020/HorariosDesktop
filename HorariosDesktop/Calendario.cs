using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HorariosDesktop
{
    public partial class Calendario : Form
    {
        private static readonly CultureInfo Es = new CultureInfo("es-ES");
        private static readonly Font FuenteMes = new Font("Segoe UI Semibold", 11F);
        private static readonly Font FuenteDia = new Font("Segoe UI", 9.5F);
        private static readonly Font FuenteSemana = new Font("Segoe UI", 8.5F);

        private static readonly Color Oscuro = Color.FromArgb(24, 24, 27);
        private static readonly Color Gris = Color.FromArgb(113, 113, 122);
        private static readonly Color Borde = Color.FromArgb(228, 228, 231);
        private static readonly Color Suave = Color.FromArgb(244, 244, 245);

        private const TextFormatFlags Centrado =
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;

        private readonly List<(Rectangle Area, int Mes)> meses = new List<(Rectangle, int)>();
        private readonly List<(Rectangle Area, DateTime Fecha)> dias = new List<(Rectangle, DateTime)>();

        private int anio = DateTime.Today.Year;
        private DateTime? ancla;
        private DateTime? extremo;
        private bool enviando;

        public Calendario()
        {
            InitializeComponent();
        }

        private void Calendario_Load(object sender, EventArgs e)
        {
            Maquetar();
            ActualizarEstado();
        }

        // ---------------- Selección ----------------

        private DateTime? Inicio => ancla <= extremo ? ancla : extremo;
        private DateTime? Fin => ancla <= extremo ? extremo : ancla;

        private DateTime? FechaEn(Point p)
        {
            foreach (var d in dias)
                if (d.Area.Contains(p)) return d.Fecha;
            return null;
        }

        private void lienzo_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            DateTime? fecha = FechaEn(e.Location);
            if (fecha == null) return;

            if ((ModifierKeys & Keys.Shift) == 0 || ancla == null)
                ancla = fecha;

            extremo = fecha;
            ActualizarEstado();
        }

        private void lienzo_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || ancla == null) return;
            DateTime? fecha = FechaEn(e.Location);
            if (fecha == null || fecha == extremo) return;

            extremo = fecha;
            ActualizarEstado();
        }

        private void limpiarBtn_Click(object sender, EventArgs e)
        {
            ancla = extremo = null;
            ActualizarEstado();
        }

        private void ActualizarEstado()
        {
            bool hay = ancla != null;

            if (!hay)
            {
                resumenLbl.Text = "Ningún día seleccionado";
                resumenLbl.ForeColor = Gris;
            }
            else
            {
                int total = (Fin.Value - Inicio.Value).Days + 1;
                resumenLbl.Text = total == 1
                    ? Inicio.Value.ToString("dddd, d 'de' MMMM 'de' yyyy", Es)
                    : $"{total} días  ·  {Inicio.Value.ToString("d MMM yyyy", Es)} – {Fin.Value.ToString("d MMM yyyy", Es)}";
                resumenLbl.ForeColor = Oscuro;
            }

            limpiarBtn.Enabled = bloquearBtn.Enabled = desbloquearBtn.Enabled = hay && !enviando;
            limpiarBtn.Invalidate();
            bloquearBtn.Invalidate();
            desbloquearBtn.Invalidate();
            lienzo.Invalidate();
        }

        // ---------------- Navegación ----------------

        private void anteriorBtn_Click(object sender, EventArgs e) => CambiarAnio(anio - 1);
        private void siguienteBtn_Click(object sender, EventArgs e) => CambiarAnio(anio + 1);

        private void hoyBtn_Click(object sender, EventArgs e)
        {
            ancla = extremo = DateTime.Today;
            CambiarAnio(DateTime.Today.Year);
            ActualizarEstado();

            var mes = meses.First(m => m.Mes == DateTime.Today.Month);
            contentPanel.AutoScrollPosition = new Point(0, mes.Area.Top - 8);
        }

        private void CambiarAnio(int nuevo)
        {
            anio = Math.Max(1900, Math.Min(2100, nuevo));
            Maquetar();
        }

        // ---------------- API ----------------

        private async void bloquearBtn_Click(object sender, EventArgs e) =>
            await EnviarFechas("/api/admin/calendario/bloquear");

        private async void desbloquearBtn_Click(object sender, EventArgs e) =>
            await EnviarFechas("/api/admin/calendario/desbloquear");

        private async Task EnviarFechas(string ruta)
        {
            if (ancla == null || enviando) return;

            DateTime inicio = Inicio.Value;
            DateTime fin = Fin.Value;
            DateTime[] fechas = Enumerable.Range(0, (fin - inicio).Days + 1)
                .Select(d => inicio.AddDays(d))
                .ToArray();

            enviando = true;
            UseWaitCursor = true;
            ActualizarEstado();

            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(fechas), Encoding.UTF8, "application/json");

                await ApiClient.Post(ruta, content);

                string accion = ruta.EndsWith("/bloquear") ? "bloqueado" : "desbloqueado";
                string mensaje = fechas.Length == 1
                    ? $"✓  Día {accion}\n{inicio.ToString("d 'de' MMMM 'de' yyyy", Es)}"
                    : $"✓  {fechas.Length} días {accion}s\n{inicio.ToString("d MMM yyyy", Es)} – {fin.ToString("d MMM yyyy", Es)}";

                ancla = extremo = null;
                MostrarNotificacion(mensaje);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ha ocurrido un error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                enviando = false;
                UseWaitCursor = false;
                ActualizarEstado();
            }
        }

        
        private Label notificacion;
        private int numeroNotificacion;

        private async void MostrarNotificacion(string mensaje)
        {
            if (notificacion == null)
            {
                notificacion = new Label
                {
                    Size = new Size(320, 68),
                    BackColor = Oscuro,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI Semibold", 10F),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(16, 0, 16, 0),
                    Anchor = AnchorStyles.Bottom | AnchorStyles.Right
                };
                Controls.Add(notificacion);
            }

            notificacion.Location = new Point(
                ClientSize.Width - notificacion.Width - 24,
                ClientSize.Height - actionBar.Height - notificacion.Height - 16);
            notificacion.Text = mensaje;
            notificacion.Visible = true;
            notificacion.BringToFront();

            int actual = ++numeroNotificacion;
            await Task.Delay(3000);

            // Solo la oculta si no ha salido otra más reciente
            if (!IsDisposed && actual == numeroNotificacion)
                notificacion.Visible = false;
        }

        // ---------------- Maquetación y dibujo ----------------

        private void contentPanel_Resize(object sender, EventArgs e) => Maquetar();

        private void Maquetar()
        {
            const int margen = 24, hueco = 16, altoTarjeta = 266;

            int ancho = Math.Max(300, contentPanel.Width - SystemInformation.VerticalScrollBarWidth);
            int columnas = Math.Max(1, Math.Min(4, (ancho - 2 * margen + hueco) / (250 + hueco)));
            int anchoTarjeta = Math.Min(340, (ancho - 2 * margen - hueco * (columnas - 1)) / columnas);
            int izquierda = (ancho - columnas * anchoTarjeta - (columnas - 1) * hueco) / 2;

            contentPanel.AutoScrollPosition = Point.Empty;
            meses.Clear();
            dias.Clear();

            for (int mes = 1; mes <= 12; mes++)
            {
                int i = mes - 1;
                var tarjeta = new Rectangle(
                    izquierda + (i % columnas) * (anchoTarjeta + hueco),
                    8 + (i / columnas) * (altoTarjeta + hueco),
                    anchoTarjeta, altoTarjeta);
                meses.Add((tarjeta, mes));

                int celda = (anchoTarjeta - 24) / 7;
                int desfase = ((int)new DateTime(anio, mes, 1).DayOfWeek + 6) % 7; // lunes = 0

                for (int d = 1; d <= DateTime.DaysInMonth(anio, mes); d++)
                {
                    int pos = desfase + d - 1;
                    var area = new Rectangle(
                        tarjeta.X + 12 + (pos % 7) * celda,
                        tarjeta.Y + 70 + (pos / 7) * 31,
                        celda, 31);
                    dias.Add((area, new DateTime(anio, mes, d)));
                }
            }

            int filas = (12 + columnas - 1) / columnas;
            lienzo.Size = new Size(ancho, filas * (altoTarjeta + hueco) + 8);
            anioLbl.Text = anio.ToString();
            lienzo.Invalidate();
        }

        private void lienzo_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            string[] semana = { "Lu", "Ma", "Mi", "Ju", "Vi", "Sá", "Do" };

            foreach (var (area, mes) in meses)
            {
                Caja(g, area, 10, Color.White, Borde);

                string nombre = Es.TextInfo.ToTitleCase(Es.DateTimeFormat.GetMonthName(mes));
                TextRenderer.DrawText(g, nombre, FuenteMes,
                    new Rectangle(area.X, area.Y + 10, area.Width, 28), Oscuro, Centrado);

                int celda = (area.Width - 24) / 7;
                for (int i = 0; i < 7; i++)
                    TextRenderer.DrawText(g, semana[i], FuenteSemana,
                        new Rectangle(area.X + 12 + i * celda, area.Y + 44, celda, 22), Gris, Centrado);
            }

            foreach (var (area, fecha) in dias)
            {
                bool seleccionado = fecha >= Inicio && fecha <= Fin;
                bool extremoRango = fecha == Inicio || fecha == Fin;
                bool finde = fecha.DayOfWeek == DayOfWeek.Saturday || fecha.DayOfWeek == DayOfWeek.Sunday;

                var marca = new Rectangle(area.X + 1, area.Y + 2, area.Width - 2, area.Height - 4);
                Color texto = finde ? Gris : Oscuro;

                if (extremoRango)
                {
                    Caja(g, marca, 7, Oscuro, Oscuro);
                    texto = Color.White;
                }
                else if (seleccionado)
                {
                    Caja(g, marca, 7, Borde, Borde);
                    texto = Oscuro;
                }
                else if (fecha == DateTime.Today)
                {
                    Caja(g, marca, 7, Suave, Oscuro);
                }

                TextRenderer.DrawText(g, fecha.Day.ToString(), FuenteDia, area, texto, Centrado);
            }
        }

        private void Boton_Paint(object sender, PaintEventArgs e)
        {
            var btn = (Button)sender;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(btn.Parent.BackColor);

            bool primario = btn == bloquearBtn;
            bool hover = btn.Enabled && btn.ClientRectangle.Contains(btn.PointToClient(Cursor.Position));

            Color fondo = primario
                ? (hover ? Color.FromArgb(63, 63, 70) : Oscuro)
                : (hover ? Suave : Color.White);
            Color texto = primario ? Color.White : Oscuro;
            Color borde = primario ? fondo : Borde;

            if (!btn.Enabled)
            {
                fondo = Suave;
                borde = Borde;
                texto = Color.FromArgb(161, 161, 170);
            }

            var r = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);
            Caja(g, r, 8, fondo, borde);
            TextRenderer.DrawText(g, btn.Text, btn.Font, r, texto, Centrado);
        }

        private void actionBar_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(Borde))
                e.Graphics.DrawLine(pen, 0, 0, actionBar.Width, 0);
        }

        private static void Caja(Graphics g, Rectangle r, int radio, Color fondo, Color borde)
        {
            int d = radio * 2;
            using (var path = new GraphicsPath())
            using (var brocha = new SolidBrush(fondo))
            using (var pen = new Pen(borde))
            {
                path.AddArc(r.X, r.Y, d, d, 180, 90);
                path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                g.FillPath(brocha, path);
                g.DrawPath(pen, path);
            }
        }
    }
}