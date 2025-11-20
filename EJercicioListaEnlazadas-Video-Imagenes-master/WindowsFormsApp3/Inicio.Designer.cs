namespace ListaEnlazadaImagenes
{
    partial class Inicio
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Inicio));
            this.btnChrome = new System.Windows.Forms.Button();
            this.btnFotos = new System.Windows.Forms.Button();
            this.btnTVOnline = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnChrome
            // 
            this.btnChrome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnChrome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChrome.Location = new System.Drawing.Point(391, 116);
            this.btnChrome.Name = "btnChrome";
            this.btnChrome.Size = new System.Drawing.Size(76, 103);
            this.btnChrome.TabIndex = 1;
            this.btnChrome.UseVisualStyleBackColor = true;
            this.btnChrome.Click += new System.EventHandler(this.btnChrome_Click);
            // 
            // btnFotos
            // 
            this.btnFotos.BackColor = System.Drawing.Color.Transparent;
            this.btnFotos.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnFotos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFotos.Location = new System.Drawing.Point(444, 261);
            this.btnFotos.Name = "btnFotos";
            this.btnFotos.Size = new System.Drawing.Size(75, 80);
            this.btnFotos.TabIndex = 2;
            this.btnFotos.UseVisualStyleBackColor = false;
            this.btnFotos.Click += new System.EventHandler(this.btnFotos_Click);
            // 
            // btnTVOnline
            // 
            this.btnTVOnline.BackColor = System.Drawing.Color.Transparent;
            this.btnTVOnline.Location = new System.Drawing.Point(283, 319);
            this.btnTVOnline.Name = "btnTVOnline";
            this.btnTVOnline.Size = new System.Drawing.Size(76, 84);
            this.btnTVOnline.TabIndex = 3;
            this.btnTVOnline.UseVisualStyleBackColor = false;
            this.btnTVOnline.Click += new System.EventHandler(this.btnTVOnline_Click);
            // 
            // Inicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Desktop;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(904, 601);
            this.Controls.Add(this.btnTVOnline);
            this.Controls.Add(this.btnFotos);
            this.Controls.Add(this.btnChrome);
            this.DoubleBuffered = true;
            this.Name = "Inicio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inicio";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnChrome;
        private System.Windows.Forms.Button btnFotos;
        private System.Windows.Forms.Button btnTVOnline;
    }
}

