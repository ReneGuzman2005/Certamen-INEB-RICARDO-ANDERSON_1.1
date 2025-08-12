namespace CertamenCTI.Formularios
{
    partial class PortadaCoreografia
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
            this.btnContinuar1TrajeEpoca = new System.Windows.Forms.Button();
            this.lbCtg1TrajeEpoca = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnContinuar1TrajeEpoca
            // 
            this.btnContinuar1TrajeEpoca.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnContinuar1TrajeEpoca.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnContinuar1TrajeEpoca.Location = new System.Drawing.Point(532, 668);
            this.btnContinuar1TrajeEpoca.Margin = new System.Windows.Forms.Padding(2);
            this.btnContinuar1TrajeEpoca.Name = "btnContinuar1TrajeEpoca";
            this.btnContinuar1TrajeEpoca.Size = new System.Drawing.Size(167, 34);
            this.btnContinuar1TrajeEpoca.TabIndex = 2;
            this.btnContinuar1TrajeEpoca.Text = "Confirmar";
            this.btnContinuar1TrajeEpoca.UseVisualStyleBackColor = true;
            this.btnContinuar1TrajeEpoca.Click += new System.EventHandler(this.button1TrajeEpoca_Click);
            // 
            // lbCtg1TrajeEpoca
            // 
            this.lbCtg1TrajeEpoca.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbCtg1TrajeEpoca.AutoSize = true;
            this.lbCtg1TrajeEpoca.BackColor = System.Drawing.Color.Transparent;
            this.lbCtg1TrajeEpoca.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCtg1TrajeEpoca.Location = new System.Drawing.Point(532, 415);
            this.lbCtg1TrajeEpoca.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbCtg1TrajeEpoca.Name = "lbCtg1TrajeEpoca";
            this.lbCtg1TrajeEpoca.Size = new System.Drawing.Size(200, 55);
            this.lbCtg1TrajeEpoca.TabIndex = 14;
            this.lbCtg1TrajeEpoca.Text = "-----------";
            this.lbCtg1TrajeEpoca.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PortadaCoreografia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 690);
            this.Controls.Add(this.lbCtg1TrajeEpoca);
            this.Controls.Add(this.btnContinuar1TrajeEpoca);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PortadaCoreografia";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PortadaTrajeEpoca";
            this.Load += new System.EventHandler(this.PortadaTrajeEpoca_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnContinuar1TrajeEpoca;
        private System.Windows.Forms.Label lbCtg1TrajeEpoca;
    }
}