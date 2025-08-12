namespace IMPRIMIR
{
    partial class IMPRIMIR1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IMPRIMIR1));
            this.DtgMostrarDatosPuntos = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.btnImprimir = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.listCtgMostrar = new System.Windows.Forms.CheckedListBox();
            this.lst = new System.Windows.Forms.ListBox();
            this.btnMostrarTablas = new System.Windows.Forms.Button();
            this.lstclas = new System.Windows.Forms.ListBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.final = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.DtgMostrarDatosPuntos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnImprimir)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // DtgMostrarDatosPuntos
            // 
            this.DtgMostrarDatosPuntos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(237)))), ((int)(((byte)(235)))));
            this.DtgMostrarDatosPuntos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DtgMostrarDatosPuntos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DtgMostrarDatosPuntos.Location = new System.Drawing.Point(234, 82);
            this.DtgMostrarDatosPuntos.Name = "DtgMostrarDatosPuntos";
            this.DtgMostrarDatosPuntos.RowHeadersWidth = 62;
            this.DtgMostrarDatosPuntos.Size = new System.Drawing.Size(480, 245);
            this.DtgMostrarDatosPuntos.TabIndex = 5;
            this.DtgMostrarDatosPuntos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(80, 110);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "Imprimir";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox2.Location = new System.Drawing.Point(21, 321);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(170, 21);
            this.checkBox2.TabIndex = 14;
            this.checkBox2.Text = "Mostrar promedio total";
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // btnImprimir
            // 
            this.btnImprimir.BackColor = System.Drawing.Color.Transparent;
            this.btnImprimir.Image = ((System.Drawing.Image)(resources.GetObject("btnImprimir.Image")));
            this.btnImprimir.Location = new System.Drawing.Point(70, 77);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(91, 32);
            this.btnImprimir.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnImprimir.TabIndex = 4;
            this.btnImprimir.TabStop = false;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(31, 77);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(47, 32);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // listCtgMostrar
            // 
            this.listCtgMostrar.FormattingEnabled = true;
            this.listCtgMostrar.Items.AddRange(new object[] {
            "trajeCoreografico",
            "trajeEscolar",
            "trajeTipico",
            "trajeGala"});
            this.listCtgMostrar.Location = new System.Drawing.Point(21, 153);
            this.listCtgMostrar.Margin = new System.Windows.Forms.Padding(2);
            this.listCtgMostrar.Name = "listCtgMostrar";
            this.listCtgMostrar.Size = new System.Drawing.Size(185, 79);
            this.listCtgMostrar.TabIndex = 16;
            this.listCtgMostrar.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.listCtgMostrar_ItemCheck);
            this.listCtgMostrar.SelectedIndexChanged += new System.EventHandler(this.listCtgMostrar_SelectedIndexChanged);
            // 
            // lst
            // 
            this.lst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(237)))), ((int)(((byte)(235)))));
            this.lst.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lst.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lst.FormattingEnabled = true;
            this.lst.ItemHeight = 21;
            this.lst.Location = new System.Drawing.Point(728, 107);
            this.lst.Name = "lst";
            this.lst.Size = new System.Drawing.Size(109, 378);
            this.lst.TabIndex = 19;
            this.lst.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lst_DrawItem);
            this.lst.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // btnMostrarTablas
            // 
            this.btnMostrarTablas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(220)))), ((int)(((byte)(119)))));
            this.btnMostrarTablas.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMostrarTablas.Location = new System.Drawing.Point(21, 249);
            this.btnMostrarTablas.Name = "btnMostrarTablas";
            this.btnMostrarTablas.Size = new System.Drawing.Size(185, 34);
            this.btnMostrarTablas.TabIndex = 15;
            this.btnMostrarTablas.Text = "Mostrar tablas ";
            this.btnMostrarTablas.UseVisualStyleBackColor = false;
            this.btnMostrarTablas.Click += new System.EventHandler(this.button1_Click);
            // 
            // lstclas
            // 
            this.lstclas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(237)))), ((int)(((byte)(235)))));
            this.lstclas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstclas.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstclas.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstclas.FormattingEnabled = true;
            this.lstclas.ItemHeight = 21;
            this.lstclas.Location = new System.Drawing.Point(304, 333);
            this.lstclas.Name = "lstclas";
            this.lstclas.Size = new System.Drawing.Size(355, 105);
            this.lstclas.TabIndex = 20;
            this.lstclas.SelectedIndexChanged += new System.EventHandler(this.lstclas_SelectedIndexChanged);
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox3.Location = new System.Drawing.Point(21, 348);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(202, 21);
            this.checkBox3.TabIndex = 22;
            this.checkBox3.Text = "Desactivar puntos detallados";
            this.checkBox3.UseVisualStyleBackColor = true;
            this.checkBox3.CheckedChanged += new System.EventHandler(this.checkBox3_CheckedChanged);
            // 
            // final
            // 
            this.final.AutoSize = true;
            this.final.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.final.Location = new System.Drawing.Point(21, 371);
            this.final.Name = "final";
            this.final.Size = new System.Drawing.Size(55, 21);
            this.final.TabIndex = 23;
            this.final.Text = "Final";
            this.final.UseVisualStyleBackColor = true;
            this.final.CheckedChanged += new System.EventHandler(this.final_CheckedChanged);
            // 
            // IMPRIMIR1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(237)))), ((int)(((byte)(235)))));
            this.ClientSize = new System.Drawing.Size(856, 450);
            this.Controls.Add(this.final);
            this.Controls.Add(this.checkBox3);
            this.Controls.Add(this.lstclas);
            this.Controls.Add(this.lst);
            this.Controls.Add(this.listCtgMostrar);
            this.Controls.Add(this.btnMostrarTablas);
            this.Controls.Add(this.checkBox2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.DtgMostrarDatosPuntos);
            this.Controls.Add(this.btnImprimir);
            this.Controls.Add(this.pictureBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "IMPRIMIR1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.IMPRIMIR_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DtgMostrarDatosPuntos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnImprimir)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox btnImprimir;
        private System.Windows.Forms.DataGridView DtgMostrarDatosPuntos;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.CheckedListBox listCtgMostrar;
        private System.Windows.Forms.ListBox lst;
        private System.Windows.Forms.Button btnMostrarTablas;
        private System.Windows.Forms.ListBox lstclas;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.CheckBox final;
    }
}