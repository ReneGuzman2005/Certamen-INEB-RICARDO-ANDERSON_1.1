namespace CertamenCTI.Formularios.portadas
{
    partial class PortadaMensaje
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
            this.lb_portadamsg = new System.Windows.Forms.Label();
            this.btn_portadamsg = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lb_portadamsg
            // 
            this.lb_portadamsg.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lb_portadamsg.AutoSize = true;
            this.lb_portadamsg.BackColor = System.Drawing.Color.Transparent;
            this.lb_portadamsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_portadamsg.Location = new System.Drawing.Point(532, 363);
            this.lb_portadamsg.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lb_portadamsg.Name = "lb_portadamsg";
            this.lb_portadamsg.Size = new System.Drawing.Size(200, 55);
            this.lb_portadamsg.TabIndex = 18;
            this.lb_portadamsg.Text = "-----------";
            this.lb_portadamsg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_portadamsg
            // 
            this.btn_portadamsg.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_portadamsg.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_portadamsg.Location = new System.Drawing.Point(542, 518);
            this.btn_portadamsg.Margin = new System.Windows.Forms.Padding(2);
            this.btn_portadamsg.Name = "btn_portadamsg";
            this.btn_portadamsg.Size = new System.Drawing.Size(167, 34);
            this.btn_portadamsg.TabIndex = 17;
            this.btn_portadamsg.Text = "Confirmar";
            this.btn_portadamsg.UseVisualStyleBackColor = true;
            this.btn_portadamsg.Click += new System.EventHandler(this.btn_portadamsg_Click);
            // 
            // PortadaMensaje
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(999, 542);
            this.Controls.Add(this.lb_portadamsg);
            this.Controls.Add(this.btn_portadamsg);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PortadaMensaje";
            this.Text = "PortadaMensaje";
            this.Load += new System.EventHandler(this.PortadaMensaje_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lb_portadamsg;
        private System.Windows.Forms.Button btn_portadamsg;
    }
}