namespace MascotaVirtual
{
    partial class frmMascotaVirtual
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
            this.btnCompletarTarea = new MaterialSkin.Controls.MaterialButton();
            this.btnReiniciar = new MaterialSkin.Controls.MaterialButton();
            this.ucMascota = new MascotaVirtual.ucMascotaVirtual();
            this.SuspendLayout();
            // 
            // btnCompletarTarea
            // 
            this.btnCompletarTarea.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCompletarTarea.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCompletarTarea.Depth = 0;
            this.btnCompletarTarea.HighEmphasis = true;
            this.btnCompletarTarea.Icon = null;
            this.btnCompletarTarea.Location = new System.Drawing.Point(232, 340);
            this.btnCompletarTarea.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCompletarTarea.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCompletarTarea.Name = "btnCompletarTarea";
            this.btnCompletarTarea.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCompletarTarea.Size = new System.Drawing.Size(157, 36);
            this.btnCompletarTarea.TabIndex = 0;
            this.btnCompletarTarea.Text = "COMPLETAR TAREA";
            this.btnCompletarTarea.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCompletarTarea.UseAccentColor = false;
            this.btnCompletarTarea.UseVisualStyleBackColor = true;
            this.btnCompletarTarea.Click += new System.EventHandler(this.btnCompletarTarea_Click);
            // 
            // btnReiniciar
            // 
            this.btnReiniciar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnReiniciar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnReiniciar.Depth = 0;
            this.btnReiniciar.HighEmphasis = true;
            this.btnReiniciar.Icon = null;
            this.btnReiniciar.Location = new System.Drawing.Point(409, 340);
            this.btnReiniciar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnReiniciar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnReiniciar.Size = new System.Drawing.Size(158, 36);
            this.btnReiniciar.TabIndex = 1;
            this.btnReiniciar.Text = "REINICIAR";
            this.btnReiniciar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnReiniciar.UseAccentColor = false;
            this.btnReiniciar.UseVisualStyleBackColor = true;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            // 
            // ucMascota
            // 
            this.ucMascota.Location = new System.Drawing.Point(20, 70);
            this.ucMascota.Name = "ucMascota";
            this.ucMascota.Size = new System.Drawing.Size(760, 250);
            this.ucMascota.TabIndex = 2;
            // 
            // frmMascotaVirtual
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ucMascota);
            this.Controls.Add(this.btnReiniciar);
            this.Controls.Add(this.btnCompletarTarea);
            this.Name = "frmMascotaVirtual";
            this.Text = "MascotaVirtual";
            this.Load += new System.EventHandler(this.frmMascotaVirtual_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MaterialSkin.Controls.MaterialButton btnCompletarTarea;
        private MaterialSkin.Controls.MaterialButton btnReiniciar;
        private MascotaVirtual.ucMascotaVirtual ucMascota;
    }
}

