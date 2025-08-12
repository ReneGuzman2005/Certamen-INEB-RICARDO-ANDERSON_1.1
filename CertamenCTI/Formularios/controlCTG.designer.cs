
namespace CertamenCTI.Formularios
{
    partial class controlpicturesCTG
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
            this.btnSubirImg = new System.Windows.Forms.Button();
            this.label_Categorias = new System.Windows.Forms.Label();
            this.help = new System.Windows.Forms.PictureBox();
            this.menuNumCandidatas = new System.Windows.Forms.ComboBox();
            this.label_numCand = new System.Windows.Forms.Label();
            this.btnSubirDescrip = new System.Windows.Forms.Button();
            this.DtgTablaNombresCandidatas = new System.Windows.Forms.DataGridView();
            this.label_cantnom = new System.Windows.Forms.Label();
            this.btnIngresarNombres = new System.Windows.Forms.Button();
            this.txtNombreCandidata = new System.Windows.Forms.TextBox();
            this.label_ContadorNombre = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.help)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DtgTablaNombresCandidatas)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSubirImg
            // 
            this.btnSubirImg.Location = new System.Drawing.Point(108, 209);
            this.btnSubirImg.Margin = new System.Windows.Forms.Padding(2);
            this.btnSubirImg.Name = "btnSubirImg";
            this.btnSubirImg.Size = new System.Drawing.Size(84, 36);
            this.btnSubirImg.TabIndex = 0;
            this.btnSubirImg.Text = "Subir Img";
            this.btnSubirImg.UseVisualStyleBackColor = true;
            this.btnSubirImg.Click += new System.EventHandler(this.btnSubirImg_Click);
            // 
            // label_Categorias
            // 
            this.label_Categorias.AutoSize = true;
            this.label_Categorias.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Categorias.Location = new System.Drawing.Point(58, 80);
            this.label_Categorias.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label_Categorias.Name = "label_Categorias";
            this.label_Categorias.Size = new System.Drawing.Size(178, 24);
            this.label_Categorias.TabIndex = 7;
            this.label_Categorias.Text = "Datos de Categorias";
            // 
            // help
            // 
            this.help.Image = global::CertamenCTI.Properties.Resources.Help_icon;
            this.help.Location = new System.Drawing.Point(131, 262);
            this.help.Margin = new System.Windows.Forms.Padding(2);
            this.help.Name = "help";
            this.help.Size = new System.Drawing.Size(33, 25);
            this.help.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.help.TabIndex = 8;
            this.help.TabStop = false;
            this.help.Click += new System.EventHandler(this.help_Click);
            this.help.MouseHover += new System.EventHandler(this.help_MouseHover);
            // 
            // menuNumCandidatas
            // 
            this.menuNumCandidatas.FormattingEnabled = true;
            this.menuNumCandidatas.Items.AddRange(new object[] {
            "4",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16"});
            this.menuNumCandidatas.Location = new System.Drawing.Point(344, 171);
            this.menuNumCandidatas.Margin = new System.Windows.Forms.Padding(2);
            this.menuNumCandidatas.Name = "menuNumCandidatas";
            this.menuNumCandidatas.Size = new System.Drawing.Size(141, 21);
            this.menuNumCandidatas.TabIndex = 11;
            this.menuNumCandidatas.SelectedIndexChanged += new System.EventHandler(this.menuNumCandidatas_SelectedIndexChanged);
            // 
            // label_numCand
            // 
            this.label_numCand.AutoSize = true;
            this.label_numCand.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label_numCand.Location = new System.Drawing.Point(336, 139);
            this.label_numCand.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label_numCand.Name = "label_numCand";
            this.label_numCand.Size = new System.Drawing.Size(144, 18);
            this.label_numCand.TabIndex = 7;
            this.label_numCand.Text = "Cantidad Candidatas";
            // 
            // btnSubirDescrip
            // 
            this.btnSubirDescrip.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSubirDescrip.Location = new System.Drawing.Point(108, 156);
            this.btnSubirDescrip.Name = "btnSubirDescrip";
            this.btnSubirDescrip.Size = new System.Drawing.Size(86, 36);
            this.btnSubirDescrip.TabIndex = 12;
            this.btnSubirDescrip.Text = "Subir Descripcion";
            this.btnSubirDescrip.UseVisualStyleBackColor = true;
            this.btnSubirDescrip.Visible = false;
            this.btnSubirDescrip.Click += new System.EventHandler(this.btnSubirDescrip_Click);
            // 
            // DtgTablaNombresCandidatas
            // 
            this.DtgTablaNombresCandidatas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DtgTablaNombresCandidatas.Location = new System.Drawing.Point(589, 80);
            this.DtgTablaNombresCandidatas.Margin = new System.Windows.Forms.Padding(2);
            this.DtgTablaNombresCandidatas.Name = "DtgTablaNombresCandidatas";
            this.DtgTablaNombresCandidatas.RowHeadersWidth = 62;
            this.DtgTablaNombresCandidatas.RowTemplate.Height = 28;
            this.DtgTablaNombresCandidatas.Size = new System.Drawing.Size(206, 287);
            this.DtgTablaNombresCandidatas.TabIndex = 13;
            // 
            // label_cantnom
            // 
            this.label_cantnom.AutoSize = true;
            this.label_cantnom.BackColor = System.Drawing.Color.Transparent;
            this.label_cantnom.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_cantnom.Location = new System.Drawing.Point(317, 82);
            this.label_cantnom.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label_cantnom.Name = "label_cantnom";
            this.label_cantnom.Size = new System.Drawing.Size(178, 24);
            this.label_cantnom.TabIndex = 14;
            this.label_cantnom.Text = "Cantidad y nombres";
            // 
            // btnIngresarNombres
            // 
            this.btnIngresarNombres.Location = new System.Drawing.Point(361, 298);
            this.btnIngresarNombres.Name = "btnIngresarNombres";
            this.btnIngresarNombres.Size = new System.Drawing.Size(86, 36);
            this.btnIngresarNombres.TabIndex = 15;
            this.btnIngresarNombres.Text = "Subir nombre";
            this.btnIngresarNombres.UseVisualStyleBackColor = true;
            this.btnIngresarNombres.Click += new System.EventHandler(this.btnIngresarNombres_Click);
            // 
            // txtNombreCandidata
            // 
            this.txtNombreCandidata.Location = new System.Drawing.Point(344, 247);
            this.txtNombreCandidata.Margin = new System.Windows.Forms.Padding(2);
            this.txtNombreCandidata.Name = "txtNombreCandidata";
            this.txtNombreCandidata.Size = new System.Drawing.Size(141, 20);
            this.txtNombreCandidata.TabIndex = 16;
            // 
            // label_ContadorNombre
            // 
            this.label_ContadorNombre.AutoSize = true;
            this.label_ContadorNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label_ContadorNombre.Location = new System.Drawing.Point(341, 207);
            this.label_ContadorNombre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label_ContadorNombre.Name = "label_ContadorNombre";
            this.label_ContadorNombre.Size = new System.Drawing.Size(74, 18);
            this.label_ContadorNombre.TabIndex = 17;
            this.label_ContadorNombre.Text = "1.Nombre";
            // 
            // controlpicturesCTG
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(849, 392);
            this.Controls.Add(this.label_ContadorNombre);
            this.Controls.Add(this.txtNombreCandidata);
            this.Controls.Add(this.btnIngresarNombres);
            this.Controls.Add(this.label_cantnom);
            this.Controls.Add(this.DtgTablaNombresCandidatas);
            this.Controls.Add(this.btnSubirDescrip);
            this.Controls.Add(this.menuNumCandidatas);
            this.Controls.Add(this.help);
            this.Controls.Add(this.label_numCand);
            this.Controls.Add(this.label_Categorias);
            this.Controls.Add(this.btnSubirImg);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "controlpicturesCTG";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "control imagenes";
            this.Load += new System.EventHandler(this.controlCTGcs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.help)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DtgTablaNombresCandidatas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSubirImg;
        private System.Windows.Forms.Label label_Categorias;
        private System.Windows.Forms.PictureBox help;
        private System.Windows.Forms.ComboBox menuNumCandidatas;
        private System.Windows.Forms.Label label_numCand;
        private System.Windows.Forms.Button btnSubirDescrip;
        private System.Windows.Forms.DataGridView DtgTablaNombresCandidatas;
        private System.Windows.Forms.Label label_cantnom;
        private System.Windows.Forms.Button btnIngresarNombres;
        private System.Windows.Forms.TextBox txtNombreCandidata;
        private System.Windows.Forms.Label label_ContadorNombre;
    }
}