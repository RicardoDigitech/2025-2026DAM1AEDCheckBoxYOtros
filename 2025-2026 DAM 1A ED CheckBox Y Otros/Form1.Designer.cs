namespace _2025_2026_DAM_1A_ED_CheckBox_Y_Otros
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
            this.components = new System.ComponentModel.Container();
            this.chbPerro = new System.Windows.Forms.CheckBox();
            this.chbGato = new System.Windows.Forms.CheckBox();
            this.chbPajaro = new System.Windows.Forms.CheckBox();
            this.chbPez = new System.Windows.Forms.CheckBox();
            this.gbCiclo = new System.Windows.Forms.GroupBox();
            this.rbDam = new System.Windows.Forms.RadioButton();
            this.rbDaw = new System.Windows.Forms.RadioButton();
            this.lbAsignatura = new System.Windows.Forms.ListBox();
            this.cbProfesor = new System.Windows.Forms.ComboBox();
            this.nudEdad = new System.Windows.Forms.NumericUpDown();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.mcFecha = new System.Windows.Forms.MonthCalendar();
            this.imgFoto = new System.Windows.Forms.PictureBox();
            this.tmpTemporizador = new System.Windows.Forms.Timer(this.components);
            this.gbCiclo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEdad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgFoto)).BeginInit();
            this.SuspendLayout();
            // 
            // chbPerro
            // 
            this.chbPerro.AutoSize = true;
            this.chbPerro.Location = new System.Drawing.Point(12, 12);
            this.chbPerro.Name = "chbPerro";
            this.chbPerro.Size = new System.Drawing.Size(51, 17);
            this.chbPerro.TabIndex = 0;
            this.chbPerro.Text = "Perro";
            this.chbPerro.UseVisualStyleBackColor = true;
            // 
            // chbGato
            // 
            this.chbGato.AutoSize = true;
            this.chbGato.Location = new System.Drawing.Point(12, 35);
            this.chbGato.Name = "chbGato";
            this.chbGato.Size = new System.Drawing.Size(49, 17);
            this.chbGato.TabIndex = 1;
            this.chbGato.Text = "Gato";
            this.chbGato.UseVisualStyleBackColor = true;
            // 
            // chbPajaro
            // 
            this.chbPajaro.AutoSize = true;
            this.chbPajaro.Location = new System.Drawing.Point(12, 58);
            this.chbPajaro.Name = "chbPajaro";
            this.chbPajaro.Size = new System.Drawing.Size(56, 17);
            this.chbPajaro.TabIndex = 2;
            this.chbPajaro.Text = "Pájaro";
            this.chbPajaro.UseVisualStyleBackColor = true;
            // 
            // chbPez
            // 
            this.chbPez.AutoSize = true;
            this.chbPez.Location = new System.Drawing.Point(12, 81);
            this.chbPez.Name = "chbPez";
            this.chbPez.Size = new System.Drawing.Size(44, 17);
            this.chbPez.TabIndex = 3;
            this.chbPez.Text = "Pez";
            this.chbPez.UseVisualStyleBackColor = true;
            this.chbPez.CheckedChanged += new System.EventHandler(this.chbPez_CheckedChanged);
            // 
            // gbCiclo
            // 
            this.gbCiclo.Controls.Add(this.rbDaw);
            this.gbCiclo.Controls.Add(this.rbDam);
            this.gbCiclo.Location = new System.Drawing.Point(12, 104);
            this.gbCiclo.Name = "gbCiclo";
            this.gbCiclo.Size = new System.Drawing.Size(200, 100);
            this.gbCiclo.TabIndex = 4;
            this.gbCiclo.TabStop = false;
            this.gbCiclo.Text = "Ciclo";
            // 
            // rbDam
            // 
            this.rbDam.AutoSize = true;
            this.rbDam.Location = new System.Drawing.Point(6, 19);
            this.rbDam.Name = "rbDam";
            this.rbDam.Size = new System.Drawing.Size(49, 17);
            this.rbDam.TabIndex = 0;
            this.rbDam.Text = "DAM";
            this.rbDam.UseVisualStyleBackColor = true;
            // 
            // rbDaw
            // 
            this.rbDaw.AutoSize = true;
            this.rbDaw.Location = new System.Drawing.Point(6, 42);
            this.rbDaw.Name = "rbDaw";
            this.rbDaw.Size = new System.Drawing.Size(51, 17);
            this.rbDaw.TabIndex = 1;
            this.rbDaw.Text = "DAW";
            this.rbDaw.UseVisualStyleBackColor = true;
            this.rbDaw.CheckedChanged += new System.EventHandler(this.rbDaw_CheckedChanged);
            // 
            // lbAsignatura
            // 
            this.lbAsignatura.FormattingEnabled = true;
            this.lbAsignatura.Items.AddRange(new object[] {
            "Bases de Datos",
            "Entornos",
            "Inglés",
            "IPE",
            "Lenguaje de Marcas",
            "Programación",
            "Proyecto",
            "Sistemas"});
            this.lbAsignatura.Location = new System.Drawing.Point(12, 210);
            this.lbAsignatura.MultiColumn = true;
            this.lbAsignatura.Name = "lbAsignatura";
            this.lbAsignatura.Size = new System.Drawing.Size(776, 56);
            this.lbAsignatura.Sorted = true;
            this.lbAsignatura.TabIndex = 5;
            this.lbAsignatura.SelectedIndexChanged += new System.EventHandler(this.lbAsignatura_SelectedIndexChanged);
            // 
            // cbProfesor
            // 
            this.cbProfesor.FormattingEnabled = true;
            this.cbProfesor.Items.AddRange(new object[] {
            "Ricardo",
            "Bertha",
            "Juanjo",
            "David Juan",
            "Álvaro",
            "Lydia"});
            this.cbProfesor.Location = new System.Drawing.Point(12, 272);
            this.cbProfesor.Name = "cbProfesor";
            this.cbProfesor.Size = new System.Drawing.Size(121, 21);
            this.cbProfesor.TabIndex = 6;
            this.cbProfesor.SelectedIndexChanged += new System.EventHandler(this.cbProfesor_SelectedIndexChanged);
            // 
            // nudEdad
            // 
            this.nudEdad.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudEdad.Location = new System.Drawing.Point(12, 299);
            this.nudEdad.Name = "nudEdad";
            this.nudEdad.Size = new System.Drawing.Size(120, 20);
            this.nudEdad.TabIndex = 7;
            this.nudEdad.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.nudEdad.ValueChanged += new System.EventHandler(this.nudEdad_ValueChanged);
            // 
            // dtpFecha
            // 
            this.dtpFecha.Location = new System.Drawing.Point(12, 325);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(200, 20);
            this.dtpFecha.TabIndex = 8;
            this.dtpFecha.Value = new System.DateTime(2025, 10, 31, 10, 21, 13, 0);
            this.dtpFecha.ValueChanged += new System.EventHandler(this.dtpFecha_ValueChanged);
            // 
            // mcFecha
            // 
            this.mcFecha.Location = new System.Drawing.Point(590, 18);
            this.mcFecha.Name = "mcFecha";
            this.mcFecha.TabIndex = 9;
            this.mcFecha.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.mcFecha_DateChanged);
            // 
            // imgFoto
            // 
            this.imgFoto.Location = new System.Drawing.Point(218, 272);
            this.imgFoto.Name = "imgFoto";
            this.imgFoto.Size = new System.Drawing.Size(570, 166);
            this.imgFoto.TabIndex = 10;
            this.imgFoto.TabStop = false;
            this.imgFoto.Click += new System.EventHandler(this.imgFoto_Click);
            // 
            // tmpTemporizador
            // 
            this.tmpTemporizador.Enabled = true;
            this.tmpTemporizador.Interval = 1000;
            this.tmpTemporizador.Tick += new System.EventHandler(this.tmpTemporizador_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.imgFoto);
            this.Controls.Add(this.mcFecha);
            this.Controls.Add(this.dtpFecha);
            this.Controls.Add(this.nudEdad);
            this.Controls.Add(this.cbProfesor);
            this.Controls.Add(this.lbAsignatura);
            this.Controls.Add(this.gbCiclo);
            this.Controls.Add(this.chbPez);
            this.Controls.Add(this.chbPajaro);
            this.Controls.Add(this.chbGato);
            this.Controls.Add(this.chbPerro);
            this.Name = "Form1";
            this.Text = "Form1";
            this.gbCiclo.ResumeLayout(false);
            this.gbCiclo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEdad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgFoto)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox chbPerro;
        private System.Windows.Forms.CheckBox chbGato;
        private System.Windows.Forms.CheckBox chbPajaro;
        private System.Windows.Forms.CheckBox chbPez;
        private System.Windows.Forms.GroupBox gbCiclo;
        private System.Windows.Forms.RadioButton rbDaw;
        private System.Windows.Forms.RadioButton rbDam;
        private System.Windows.Forms.ListBox lbAsignatura;
        private System.Windows.Forms.ComboBox cbProfesor;
        private System.Windows.Forms.NumericUpDown nudEdad;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.MonthCalendar mcFecha;
        private System.Windows.Forms.PictureBox imgFoto;
        private System.Windows.Forms.Timer tmpTemporizador;
    }
}

