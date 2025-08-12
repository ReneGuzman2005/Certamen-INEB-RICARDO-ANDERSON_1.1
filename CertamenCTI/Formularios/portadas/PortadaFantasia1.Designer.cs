namespace CertamenCTI.Formularios
{
    partial class PortadaFantasia1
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
            this.button1fantasia = new System.Windows.Forms.Button();
            this.lbCtgfantasia = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button1fantasia
            // 
            this.button1fantasia.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button1fantasia.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1fantasia.Location = new System.Drawing.Point(542, 468);
            this.button1fantasia.Margin = new System.Windows.Forms.Padding(2);
            this.button1fantasia.Name = "button1fantasia";
            this.button1fantasia.Size = new System.Drawing.Size(167, 34);
            this.button1fantasia.TabIndex = 2;
            this.button1fantasia.Text = "Confirmar";
            this.button1fantasia.UseVisualStyleBackColor = true;
            this.button1fantasia.Click += new System.EventHandler(this.button1Fantasia_Click);
            // 
            // lbCtgfantasia
            // 
            this.lbCtgfantasia.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbCtgfantasia.AutoSize = true;
            this.lbCtgfantasia.BackColor = System.Drawing.Color.Transparent;
            this.lbCtgfantasia.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCtgfantasia.Location = new System.Drawing.Point(532, 371);
            this.lbCtgfantasia.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbCtgfantasia.Name = "lbCtgfantasia";
            this.lbCtgfantasia.Size = new System.Drawing.Size(200, 55);
            this.lbCtgfantasia.TabIndex = 14;
            this.lbCtgfantasia.Text = "-----------";
            this.lbCtgfantasia.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PortadaFantasia1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 640);
            this.Controls.Add(this.lbCtgfantasia);
            this.Controls.Add(this.button1fantasia);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PortadaFantasia1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PortadaFantasia";
            this.Load += new System.EventHandler(this.PortadaFantasia1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1fantasia;
        private System.Windows.Forms.Label lbCtgfantasia;
    }
}