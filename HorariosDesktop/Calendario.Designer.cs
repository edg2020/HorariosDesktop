namespace HorariosDesktop
{
    partial class Calendario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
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
            this.label1.Location = new System.Drawing.Point(382, 190);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 13);
            this.label1.TabIndex = 0;
            // 
            // diaCalendario
            // 
            this.diaCalendario.Location = new System.Drawing.Point(9, 9);
            this.diaCalendario.Name = "diaCalendario";
            this.diaCalendario.TabIndex = 1;
            // 
            // bloquearBtn
            // 
            this.bloquearBtn.Location = new System.Drawing.Point(89, 283);
            this.bloquearBtn.Name = "bloquearBtn";
            this.bloquearBtn.Size = new System.Drawing.Size(192, 42);
            this.bloquearBtn.TabIndex = 2;
            this.bloquearBtn.Text = "Bloquear";
            this.bloquearBtn.UseVisualStyleBackColor = true;
            this.bloquearBtn.Click += new System.EventHandler(this.bloquearBtn_Click);
            // 
            // desbloquearBtn
            // 
            this.desbloquearBtn.Location = new System.Drawing.Point(496, 283);
            this.desbloquearBtn.Name = "desbloquearBtn";
            this.desbloquearBtn.Size = new System.Drawing.Size(192, 42);
            this.desbloquearBtn.TabIndex = 3;
            this.desbloquearBtn.Text = "Desbloquear";
            this.desbloquearBtn.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.desbloquearBtn.UseVisualStyleBackColor = true;
            this.desbloquearBtn.Click += new System.EventHandler(this.desbloquearBtn_Click);
            // 
            // Calendario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.desbloquearBtn);
            this.Controls.Add(this.bloquearBtn);
            this.Controls.Add(this.diaCalendario);
            this.Controls.Add(this.label1);
            this.Name = "Calendario";
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.Calendario_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MonthCalendar diaCalendario;
        private System.Windows.Forms.Button bloquearBtn;
        private System.Windows.Forms.Button desbloquearBtn;
    }
}