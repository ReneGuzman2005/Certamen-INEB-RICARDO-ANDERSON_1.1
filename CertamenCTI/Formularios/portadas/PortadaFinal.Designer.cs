namespace CertamenCTI
{
    partial class PortadaFinal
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
            this.lbfinal = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbfinal
            // 
            this.lbfinal.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbfinal.AutoSize = true;
            this.lbfinal.BackColor = System.Drawing.Color.Transparent;
            this.lbfinal.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbfinal.Location = new System.Drawing.Point(576, 466);
            this.lbfinal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbfinal.Name = "lbfinal";
            this.lbfinal.Size = new System.Drawing.Size(200, 55);
            this.lbfinal.TabIndex = 16;
            this.lbfinal.Text = "-----------";
            this.lbfinal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PortadaFinal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(938, 788);
            this.Controls.Add(this.lbfinal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PortadaFinal";
            this.Text = "PortadaFinal";
            this.Load += new System.EventHandler(this.PortadaFinal_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbfinal;
    }
}