namespace Pruebas_de_snake
{
    public partial class formSnake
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formSnake));
            this.numColumnas = new System.Windows.Forms.NumericUpDown();
            this.numFilas = new System.Windows.Forms.NumericUpDown();
            this.btnDetener = new System.Windows.Forms.Button();
            this.numObstaculos = new System.Windows.Forms.NumericUpDown();
            this.numhuevos = new System.Windows.Forms.NumericUpDown();
            this.btnJugar = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.Save = new System.Windows.Forms.Button();
            this.lblColumnas = new System.Windows.Forms.Label();
            this.lblFilas = new System.Windows.Forms.Label();
            this.lblCantidadHuevos = new System.Windows.Forms.Label();
            this.lblObstaculos = new System.Windows.Forms.Label();
            this.lbltextpunt = new System.Windows.Forms.Label();
            this.lblPuntos = new System.Windows.Forms.Label();
            this.Creditos = new System.Windows.Forms.Label();
            this.btnOtroMapa = new System.Windows.Forms.Button();
            this.btnReintentar = new System.Windows.Forms.Button();
            this.lblPerdistes = new System.Windows.Forms.Label();
            this.btnLoad = new System.Windows.Forms.Button();
            this.numvelocidad = new System.Windows.Forms.NumericUpDown();
            this.lblCuadrosXS = new System.Windows.Forms.Label();
            this.Tablero = new System.Windows.Forms.PictureBox();
            this.PBXGif = new System.Windows.Forms.PictureBox();
            this.btnInfo = new System.Windows.Forms.Button();
            this.txboxNombreDelMapa = new System.Windows.Forms.TextBox();
            this.oFDCargarMapa = new System.Windows.Forms.OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.numColumnas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFilas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numObstaculos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numhuevos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numvelocidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Tablero)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBXGif)).BeginInit();
            this.SuspendLayout();
            // 
            // numColumnas
            // 
            this.numColumnas.Location = new System.Drawing.Point(121, 576);
            this.numColumnas.Maximum = new decimal(new int[] {
            150,
            0,
            0,
            0});
            this.numColumnas.Minimum = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.numColumnas.Name = "numColumnas";
            this.numColumnas.Size = new System.Drawing.Size(51, 20);
            this.numColumnas.TabIndex = 1;
            this.numColumnas.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numColumnas.ValueChanged += new System.EventHandler(this.NumColumnas_ValueChanged);
            // 
            // numFilas
            // 
            this.numFilas.Location = new System.Drawing.Point(121, 550);
            this.numFilas.Maximum = new decimal(new int[] {
            150,
            0,
            0,
            0});
            this.numFilas.Minimum = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.numFilas.Name = "numFilas";
            this.numFilas.Size = new System.Drawing.Size(51, 20);
            this.numFilas.TabIndex = 2;
            this.numFilas.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numFilas.ValueChanged += new System.EventHandler(this.NumFilas_ValueChanged);
            // 
            // btnDetener
            // 
            this.btnDetener.BackColor = System.Drawing.Color.Yellow;
            this.btnDetener.Location = new System.Drawing.Point(223, 588);
            this.btnDetener.Name = "btnDetener";
            this.btnDetener.Size = new System.Drawing.Size(75, 52);
            this.btnDetener.TabIndex = 3;
            this.btnDetener.Text = "Parar";
            this.btnDetener.UseVisualStyleBackColor = false;
            this.btnDetener.Visible = false;
            this.btnDetener.Click += new System.EventHandler(this.Detener_Click);
            // 
            // numObstaculos
            // 
            this.numObstaculos.Location = new System.Drawing.Point(121, 628);
            this.numObstaculos.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.numObstaculos.Name = "numObstaculos";
            this.numObstaculos.Size = new System.Drawing.Size(51, 20);
            this.numObstaculos.TabIndex = 4;
            this.numObstaculos.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.numObstaculos.ValueChanged += new System.EventHandler(this.NumObstaculos_ValueChanged);
            // 
            // numhuevos
            // 
            this.numhuevos.Location = new System.Drawing.Point(121, 602);
            this.numhuevos.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numhuevos.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numhuevos.Name = "numhuevos";
            this.numhuevos.Size = new System.Drawing.Size(51, 20);
            this.numhuevos.TabIndex = 5;
            this.numhuevos.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numhuevos.ValueChanged += new System.EventHandler(this.Numhuevos_ValueChanged);
            // 
            // btnJugar
            // 
            this.btnJugar.BackColor = System.Drawing.Color.Yellow;
            this.btnJugar.Location = new System.Drawing.Point(348, 588);
            this.btnJugar.Name = "btnJugar";
            this.btnJugar.Size = new System.Drawing.Size(75, 52);
            this.btnJugar.TabIndex = 6;
            this.btnJugar.Text = "Jugar";
            this.btnJugar.UseVisualStyleBackColor = false;
            this.btnJugar.Click += new System.EventHandler(this.Jugar_Click);
            this.btnJugar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Jugar_KeyDown);
            this.btnJugar.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.Jugar_PreviewKeyDown);
            // 
            // timer1
            // 
            this.timer1.Interval = 1;
            this.timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // Save
            // 
            this.Save.BackColor = System.Drawing.Color.Yellow;
            this.Save.Location = new System.Drawing.Point(461, 570);
            this.Save.Name = "Save";
            this.Save.Size = new System.Drawing.Size(75, 52);
            this.Save.TabIndex = 7;
            this.Save.Text = "Salvar";
            this.Save.UseVisualStyleBackColor = false;
            this.Save.Click += new System.EventHandler(this.Save_Click);
            // 
            // lblColumnas
            // 
            this.lblColumnas.AutoSize = true;
            this.lblColumnas.Location = new System.Drawing.Point(62, 578);
            this.lblColumnas.Name = "lblColumnas";
            this.lblColumnas.Size = new System.Drawing.Size(53, 13);
            this.lblColumnas.TabIndex = 9;
            this.lblColumnas.Text = "Columnas";
            // 
            // lblFilas
            // 
            this.lblFilas.AutoSize = true;
            this.lblFilas.Location = new System.Drawing.Point(87, 552);
            this.lblFilas.Name = "lblFilas";
            this.lblFilas.Size = new System.Drawing.Size(28, 13);
            this.lblFilas.TabIndex = 10;
            this.lblFilas.Text = "Filas";
            // 
            // lblCantidadHuevos
            // 
            this.lblCantidadHuevos.AutoSize = true;
            this.lblCantidadHuevos.Location = new System.Drawing.Point(71, 604);
            this.lblCantidadHuevos.Name = "lblCantidadHuevos";
            this.lblCantidadHuevos.Size = new System.Drawing.Size(44, 13);
            this.lblCantidadHuevos.TabIndex = 11;
            this.lblCantidadHuevos.Text = "Huevos";
            // 
            // lblObstaculos
            // 
            this.lblObstaculos.AutoSize = true;
            this.lblObstaculos.Location = new System.Drawing.Point(55, 630);
            this.lblObstaculos.Name = "lblObstaculos";
            this.lblObstaculos.Size = new System.Drawing.Size(60, 13);
            this.lblObstaculos.TabIndex = 12;
            this.lblObstaculos.Text = "Obstáculos";
            // 
            // lbltextpunt
            // 
            this.lbltextpunt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbltextpunt.AutoSize = true;
            this.lbltextpunt.Font = new System.Drawing.Font("Freestyle Script", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltextpunt.Location = new System.Drawing.Point(472, 535);
            this.lbltextpunt.Name = "lbltextpunt";
            this.lbltextpunt.Size = new System.Drawing.Size(173, 42);
            this.lbltextpunt.TabIndex = 13;
            this.lbltextpunt.Text = "PUNTUACIÓN";
            this.lbltextpunt.Visible = false;
            // 
            // lblPuntos
            // 
            this.lblPuntos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPuntos.AutoSize = true;
            this.lblPuntos.Font = new System.Drawing.Font("Freestyle Script", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPuntos.Location = new System.Drawing.Point(545, 592);
            this.lblPuntos.Name = "lblPuntos";
            this.lblPuntos.Size = new System.Drawing.Size(28, 37);
            this.lblPuntos.TabIndex = 14;
            this.lblPuntos.Text = "0";
            this.lblPuntos.Visible = false;
            // 
            // Creditos
            // 
            this.Creditos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Creditos.Location = new System.Drawing.Point(458, 656);
            this.Creditos.Name = "Creditos";
            this.Creditos.Size = new System.Drawing.Size(187, 13);
            this.Creditos.TabIndex = 15;
            this.Creditos.Text = "Creado por: Alejandro Camacho Pérez";
            // 
            // btnOtroMapa
            // 
            this.btnOtroMapa.BackColor = System.Drawing.Color.Yellow;
            this.btnOtroMapa.Enabled = false;
            this.btnOtroMapa.Location = new System.Drawing.Point(241, 334);
            this.btnOtroMapa.Name = "btnOtroMapa";
            this.btnOtroMapa.Size = new System.Drawing.Size(125, 49);
            this.btnOtroMapa.TabIndex = 17;
            this.btnOtroMapa.Text = "Jugar otro mapa";
            this.btnOtroMapa.UseVisualStyleBackColor = false;
            this.btnOtroMapa.Visible = false;
            this.btnOtroMapa.Click += new System.EventHandler(this.BtnOtroMapa_Click);
            // 
            // btnReintentar
            // 
            this.btnReintentar.BackColor = System.Drawing.Color.Yellow;
            this.btnReintentar.Enabled = false;
            this.btnReintentar.Location = new System.Drawing.Point(627, 334);
            this.btnReintentar.Name = "btnReintentar";
            this.btnReintentar.Size = new System.Drawing.Size(125, 49);
            this.btnReintentar.TabIndex = 18;
            this.btnReintentar.Text = "Reintentar";
            this.btnReintentar.UseVisualStyleBackColor = false;
            this.btnReintentar.Visible = false;
            this.btnReintentar.Click += new System.EventHandler(this.BtnReintentar_Click);
            // 
            // lblPerdistes
            // 
            this.lblPerdistes.AutoSize = true;
            this.lblPerdistes.Enabled = false;
            this.lblPerdistes.Font = new System.Drawing.Font("Freestyle Script", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPerdistes.Location = new System.Drawing.Point(341, 269);
            this.lblPerdistes.Name = "lblPerdistes";
            this.lblPerdistes.Size = new System.Drawing.Size(105, 42);
            this.lblPerdistes.TabIndex = 19;
            this.lblPerdistes.Text = "Perdistes";
            this.lblPerdistes.Visible = false;
            // 
            // btnLoad
            // 
            this.btnLoad.BackColor = System.Drawing.Color.Yellow;
            this.btnLoad.Location = new System.Drawing.Point(579, 570);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(75, 52);
            this.btnLoad.TabIndex = 20;
            this.btnLoad.Text = "Cargar";
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.Click += new System.EventHandler(this.Load_Click);
            // 
            // numvelocidad
            // 
            this.numvelocidad.Location = new System.Drawing.Point(121, 656);
            this.numvelocidad.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numvelocidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numvelocidad.Name = "numvelocidad";
            this.numvelocidad.Size = new System.Drawing.Size(51, 20);
            this.numvelocidad.TabIndex = 21;
            this.numvelocidad.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // lblCuadrosXS
            // 
            this.lblCuadrosXS.AutoSize = true;
            this.lblCuadrosXS.Location = new System.Drawing.Point(9, 658);
            this.lblCuadrosXS.Name = "lblCuadrosXS";
            this.lblCuadrosXS.Size = new System.Drawing.Size(108, 13);
            this.lblCuadrosXS.TabIndex = 22;
            this.lblCuadrosXS.Text = "Cuadros por segundo";
            // 
            // Tablero
            // 
            this.Tablero.BackColor = System.Drawing.Color.White;
            this.Tablero.Dock = System.Windows.Forms.DockStyle.Top;
            this.Tablero.InitialImage = null;
            this.Tablero.Location = new System.Drawing.Point(0, 0);
            this.Tablero.Name = "Tablero";
            this.Tablero.Size = new System.Drawing.Size(923, 532);
            this.Tablero.TabIndex = 0;
            this.Tablero.TabStop = false;
            this.Tablero.Paint += new System.Windows.Forms.PaintEventHandler(this.Tablero_Paint);
            this.Tablero.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Tablero_MouseClick);
            this.Tablero.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.Jugar_PreviewKeyDown);
            this.Tablero.Resize += new System.EventHandler(this.Tablero_Resize);
            // 
            // PBXGif
            // 
            this.PBXGif.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PBXGif.Location = new System.Drawing.Point(666, 550);
            this.PBXGif.Name = "PBXGif";
            this.PBXGif.Size = new System.Drawing.Size(245, 126);
            this.PBXGif.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.PBXGif.TabIndex = 23;
            this.PBXGif.TabStop = false;
            // 
            // btnInfo
            // 
            this.btnInfo.BackColor = System.Drawing.Color.Yellow;
            this.btnInfo.Font = new System.Drawing.Font("Harrington", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInfo.Location = new System.Drawing.Point(666, 550);
            this.btnInfo.Name = "btnInfo";
            this.btnInfo.Size = new System.Drawing.Size(245, 126);
            this.btnInfo.TabIndex = 24;
            this.btnInfo.Text = "Información";
            this.btnInfo.UseVisualStyleBackColor = false;
            this.btnInfo.Click += new System.EventHandler(this.BtnInfo_Click);
            // 
            // txboxNombreDelMapa
            // 
            this.txboxNombreDelMapa.Location = new System.Drawing.Point(461, 630);
            this.txboxNombreDelMapa.Name = "txboxNombreDelMapa";
            this.txboxNombreDelMapa.Size = new System.Drawing.Size(193, 20);
            this.txboxNombreDelMapa.TabIndex = 25;
            this.txboxNombreDelMapa.Text = "Introduce el nombe del mapa";
            // 
            // oFDCargarMapa
            // 
            this.oFDCargarMapa.Tag = "";
            // 
            // formSnake
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(923, 682);
            this.Controls.Add(this.txboxNombreDelMapa);
            this.Controls.Add(this.btnInfo);
            this.Controls.Add(this.PBXGif);
            this.Controls.Add(this.lblCuadrosXS);
            this.Controls.Add(this.numvelocidad);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.lblPerdistes);
            this.Controls.Add(this.btnReintentar);
            this.Controls.Add(this.btnOtroMapa);
            this.Controls.Add(this.Creditos);
            this.Controls.Add(this.lblPuntos);
            this.Controls.Add(this.lbltextpunt);
            this.Controls.Add(this.lblObstaculos);
            this.Controls.Add(this.lblCantidadHuevos);
            this.Controls.Add(this.lblFilas);
            this.Controls.Add(this.lblColumnas);
            this.Controls.Add(this.Save);
            this.Controls.Add(this.btnJugar);
            this.Controls.Add(this.numhuevos);
            this.Controls.Add(this.numObstaculos);
            this.Controls.Add(this.btnDetener);
            this.Controls.Add(this.numFilas);
            this.Controls.Add(this.numColumnas);
            this.Controls.Add(this.Tablero);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(939, 721);
            this.Name = "formSnake";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Snake";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.numColumnas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFilas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numObstaculos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numhuevos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numvelocidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Tablero)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBXGif)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Tablero;
        private System.Windows.Forms.Button btnDetener;
        private System.Windows.Forms.Button btnJugar;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button Save;
        //private System.Windows.Forms.Button Load;
        private System.Windows.Forms.Label lblColumnas;
        private System.Windows.Forms.Label lblFilas;
        private System.Windows.Forms.Label lblCantidadHuevos;
        private System.Windows.Forms.Label lblObstaculos;
        private System.Windows.Forms.Label lbltextpunt;
        private System.Windows.Forms.Label lblPuntos;
        private System.Windows.Forms.Label Creditos;
        public System.Windows.Forms.NumericUpDown numColumnas;
        public System.Windows.Forms.NumericUpDown numFilas;
        public System.Windows.Forms.NumericUpDown numObstaculos;
        public System.Windows.Forms.NumericUpDown numhuevos;
        private System.Windows.Forms.Button btnOtroMapa;
        private System.Windows.Forms.Button btnReintentar;
        private System.Windows.Forms.Label lblPerdistes;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.NumericUpDown numvelocidad;
        private System.Windows.Forms.Label lblCuadrosXS;
        private System.Windows.Forms.PictureBox PBXGif;
        private System.Windows.Forms.Button btnInfo;
        private System.Windows.Forms.TextBox txboxNombreDelMapa;
        private System.Windows.Forms.OpenFileDialog oFDCargarMapa;
    }
}

