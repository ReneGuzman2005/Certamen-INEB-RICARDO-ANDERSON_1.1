namespace CertamenCTI.Formularios.portadas
{
    partial class PortadaTrajeGala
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
            this.lb_portadagala = new System.Windows.Forms.Label();
            this.btn_portadagala = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lb_portadagala
            // 
            this.lb_portadagala.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lb_portadagala.AutoSize = true;
            this.lb_portadagala.BackColor = System.Drawing.Color.Transparent;
            this.lb_portadagala.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_portadagala.Location = new System.Drawing.Point(532, 322);
            this.lb_portadagala.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lb_portadagala.Name = "lb_portadagala";
            this.lb_portadagala.Size = new System.Drawing.Size(200, 55);
            this.lb_portadagala.TabIndex = 16;
            this.lb_portadagala.Text = "-----------";
            this.lb_portadagala.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_portadagala
            // 
            this.btn_portadagala.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_portadagala.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_portadagala.Location = new System.Drawing.Point(542, 468);
            this.btn_portadagala.Margin = new System.Windows.Forms.Padding(2);
            this.btn_portadagala.Name = "btn_portadagala";
            this.btn_portadagala.Size = new System.Drawing.Size(167, 34);
            this.btn_portadagala.TabIndex = 15;
            this.btn_portadagala.Text = "Confirmar";
            this.btn_portadagala.UseVisualStyleBackColor = true;
            this.btn_portadagala.Click += new System.EventHandler(this.btn_portadagala_Click);
            // 
            // PortadaTrajeGala
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(975, 553);
            this.Controls.Add(this.lb_portadagala);
            this.Controls.Add(this.btn_portadagala);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PortadaTrajeGala";
            this.Text = "PortadaTrajeGala";
            this.Load += new System.EventHandler(this.PortadaTrajeGala_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lb_portadagala;
        private System.Windows.Forms.Button btn_portadagala;
    }
}