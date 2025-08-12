
namespace CertamenCTI.Formularios
{
    partial class FormPuntos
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
            this.dtgPts = new System.Windows.Forms.DataGridView();
            this.NombreTblas = new System.Windows.Forms.CheckedListBox();
            this.btnCargar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dtgPts)).BeginInit();
            this.SuspendLayout();
            // 
            // dtgPts
            // 
            this.dtgPts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgPts.Location = new System.Drawing.Point(169, 67);
            this.dtgPts.Margin = new System.Windows.Forms.Padding(2);
            this.dtgPts.Name = "dtgPts";
            this.dtgPts.RowHeadersWidth = 62;
            this.dtgPts.RowTemplate.Height = 28;
            this.dtgPts.Size = new System.Drawing.Size(570, 296);
            this.dtgPts.TabIndex = 0;
            this.dtgPts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgPts_CellContentClick);
            // 
            // NombreTblas
            // 
            this.NombreTblas.BackColor = System.Drawing.SystemColors.Control;
            this.NombreTblas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.NombreTblas.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NombreTblas.FormattingEnabled = true;
            this.NombreTblas.Items.AddRange(new object[] {
            "fantasia",
            "deportes",
            "preguntaFinal",
            "trajeNoche",
            "vestidoCasual",
            "trajeEpoca"});
            this.NombreTblas.Location = new System.Drawing.Point(31, 105);
            this.NombreTblas.Margin = new System.Windows.Forms.Padding(2);
            this.NombreTblas.Name = "NombreTblas";
            this.NombreTblas.Size = new System.Drawing.Size(137, 114);
            this.NombreTblas.TabIndex = 7;
            this.NombreTblas.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.NombreTblas_ItemCheck);
            this.NombreTblas.SelectedIndexChanged += new System.EventHandler(this.checkedListBox1_SelectedIndexChanged);
            // 
            // btnCargar
            // 
            this.btnCargar.Location = new System.Drawing.Point(51, 234);
            this.btnCargar.Margin = new System.Windows.Forms.Padding(2);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(65, 36);
            this.btnCargar.TabIndex = 8;
            this.btnCargar.Text = "Cargar";
            this.btnCargar.UseVisualStyleBackColor = true;
            this.btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
            // 
            // FormPuntos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(805, 426);
            this.Controls.Add(this.btnCargar);
            this.Controls.Add(this.NombreTblas);
            this.Controls.Add(this.dtgPts);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormPuntos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Puntos Aspectos";
            this.Load += new System.EventHandler(this.FormPuntos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgPts)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dtgPts;
        private System.Windows.Forms.CheckedListBox NombreTblas;
        private System.Windows.Forms.Button btnCargar;
    }
}