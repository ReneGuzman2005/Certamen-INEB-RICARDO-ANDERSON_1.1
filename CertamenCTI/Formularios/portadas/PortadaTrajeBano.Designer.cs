namespace CertamenCTI.Formularios
{
    partial class PortadaDeportes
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
            this.button1Deportes = new System.Windows.Forms.Button();
            this.lbCtgDeportes = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button1Deportes
            // 
            this.button1Deportes.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button1Deportes.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1Deportes.Location = new System.Drawing.Point(532, 583);
            this.button1Deportes.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.button1Deportes.Name = "button1Deportes";
            this.button1Deportes.Size = new System.Drawing.Size(167, 34);
            this.button1Deportes.TabIndex = 2;
            this.button1Deportes.Text = "Confirmar";
            this.button1Deportes.UseVisualStyleBackColor = true;
            this.button1Deportes.Click += new System.EventHandler(this.button1Deportes_Click);
            // 
            // lbCtgDeportes
            // 
            this.lbCtgDeportes.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbCtgDeportes.AutoSize = true;
            this.lbCtgDeportes.BackColor = System.Drawing.Color.Transparent;
            this.lbCtgDeportes.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCtgDeportes.Location = new System.Drawing.Point(532, 351);
            this.lbCtgDeportes.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbCtgDeportes.Name = "lbCtgDeportes";
            this.lbCtgDeportes.Size = new System.Drawing.Size(200, 55);
            this.lbCtgDeportes.TabIndex = 14;
            this.lbCtgDeportes.Text = "-----------";
            this.lbCtgDeportes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PortadaDeportes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 640);
            this.Controls.Add(this.lbCtgDeportes);
            this.Controls.Add(this.button1Deportes);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PortadaDeportes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PortadaFantasia";
            this.Load += new System.EventHandler(this.PortadaDeportes_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1Deportes;
        private System.Windows.Forms.Label lbCtgDeportes;
    }
}