
namespace CertamenCTI.Formularios
{
    partial class formAgregarJurado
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
            this.btn_IngresarJurado = new System.Windows.Forms.Button();
            this.txtNombreJurado = new System.Windows.Forms.TextBox();
            this.DTGmotrarJurados = new System.Windows.Forms.DataGridView();
            this.help = new System.Windows.Forms.PictureBox();
            this.lbText = new System.Windows.Forms.Label();
            this.checkBoxAdmin = new System.Windows.Forms.CheckBox();
            this.txtContrasena = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DTGmotrarJurados)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.help)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_IngresarJurado
            // 
            this.btn_IngresarJurado.Location = new System.Drawing.Point(183, 244);
            this.btn_IngresarJurado.Margin = new System.Windows.Forms.Padding(2);
            this.btn_IngresarJurado.Name = "btn_IngresarJurado";
            this.btn_IngresarJurado.Size = new System.Drawing.Size(75, 39);
            this.btn_IngresarJurado.TabIndex = 0;
            this.btn_IngresarJurado.Text = "Ingresar jurado";
            this.btn_IngresarJurado.UseVisualStyleBackColor = true;
            this.btn_IngresarJurado.Click += new System.EventHandler(this.btn_IngresarJurado_Click);
            // 
            // txtNombreJurado
            // 
            this.txtNombreJurado.Location = new System.Drawing.Point(159, 132);
            this.txtNombreJurado.Margin = new System.Windows.Forms.Padding(2);
            this.txtNombreJurado.Name = "txtNombreJurado";
            this.txtNombreJurado.Size = new System.Drawing.Size(148, 20);
            this.txtNombreJurado.TabIndex = 1;
            this.txtNombreJurado.TextChanged += new System.EventHandler(this.txtNombreJurado_TextChanged);
            // 
            // DTGmotrarJurados
            // 
            this.DTGmotrarJurados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DTGmotrarJurados.Location = new System.Drawing.Point(350, 105);
            this.DTGmotrarJurados.Margin = new System.Windows.Forms.Padding(2);
            this.DTGmotrarJurados.Name = "DTGmotrarJurados";
            this.DTGmotrarJurados.RowHeadersWidth = 62;
            this.DTGmotrarJurados.RowTemplate.Height = 28;
            this.DTGmotrarJurados.Size = new System.Drawing.Size(285, 280);
            this.DTGmotrarJurados.TabIndex = 2;
            // 
            // help
            // 
            this.help.Image = global::CertamenCTI.Properties.Resources.Help_icon;
            this.help.Location = new System.Drawing.Point(269, 251);
            this.help.Margin = new System.Windows.Forms.Padding(2);
            this.help.Name = "help";
            this.help.Size = new System.Drawing.Size(33, 25);
            this.help.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.help.TabIndex = 9;
            this.help.TabStop = false;
            this.help.Click += new System.EventHandler(this.help_Click);
            this.help.MouseHover += new System.EventHandler(this.help_MouseHover);
            // 
            // lbText
            // 
            this.lbText.AutoSize = true;
            this.lbText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lbText.Location = new System.Drawing.Point(156, 105);
            this.lbText.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbText.Name = "lbText";
            this.lbText.Size = new System.Drawing.Size(146, 20);
            this.lbText.TabIndex = 10;
            this.lbText.Text = "Nombre Del Jurado";
            // 
            // checkBoxAdmin
            // 
            this.checkBoxAdmin.AutoSize = true;
            this.checkBoxAdmin.Enabled = false;
            this.checkBoxAdmin.Location = new System.Drawing.Point(180, 315);
            this.checkBoxAdmin.Margin = new System.Windows.Forms.Padding(2);
            this.checkBoxAdmin.Name = "checkBoxAdmin";
            this.checkBoxAdmin.Size = new System.Drawing.Size(94, 17);
            this.checkBoxAdmin.TabIndex = 11;
            this.checkBoxAdmin.Text = "Agregar admin";
            this.checkBoxAdmin.UseVisualStyleBackColor = true;
            this.checkBoxAdmin.Visible = false;
            this.checkBoxAdmin.CheckedChanged += new System.EventHandler(this.checkBoxAdmin_CheckedChanged);
            // 
            // txtContrasena
            // 
            this.txtContrasena.Location = new System.Drawing.Point(159, 195);
            this.txtContrasena.Margin = new System.Windows.Forms.Padding(2);
            this.txtContrasena.Name = "txtContrasena";
            this.txtContrasena.Size = new System.Drawing.Size(148, 20);
            this.txtContrasena.TabIndex = 12;
            this.txtContrasena.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label1.Location = new System.Drawing.Point(159, 167);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 20);
            this.label1.TabIndex = 13;
            this.label1.Text = "Contraseña";
            // 
            // formAgregarJurado
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(714, 404);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtContrasena);
            this.Controls.Add(this.checkBoxAdmin);
            this.Controls.Add(this.lbText);
            this.Controls.Add(this.help);
            this.Controls.Add(this.DTGmotrarJurados);
            this.Controls.Add(this.txtNombreJurado);
            this.Controls.Add(this.btn_IngresarJurado);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "formAgregarJurado";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Agregar Jurado";
            this.Load += new System.EventHandler(this.formAgregarJurado_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DTGmotrarJurados)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.help)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_IngresarJurado;
        private System.Windows.Forms.TextBox txtNombreJurado;
        private System.Windows.Forms.DataGridView DTGmotrarJurados;
        private System.Windows.Forms.PictureBox help;
        private System.Windows.Forms.Label lbText;
        private System.Windows.Forms.CheckBox checkBoxAdmin;
        private System.Windows.Forms.TextBox txtContrasena;
        private System.Windows.Forms.Label label1;
    }
}