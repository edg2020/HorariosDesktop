
namespace HorariosDesktop
{
    partial class Calendario
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.diaCalendario = new System.Windows.Forms.MonthCalendar();
            this.bloquearBtn = new System.Windows.Forms.Button();
            this.desbloquearBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 0;
            // 
            // diaCalendario
            // 
            this.diaCalendario.CalendarDimensions = new System.Drawing.Size(5, 3);
            this.diaCalendario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.diaCalendario.Location = new System.Drawing.Point(0, 0);
            this.diaCalendario.Name = "diaCalendario";
            this.diaCalendario.TabIndex = 0;
            // 
            // bloquearBtn
            // 
            this.bloquearBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bloquearBtn.Location = new System.Drawing.Point(0, 550);
            this.bloquearBtn.Name = "bloquearBtn";
            this.bloquearBtn.Size = new System.Drawing.Size(1000, 50);
            this.bloquearBtn.TabIndex = 2;
            this.bloquearBtn.Text = "Bloquear";
            this.bloquearBtn.Click += new System.EventHandler(this.bloquearBtn_Click);
            // 
            // desbloquearBtn
            // 
            this.desbloquearBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.desbloquearBtn.Location = new System.Drawing.Point(0, 500);
            this.desbloquearBtn.Name = "desbloquearBtn";
            this.desbloquearBtn.Size = new System.Drawing.Size(1000, 50);
            this.desbloquearBtn.TabIndex = 1;
            this.desbloquearBtn.Text = "Desbloquear";
            this.desbloquearBtn.Click += new System.EventHandler(this.desbloquearBtn_Click);
            // 
            // Calendario
            // 
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.diaCalendario);
            this.Controls.Add(this.desbloquearBtn);
            this.Controls.Add(this.bloquearBtn);
            this.Name = "Calendario";
            this.Text = "Calendario";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Calendario_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MonthCalendar diaCalendario;
        private System.Windows.Forms.Button bloquearBtn;
        private System.Windows.Forms.Button desbloquearBtn;
    }
}
