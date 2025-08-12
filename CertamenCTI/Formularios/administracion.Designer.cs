
namespace CertamenCTI.Formularios
{
    partial class administracion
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
            this.label1 = new System.Windows.Forms.Label();
            this.btnCtgPts = new System.Windows.Forms.Button();
            this.process1 = new System.Diagnostics.Process();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.btnFormImprimir = new System.Windows.Forms.Button();
            this.btnAgreJurado = new System.Windows.Forms.Button();
            this.btnCandidatas = new System.Windows.Forms.Button();
            this.btnFullDelete = new System.Windows.Forms.Button();
            this.btnSubirIMG = new System.Windows.Forms.Button();
            this.help = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.help)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F);
            this.label1.Location = new System.Drawing.Point(139, 50);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(364, 46);
            this.label1.TabIndex = 0;
            this.label1.Text = "ADMINISTRACION";
            // 
            // btnCtgPts
            // 
            this.btnCtgPts.BackColor = System.Drawing.Color.MediumTurquoise;
            this.btnCtgPts.Location = new System.Drawing.Point(181, 174);
            this.btnCtgPts.Margin = new System.Windows.Forms.Padding(2);
            this.btnCtgPts.Name = "btnCtgPts";
            this.btnCtgPts.Size = new System.Drawing.Size(99, 35);
            this.btnCtgPts.TabIndex = 1;
            this.btnCtgPts.Text = "Puntos Categoria";
            this.btnCtgPts.UseVisualStyleBackColor = false;
            this.btnCtgPts.Click += new System.EventHandler(this.btnCtg_Click);
            // 
            // process1
            // 
            this.process1.StartInfo.Domain = "";
            this.process1.StartInfo.LoadUserProfile = false;
            this.process1.StartInfo.Password = null;
            this.process1.StartInfo.StandardErrorEncoding = null;
            this.process1.StartInfo.StandardOutputEncoding = null;
            this.process1.StartInfo.UserName = "";
            this.process1.SynchronizingObject = this;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // btnFormImprimir
            // 
            this.btnFormImprimir.BackColor = System.Drawing.Color.MediumTurquoise;
            this.btnFormImprimir.Location = new System.Drawing.Point(46, 174);
            this.btnFormImprimir.Margin = new System.Windows.Forms.Padding(2);
            this.btnFormImprimir.Name = "btnFormImprimir";
            this.btnFormImprimir.Size = new System.Drawing.Size(99, 35);
            this.btnFormImprimir.TabIndex = 2;
            this.btnFormImprimir.Text = "Imprimir";
            this.btnFormImprimir.UseVisualStyleBackColor = false;
            this.btnFormImprimir.Click += new System.EventHandler(this.btnFormImprimir_Click);
            // 
            // btnAgreJurado
            // 
            this.btnAgreJurado.BackColor = System.Drawing.Color.MediumTurquoise;
            this.btnAgreJurado.Location = new System.Drawing.Point(11, 423);
            this.btnAgreJurado.Margin = new System.Windows.Forms.Padding(2);
            this.btnAgreJurado.Name = "btnAgreJurado";
            this.btnAgreJurado.Size = new System.Drawing.Size(99, 35);
            this.btnAgreJurado.TabIndex = 3;
            this.btnAgreJurado.Text = "Agregar Jurado";
            this.btnAgreJurado.UseVisualStyleBackColor = false;
            this.btnAgreJurado.Visible = false;
            this.btnAgreJurado.Click += new System.EventHandler(this.btnAgreJurado_Click);
            // 
            // btnCandidatas
            // 
            this.btnCandidatas.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnCandidatas.Location = new System.Drawing.Point(358, 174);
            this.btnCandidatas.Margin = new System.Windows.Forms.Padding(2);
            this.btnCandidatas.Name = "btnCandidatas";
            this.btnCandidatas.Size = new System.Drawing.Size(99, 35);
            this.btnCandidatas.TabIndex = 4;
            this.btnCandidatas.Text = "ingresar Img y Descripciones de candidatas";
            this.btnCandidatas.UseVisualStyleBackColor = false;
            this.btnCandidatas.Click += new System.EventHandler(this.btnCandidatas_Click);
            // 
            // btnFullDelete
            // 
            this.btnFullDelete.BackColor = System.Drawing.Color.Red;
            this.btnFullDelete.Location = new System.Drawing.Point(490, 395);
            this.btnFullDelete.Margin = new System.Windows.Forms.Padding(2);
            this.btnFullDelete.Name = "btnFullDelete";
            this.btnFullDelete.Size = new System.Drawing.Size(99, 35);
            this.btnFullDelete.TabIndex = 8;
            this.btnFullDelete.Text = "Borrar datos DTB";
            this.btnFullDelete.UseVisualStyleBackColor = false;
            this.btnFullDelete.Click += new System.EventHandler(this.btnFullDelete_Click);
            // 
            // btnSubirIMG
            // 
            this.btnSubirIMG.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnSubirIMG.Location = new System.Drawing.Point(490, 174);
            this.btnSubirIMG.Margin = new System.Windows.Forms.Padding(2);
            this.btnSubirIMG.Name = "btnSubirIMG";
            this.btnSubirIMG.Size = new System.Drawing.Size(99, 35);
            this.btnSubirIMG.TabIndex = 10;
            this.btnSubirIMG.Text = "Subir Datos DTB";
            this.btnSubirIMG.UseVisualStyleBackColor = false;
            this.btnSubirIMG.Click += new System.EventHandler(this.btnSubirIMG_Click);
            // 
            // help
            // 
            this.help.Image = global::CertamenCTI.Properties.Resources.Help_icon;
            this.help.Location = new System.Drawing.Point(453, 236);
            this.help.Margin = new System.Windows.Forms.Padding(2);
            this.help.Name = "help";
            this.help.Size = new System.Drawing.Size(33, 25);
            this.help.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.help.TabIndex = 11;
            this.help.TabStop = false;
            this.help.Click += new System.EventHandler(this.help_Click);
            this.help.MouseHover += new System.EventHandler(this.help_MouseHover);
            // 
            // administracion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(643, 469);
            this.Controls.Add(this.help);
            this.Controls.Add(this.btnSubirIMG);
            this.Controls.Add(this.btnFullDelete);
            this.Controls.Add(this.btnCandidatas);
            this.Controls.Add(this.btnAgreJurado);
            this.Controls.Add(this.btnFormImprimir);
            this.Controls.Add(this.btnCtgPts);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "administracion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "administracion";
            this.Load += new System.EventHandler(this.administracion_Load);
            ((System.ComponentModel.ISupportInitialize)(this.help)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCtgPts;
        private System.Diagnostics.Process process1;
        private System.Windows.Forms.Button btnFullDelete;
        private System.Windows.Forms.Button btnCandidatas;
        private System.Windows.Forms.Button btnAgreJurado;
        private System.Windows.Forms.Button btnFormImprimir;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button btnSubirIMG;
        private System.Windows.Forms.PictureBox help;
    }
}