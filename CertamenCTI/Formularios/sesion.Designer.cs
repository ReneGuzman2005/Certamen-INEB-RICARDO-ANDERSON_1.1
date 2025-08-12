
namespace CertamenCTI
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.btnEntrar = new System.Windows.Forms.Button();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.txtPasword = new System.Windows.Forms.TextBox();
            this.tiempoCerrado = new System.Windows.Forms.Timer(this.components);
            this.label_señoritaCTI = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnEntrar
            // 
            this.btnEntrar.Location = new System.Drawing.Point(193, 228);
            this.btnEntrar.Margin = new System.Windows.Forms.Padding(2);
            this.btnEntrar.Name = "btnEntrar";
            this.btnEntrar.Size = new System.Drawing.Size(81, 26);
            this.btnEntrar.TabIndex = 7;
            this.btnEntrar.Text = "Entrar";
            this.btnEntrar.UseVisualStyleBackColor = true;
            this.btnEntrar.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtUser
            // 
            this.txtUser.Location = new System.Drawing.Point(184, 144);
            this.txtUser.Margin = new System.Windows.Forms.Padding(2);
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new System.Drawing.Size(107, 20);
            this.txtUser.TabIndex = 8;
            this.txtUser.Click += new System.EventHandler(this.txtUser_Click);
            this.txtUser.Leave += new System.EventHandler(this.txtUser_Leave);
            // 
            // txtPasword
            // 
            this.txtPasword.Location = new System.Drawing.Point(184, 179);
            this.txtPasword.Margin = new System.Windows.Forms.Padding(2);
            this.txtPasword.Name = "txtPasword";
            this.txtPasword.Size = new System.Drawing.Size(107, 20);
            this.txtPasword.TabIndex = 9;
            this.txtPasword.Click += new System.EventHandler(this.txtPasword_Click);
            this.txtPasword.Leave += new System.EventHandler(this.txtPasword_Leave);
            // 
            // tiempoCerrado
            // 
            this.tiempoCerrado.Interval = 1000;
            // 
            // label_señoritaCTI
            // 
            this.label_señoritaCTI.AutoSize = true;
            this.label_señoritaCTI.Font = new System.Drawing.Font("Microsoft Sans Serif", 34F);
            this.label_señoritaCTI.Location = new System.Drawing.Point(175, 69);
            this.label_señoritaCTI.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label_señoritaCTI.Name = "label_señoritaCTI";
            this.label_señoritaCTI.Size = new System.Drawing.Size(137, 53);
            this.label_señoritaCTI.TabIndex = 10;
            this.label_señoritaCTI.Text = "Login";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(533, 292);
            this.Controls.Add(this.label_señoritaCTI);
            this.Controls.Add(this.txtPasword);
            this.Controls.Add(this.txtUser);
            this.Controls.Add(this.btnEntrar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sesion";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnEntrar;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.TextBox txtPasword;
        private System.Windows.Forms.Timer tiempoCerrado;
        private System.Windows.Forms.Label label_señoritaCTI;
    }
}

