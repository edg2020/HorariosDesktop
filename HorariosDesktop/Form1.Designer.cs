namespace HorariosDesktop
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.navbar = new System.Windows.Forms.Panel();
            this.registroCursosBtn = new System.Windows.Forms.Button();
            this.registroSolicitudesBtn = new System.Windows.Forms.Button();
            this.registroProfesBtn = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.registroUsuariosBtn = new System.Windows.Forms.Button();
            this.calendarioBtn = new System.Windows.Forms.Button();
            this.panelContenido = new System.Windows.Forms.Panel();
            this.navbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // navbar
            // 
            this.navbar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.navbar.Controls.Add(this.registroCursosBtn);
            this.navbar.Controls.Add(this.registroSolicitudesBtn);
            this.navbar.Controls.Add(this.registroProfesBtn);
            this.navbar.Controls.Add(this.panel1);
            this.navbar.Controls.Add(this.registroUsuariosBtn);
            this.navbar.Controls.Add(this.calendarioBtn);
            this.navbar.Dock = System.Windows.Forms.DockStyle.Left;
            this.navbar.Location = new System.Drawing.Point(0, 0);
            this.navbar.Name = "navbar";
            this.navbar.Size = new System.Drawing.Size(159, 450);
            this.navbar.TabIndex = 0;
            // 
            // registroCursosBtn
            // 
            this.registroCursosBtn.Location = new System.Drawing.Point(3, 189);
            this.registroCursosBtn.Name = "registroCursosBtn";
            this.registroCursosBtn.Size = new System.Drawing.Size(153, 32);
            this.registroCursosBtn.TabIndex = 4;
            this.registroCursosBtn.Text = "Cursos";
            this.registroCursosBtn.UseVisualStyleBackColor = true;
            this.registroCursosBtn.Click += new System.EventHandler(this.registroCursosBtn_Click);
            // 
            // registroSolicitudesBtn
            // 
            this.registroSolicitudesBtn.Location = new System.Drawing.Point(3, 151);
            this.registroSolicitudesBtn.Name = "registroSolicitudesBtn";
            this.registroSolicitudesBtn.Size = new System.Drawing.Size(153, 32);
            this.registroSolicitudesBtn.TabIndex = 3;
            this.registroSolicitudesBtn.Text = "Solicitudes";
            this.registroSolicitudesBtn.UseVisualStyleBackColor = true;
            this.registroSolicitudesBtn.Click += new System.EventHandler(this.registroSolicitudesBtn_Click);
            // 
            // registroProfesBtn
            // 
            this.registroProfesBtn.Location = new System.Drawing.Point(3, 113);
            this.registroProfesBtn.Name = "registroProfesBtn";
            this.registroProfesBtn.Size = new System.Drawing.Size(153, 32);
            this.registroProfesBtn.TabIndex = 2;
            this.registroProfesBtn.Text = "Profesores";
            this.registroProfesBtn.UseVisualStyleBackColor = true;
            this.registroProfesBtn.Click += new System.EventHandler(this.registroProfesBtn_Click_1);
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(174, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(614, 426);
            this.panel1.TabIndex = 1;
            // 
            // registroUsuariosBtn
            // 
            this.registroUsuariosBtn.Location = new System.Drawing.Point(3, 75);
            this.registroUsuariosBtn.Name = "registroUsuariosBtn";
            this.registroUsuariosBtn.Size = new System.Drawing.Size(153, 32);
            this.registroUsuariosBtn.TabIndex = 1;
            this.registroUsuariosBtn.Text = "Usuarios";
            this.registroUsuariosBtn.UseVisualStyleBackColor = true;
            this.registroUsuariosBtn.Click += new System.EventHandler(this.registroProfesBtn_Click);
            // 
            // calendarioBtn
            // 
            this.calendarioBtn.Location = new System.Drawing.Point(3, 37);
            this.calendarioBtn.Name = "calendarioBtn";
            this.calendarioBtn.Size = new System.Drawing.Size(153, 32);
            this.calendarioBtn.TabIndex = 0;
            this.calendarioBtn.Text = "Calendario";
            this.calendarioBtn.UseVisualStyleBackColor = true;
            this.calendarioBtn.Click += new System.EventHandler(this.calendarioBtn_Click);
            // 
            // panelContenido
            // 
            this.panelContenido.Location = new System.Drawing.Point(174, 12);
            this.panelContenido.Name = "panelContenido";
            this.panelContenido.Size = new System.Drawing.Size(611, 423);
            this.panelContenido.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelContenido);
            this.Controls.Add(this.navbar);
            this.Name = "Form1";
            this.Text = "Admin Horarios";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.navbar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel navbar;
        private System.Windows.Forms.Button registroUsuariosBtn;
        private System.Windows.Forms.Button calendarioBtn;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panelContenido;
        private System.Windows.Forms.Button registroCursosBtn;
        private System.Windows.Forms.Button registroSolicitudesBtn;
        private System.Windows.Forms.Button registroProfesBtn;
    }
}

