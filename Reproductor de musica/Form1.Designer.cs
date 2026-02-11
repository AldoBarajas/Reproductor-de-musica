namespace Reproductor_de_musica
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
			this.picCaratula = new System.Windows.Forms.PictureBox();
			this.trackBarProgreso = new System.Windows.Forms.TrackBar();
			this.lblTitulo = new System.Windows.Forms.Label();
			this.lblTiempo = new System.Windows.Forms.Label();
			this.panel1 = new System.Windows.Forms.Panel();
			this.trackBarVolumen = new System.Windows.Forms.TrackBar();
			this.btnBucle = new System.Windows.Forms.Button();
			this.btnSiguiente = new System.Windows.Forms.Button();
			this.btnPlayPausa = new System.Windows.Forms.Button();
			this.btnAnterior = new System.Windows.Forms.Button();
			this.btnCargar = new System.Windows.Forms.Button();
			this.lstPlaylist = new System.Windows.Forms.ListBox();
			this.timerProgreso = new System.Windows.Forms.Timer(this.components);
			((System.ComponentModel.ISupportInitialize)(this.picCaratula)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.trackBarProgreso)).BeginInit();
			this.panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.trackBarVolumen)).BeginInit();
			this.SuspendLayout();
			// 
			// picCaratula
			// 
			this.picCaratula.Location = new System.Drawing.Point(236, 88);
			this.picCaratula.Name = "picCaratula";
			this.picCaratula.Size = new System.Drawing.Size(300, 249);
			this.picCaratula.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.picCaratula.TabIndex = 0;
			this.picCaratula.TabStop = false;
			// 
			// trackBarProgreso
			// 
			this.trackBarProgreso.Dock = System.Windows.Forms.DockStyle.Top;
			this.trackBarProgreso.Location = new System.Drawing.Point(0, 0);
			this.trackBarProgreso.Name = "trackBarProgreso";
			this.trackBarProgreso.Size = new System.Drawing.Size(784, 45);
			this.trackBarProgreso.TabIndex = 2;
			this.trackBarProgreso.Scroll += new System.EventHandler(this.trackBarProgreso_Scroll);
			// 
			// lblTitulo
			// 
			this.lblTitulo.AutoSize = true;
			this.lblTitulo.BackColor = System.Drawing.SystemColors.ButtonShadow;
			this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitulo.Location = new System.Drawing.Point(264, 61);
			this.lblTitulo.Name = "lblTitulo";
			this.lblTitulo.Size = new System.Drawing.Size(217, 24);
			this.lblTitulo.TabIndex = 1;
			this.lblTitulo.Text = "Seleccione la cancion";
			// 
			// lblTiempo
			// 
			this.lblTiempo.AutoSize = true;
			this.lblTiempo.BackColor = System.Drawing.SystemColors.ButtonHighlight;
			this.lblTiempo.Location = new System.Drawing.Point(125, 136);
			this.lblTiempo.Name = "lblTiempo";
			this.lblTiempo.Size = new System.Drawing.Size(72, 13);
			this.lblTiempo.TabIndex = 3;
			this.lblTiempo.Text = "00:00 / 00:00";
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.trackBarVolumen);
			this.panel1.Controls.Add(this.btnBucle);
			this.panel1.Controls.Add(this.btnSiguiente);
			this.panel1.Controls.Add(this.btnPlayPausa);
			this.panel1.Controls.Add(this.btnAnterior);
			this.panel1.Controls.Add(this.btnCargar);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new System.Drawing.Point(0, 361);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(784, 100);
			this.panel1.TabIndex = 4;
			// 
			// trackBarVolumen
			// 
			this.trackBarVolumen.Location = new System.Drawing.Point(12, 52);
			this.trackBarVolumen.Name = "trackBarVolumen";
			this.trackBarVolumen.Size = new System.Drawing.Size(100, 45);
			this.trackBarVolumen.TabIndex = 5;
			this.trackBarVolumen.Scroll += new System.EventHandler(this.trackBarVolumen_Scroll);
			// 
			// btnBucle
			// 
			this.btnBucle.Font = new System.Drawing.Font("Segoe MDL2 Assets", 8.25F);
			this.btnBucle.Location = new System.Drawing.Point(482, 29);
			this.btnBucle.Name = "btnBucle";
			this.btnBucle.Size = new System.Drawing.Size(75, 23);
			this.btnBucle.TabIndex = 4;
			this.btnBucle.UseVisualStyleBackColor = true;
			this.btnBucle.Click += new System.EventHandler(this.btnBucle_Click);
			// 
			// btnSiguiente
			// 
			this.btnSiguiente.Font = new System.Drawing.Font("Segoe MDL2 Assets", 8.25F);
			this.btnSiguiente.Location = new System.Drawing.Point(392, 29);
			this.btnSiguiente.Name = "btnSiguiente";
			this.btnSiguiente.Size = new System.Drawing.Size(75, 23);
			this.btnSiguiente.TabIndex = 3;
			this.btnSiguiente.UseVisualStyleBackColor = true;
			this.btnSiguiente.Click += new System.EventHandler(this.btnSiguiente_Click);
			// 
			// btnPlayPausa
			// 
			this.btnPlayPausa.Font = new System.Drawing.Font("Segoe MDL2 Assets", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnPlayPausa.Location = new System.Drawing.Point(296, 29);
			this.btnPlayPausa.Name = "btnPlayPausa";
			this.btnPlayPausa.Size = new System.Drawing.Size(75, 23);
			this.btnPlayPausa.TabIndex = 2;
			this.btnPlayPausa.UseVisualStyleBackColor = true;
			this.btnPlayPausa.Click += new System.EventHandler(this.btnPlayPausa_Click);
			// 
			// btnAnterior
			// 
			this.btnAnterior.Font = new System.Drawing.Font("Segoe MDL2 Assets", 8.25F);
			this.btnAnterior.Location = new System.Drawing.Point(197, 29);
			this.btnAnterior.Name = "btnAnterior";
			this.btnAnterior.Size = new System.Drawing.Size(75, 23);
			this.btnAnterior.TabIndex = 1;
			this.btnAnterior.UseVisualStyleBackColor = true;
			this.btnAnterior.Click += new System.EventHandler(this.btnAnterior_Click);
			// 
			// btnCargar
			// 
			this.btnCargar.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnCargar.Location = new System.Drawing.Point(83, 29);
			this.btnCargar.Name = "btnCargar";
			this.btnCargar.Size = new System.Drawing.Size(75, 23);
			this.btnCargar.TabIndex = 0;
			this.btnCargar.Text = "Abrir";
			this.btnCargar.UseVisualStyleBackColor = true;
			this.btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
			// 
			// lstPlaylist
			// 
			this.lstPlaylist.Dock = System.Windows.Forms.DockStyle.Right;
			this.lstPlaylist.FormattingEnabled = true;
			this.lstPlaylist.Location = new System.Drawing.Point(584, 45);
			this.lstPlaylist.Name = "lstPlaylist";
			this.lstPlaylist.Size = new System.Drawing.Size(200, 316);
			this.lstPlaylist.TabIndex = 5;
			// 
			// timerProgreso
			// 
			this.timerProgreso.Interval = 1000;
			this.timerProgreso.Tick += new System.EventHandler(this.timerProgreso_Tick);
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ButtonShadow;
			this.ClientSize = new System.Drawing.Size(784, 461);
			this.Controls.Add(this.lstPlaylist);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.lblTiempo);
			this.Controls.Add(this.trackBarProgreso);
			this.Controls.Add(this.lblTitulo);
			this.Controls.Add(this.picCaratula);
			this.Name = "Form1";
			this.Text = "Reproductor De Musica";
			((System.ComponentModel.ISupportInitialize)(this.picCaratula)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.trackBarProgreso)).EndInit();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.trackBarVolumen)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.PictureBox picCaratula;
		private System.Windows.Forms.TrackBar trackBarProgreso;
		private System.Windows.Forms.Label lblTitulo;
		private System.Windows.Forms.Label lblTiempo;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.TrackBar trackBarVolumen;
		private System.Windows.Forms.Button btnBucle;
		private System.Windows.Forms.Button btnSiguiente;
		private System.Windows.Forms.Button btnPlayPausa;
		private System.Windows.Forms.Button btnAnterior;
		private System.Windows.Forms.Button btnCargar;
		private System.Windows.Forms.ListBox lstPlaylist;
		private System.Windows.Forms.Timer timerProgreso;
	}
}

