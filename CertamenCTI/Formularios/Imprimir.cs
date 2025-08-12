using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
using System.Drawing.Printing;
using CertamenCTI.Formularios;
using MySql.Data.MySqlClient;
using static CertamenCTI.VariosOtros;
using Org.BouncyCastle.Pqc.Crypto.Lms;
using System.Data.Common;
using System.Security.Cryptography;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using CertamenCTI.Clases;
using System.Windows.Forms.VisualStyles;
using System.IO;

namespace IMPRIMIR
{
    public partial class IMPRIMIR1 : Form
    {
        CertamenCTI.VariosOtros cargarTabla = new CertamenCTI.VariosOtros();
        contadorCategoriasSql CantAsp = new contadorCategoriasSql();

        Dictionary<string, double> sumaPromediosPorCandidata = new Dictionary<string, double>();
        private bool lstclasVisible = false;

        public IMPRIMIR1()
        {
            InitializeComponent();

            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
            listCtgMostrar.ItemCheck += listCtgMostrar_ItemCheck;
           

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        int X = 0;
        int Y = 0;
        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                X = e.X;
                Y = e.Y;
            }
            else
            {
                Left = Left + (e.X - X);
                Top = Top + (e.Y - Y);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form formulario = new administracion();
            formulario.Show();
        }

        private void IMPRIMIR_Load(object sender, EventArgs e)
        {
            checkBox3.CheckedChanged += checkBox3_CheckedChanged;
            listCtgMostrar.SelectionMode = SelectionMode.One;
            listCtgMostrar.ItemCheck += listCtgMostrar_ItemCheck;

            FormImprimir.colorbtn(btnMostrarTablas);
            FormImprimir.colorcheckbox(checkBox2);
            FormImprimir.colorchecklist(listCtgMostrar);
            FormImprimir.listbox(lstclas);
            FormImprimir.color_listbox(lst);
            FormImprimir.cambios(this);
            FormImprimir.controles(this);
            FormImprimir.cambiar(DtgMostrarDatosPuntos);
            FormImprimir.fondo_picture(pictureBox2);

        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            PrintDocument documento = new PrintDocument();
            documento.DefaultPageSettings.PaperSize = new PaperSize("Letter", 850, 1100);
            documento.DefaultPageSettings.Margins = new Margins(5, 5, 5, 5);
            documento.PrintPage += new PrintPageEventHandler(Documento_PrintPage);
            PrintPreviewDialog vistaPrevia = new PrintPreviewDialog();
            vistaPrevia.Document = documento;
            vistaPrevia.ShowDialog();

        }
        public void Documento_PrintPage(object sender, PrintPageEventArgs e)
        {
            string rutaImagen = Path.Combine(Application.StartupPath, @"C:\chamelco_2,0\Certamen-chamelco_señorita_1.9\CertamenCTI\Clases\IMPIMG.jpg");

            if (File.Exists(rutaImagen))
            {
                Image imagenFondo = Image.FromFile(rutaImagen);
                e.Graphics.DrawImage(imagenFondo, e.MarginBounds);
            }
            else
            {
                MessageBox.Show("La imagen no se encuentra en la ruta especificada.");
            }

            Font fuente = new Font("Arial", 10);
            SolidBrush pincel = new SolidBrush(Color.Black);

            int margenIzquierdo = 50;
            int espacioEntreLineas = 20;
            int alturaLinea = 15;
            int anchoColumna = 100;
            int numeroColumnas = DtgMostrarDatosPuntos.Columns.Count;

            int totalLineas = DtgMostrarDatosPuntos.Rows.Count + lst.Items.Count + 1;
            int alturaTotalContenido = totalLineas * espacioEntreLineas;

            int margenSuperior = (e.MarginBounds.Height - alturaTotalContenido) / 2 + e.MarginBounds.Top;

            int espacioDisponible = e.MarginBounds.Height;

            int margenSuperiorInicial = (espacioDisponible - alturaTotalContenido) / 2 + e.MarginBounds.Top;
            if (alturaTotalContenido < espacioDisponible)
            {
                margenSuperiorInicial = (espacioDisponible - alturaTotalContenido) / 2 + e.MarginBounds.Top;
            }

            int anchoTotalDGV = numeroColumnas * anchoColumna;
            int inicioListBox = margenIzquierdo + anchoTotalDGV + 20;

            int alturaTitulo = margenSuperiorInicial - espacioEntreLineas;

            // Eliminar líneas de diferenciación del DataGridView
            DtgMostrarDatosPuntos.AdvancedCellBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None;

            if (!checkBox3.Checked)
            {
                for (int j = 0; j < DtgMostrarDatosPuntos.Columns.Count; j++)
                {
                    string tituloColumna = DtgMostrarDatosPuntos.Columns[j].HeaderText;
                    if (j == 0)
                    {
                        tituloColumna = "Jurado";
                    }
                    e.Graphics.DrawString(tituloColumna, fuente, pincel, margenIzquierdo + (j * anchoColumna), alturaTitulo);
                }

                int altura = margenSuperiorInicial;

                for (int i = 0; i < DtgMostrarDatosPuntos.Rows.Count; i++)
                {
                    // Eliminar líneas de diferenciación del DataGridView
                    if (i % 2 == 0)
                    {
                        // e.Graphics.FillRectangle(pincel, margenIzquierdo, altura, anchoTotalDGV, alturaLinea + 5);
                    }

                    for (int j = 0; j < DtgMostrarDatosPuntos.Columns.Count; j++)
                    {
                        if (DtgMostrarDatosPuntos.Rows[i].Cells[j].Value != null)
                        {
                            e.Graphics.DrawString(DtgMostrarDatosPuntos.Rows[i].Cells[j].Value.ToString(), fuente, pincel, margenIzquierdo + (j * anchoColumna), altura);
                        }
                    }
                    altura += espacioEntreLineas;
                }
            }

            Font fuenteTitulo = new Font("Arial", 36, FontStyle.Bold);
            SizeF tamanoTitulo = e.Graphics.MeasureString("\n\n", fuenteTitulo);
            int posXlstclasTitulo = (int)((e.MarginBounds.Width - tamanoTitulo.Width) / 2);
            int posYlstclasTitulo = margenSuperior - (int)tamanoTitulo.Height - 240; // Posición vertical sobre lstclas
            e.Graphics.DrawString("\n\n", fuenteTitulo, Brushes.Black, posXlstclasTitulo, posYlstclasTitulo);

            int posXlstclas = posXlstclasTitulo;
            int posYlstclas = margenSuperior +30; // Ajustar posición vertical de lstclas

            Font fuenteLstClas = new Font("Arial", 15, FontStyle.Bold);
            int posYlstclasCentral = (e.MarginBounds.Height - alturaTotalContenido) / 2 + e.MarginBounds.Top;

            // Calcular la posición vertical centrada para lstclas
            int espacioRestante = e.MarginBounds.Bottom - posYlstclasCentral;
            posYlstclas = posYlstclasCentral - (lstclas.Items.Count * (int)fuenteLstClas.GetHeight(e.Graphics)) / 2;

            for (int i = 0; i < lstclas.Items.Count; i++)
            {
                string texto = lstclas.Items[i].ToString();
                Font fontLista = fuenteLstClas;

                if (i < 3)
                {
                    if (i % 2 == 0)
                    {
                        // e.Graphics.FillRectangle(pincel, margenIzquierdo, posYlstclas, anchoTotalDGV, alturaLinea + 5);
                    }

                    fontLista = new Font("Arial", 20, FontStyle.Bold);
                }

                SizeF tamanoTexto = e.Graphics.MeasureString(texto, fontLista);
                e.Graphics.DrawString(texto, fontLista, Brushes.Black, (e.MarginBounds.Width - tamanoTexto.Width) / 2, posYlstclas);
                posYlstclas += (int)tamanoTexto.Height + 10;
            }
        }








        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
        }






        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            string ctg = Convert.ToString(listCtgMostrar.SelectedItem);
            int CantidadAspectos = Convert.ToInt32(CantAsp.CantidadAspectos(ctg));
           
            if (checkBox2.Checked)
            {
                if (!DtgMostrarDatosPuntos.Columns.Contains("Sumatoria"))
                {
                    DataGridViewTextBoxColumn columnaPromedio = new DataGridViewTextBoxColumn();
                    columnaPromedio.HeaderText = "Sumatoria";
                    columnaPromedio.Name = "Sumatoria";
                    DtgMostrarDatosPuntos.Columns.Add(columnaPromedio);
                }

                foreach (DataGridViewRow row in DtgMostrarDatosPuntos.Rows)
                {
                    if (row.IsNewRow) continue;

                    double suma = 0;

                    for (int colIndex = 2; colIndex < row.Cells.Count; colIndex++)
                    {
                        if (row.Cells[colIndex].Value != null && double.TryParse(row.Cells[colIndex].Value.ToString(), out double valor))
                        {
                            suma += valor;
                        }
                    }

                    double promedio = suma ;

                    DataGridViewCell promedioCell = row.Cells["Sumatoria"];
                    if (promedioCell != null)
                    {
                        promedioCell.Value = promedio.ToString("N2");
                    }


                    string candidata = Convert.ToString(row.Cells["candidata"].Value);
                    if (!sumaPromediosPorCandidata.ContainsKey(candidata))
                    {
                        sumaPromediosPorCandidata[candidata] = promedio;
                    }
                    else
                    {
                        sumaPromediosPorCandidata[candidata] += promedio;
                    }
                }


                lstclas.Items.Clear();

                var candidatasOrdenadas = sumaPromediosPorCandidata.OrderByDescending(x => x.Value);

                int lugar = 1;

                foreach (var kvp in candidatasOrdenadas)
                {
                  
                     if (listCtgMostrar.Text == "trajeCoreografico")
                    {
                        string lugarClasificacion = ObtenerLugarConOrdinaltrajeCoreografico(lugar);
                        lstclas.Items.Add($"{lugarClasificacion} {kvp.Key}: {kvp.Value.ToString("N2")}");
                        lugar++;
                    }
                    else if (listCtgMostrar.Text == "trajeEscolar")
                    {
                        string lugarClasificacion = ObtenerLugarConOrdinaltrajeEscolar(lugar);
                        lstclas.Items.Add($"{lugarClasificacion} {kvp.Key}: {kvp.Value.ToString("N2")}");
                        lugar++;
                    }
                    else if (listCtgMostrar.Text == "trajeTipico")
                    {
                        string lugarClasificacion = ObtenerLugarConOrdinaltrajeTipico(lugar);
                        lstclas.Items.Add($"{lugarClasificacion} {kvp.Key}: {kvp.Value.ToString("N2")}");
                        lugar++;
                    }
                    else if (listCtgMostrar.Text == "trajeGala")
                    {
                        string lugarClasificacion = ObtenerLugarConOrdinaltrajeGala(lugar);
                        lstclas.Items.Add($"{lugarClasificacion} {kvp.Key}: {kvp.Value.ToString("N2")}");
                        lugar++;
                    }


                }
            }
            else
            {
                if (DtgMostrarDatosPuntos.Columns.Contains("Sumatoria"))
                {
                    DtgMostrarDatosPuntos.Columns.Remove("Sumatoria");
                }
            }
        }
        /*
       trajeFantasia
       trajeCoreografico
       trajeBano
       trajeGala
       */


        private string ObtenerLugarConOrdinaltrajeCoreografico(int lugar)
        {
            if (lugar == 1)
                return "       1ºPrimer lugar\n ";
            else if (lugar == 2)
                return "\n     2ºSegundo lugar\n ";
            else if (lugar == 3)
                return "\n     3ºTercer lugar\n";
            else if (lugar == 4)
                return "\n     4º Cuarto lugar\n";
            else if (lugar == 5)
                return "\n     5º Quinto lugar\n";
            else if (lugar == 6)
                return "\n     6º Sexto lugar\n";
            else if (lugar == 7)
                return "\n     7º Séptimo lugar\n";
            else
                return "\n     Lugar no especificado\n";
        }

        private string ObtenerLugarConOrdinaltrajeEscolar(int lugar)
        {
            if (lugar == 1)
                return "       1ºPrimer lugar\nSeñorita Figura\n ";
            else if (lugar == 2)
                return "\n      2ºSegundo lugar\nMejores piernas\n ";
            else if (lugar == 3)
                return "\n      3ºTercer lugar\n ";
            else if (lugar == 4)
                return "\n      4ºCuarto lugar\n ";
            else if (lugar == 5)
                return "\n      5ºQuinto lugar\n ";
            else if (lugar == 6)
                return "\n      6ºSexto lugar\n ";
            else if (lugar == 7)
                return "\n      7ºSéptimo lugar\n ";
            else
                return "\n      Lugar no especificado\n";
        }

        private string ObtenerLugarConOrdinaltrajeTipico(int lugar)
        {
            if (lugar == 1)
                return "        1º Señorita Elegancia \n ";
            else if (lugar == 2)
                return "\n      2º Señorita Simpatia\n ";
            else if (lugar == 3)
                return "\n      3º Señorita Amistad\n  ";
            else if (lugar == 4)
                return "\n      4ºCuarto lugar\n";
            else if (lugar == 5)
                return "\n      5ºQuinto lugar\n";
            else if (lugar == 6)
                return "\n      6ºSexto lugar\n";
            else if (lugar == 7)
                return "\n      7ºSéptimo lugar\n";
            else
                return "\n      Lugar no especificado\n";
        }
        private string ObtenerLugarConOrdinaltrajeGala(int lugar)
        {
            if (lugar == 1)
                return "        1º Señorita Elegancia \n ";
            else if (lugar == 2)
                return "\n      2º Señorita Simpatia\n ";
            else if (lugar == 3)
                return "\n      3º Señorita Amistad\n  ";
            else if (lugar == 4)
                return "\n      4ºCuarto lugar\n";
            else if (lugar == 5)
                return "\n      5ºQuinto lugar\n";
            else if (lugar == 6)
                return "\n      6ºSexto lugar\n";
            else if (lugar == 7)
                return "\n      7ºSéptimo lugar\n";
            else
                return "\n      Lugar no especificado\n";
        }

        private string ObtenerLugarConOrdinalFinales(int lugar)
        {
            if (lugar == 1)
                return "        1º-Nuestra Belleza Chamelco- \n";
            else if (lugar == 2)
                return "\n      2º -Señorita Deportes- \n";
            else if (lugar == 3)
                return "\n      3º -Novia del ganadero- \n ";
            else if (lugar == 4)
                return "\n      4º -Tercera finalista- \n";
            else if (lugar == 5)
                return "\n      5º Quinto lugar \n";
            else if (lugar == 6)
                return "\n      6º Sexto lugar \n";
            else if (lugar == 7)
                return "\n      7º Septimo lugar\n";
            else
                return lugar + "º";
        }

        private void button1_Click(object sender, EventArgs e)
        {

            try
            {


                List<DataTable> datosTablasSeleccionadas = new List<DataTable>();


                foreach (var item in listCtgMostrar.CheckedItems)
                {
                    string nombreTabla = item.ToString();
                    DataTable tabla = cargarTabla.cargarDatosImpresion(nombreTabla);
                    if (tabla != null)
                    {
                        datosTablasSeleccionadas.Add(tabla);
                    }
                }


                DataTable datosCombinados = new DataTable();
                foreach (var tabla in datosTablasSeleccionadas)
                {
                    datosCombinados.Merge(tabla);
                }


                DtgMostrarDatosPuntos.DataSource = datosCombinados;
                checkBox2.Checked = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listCtgMostrar_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listCtgMostrar_ItemCheck(object sender, ItemCheckEventArgs e)
        {

            if (e.NewValue == CheckState.Checked)
            {
                for (int i = 0; i < listCtgMostrar.Items.Count; ++i)
                {
                    if (i != e.Index)
                    {
                        listCtgMostrar.SetItemChecked(i, false);
                    }
                }
            }
            if (listCtgMostrar.GetItemText(listCtgMostrar.Items[e.Index]) == "preguntafinal")
            {
                
                lstclas.Visible = true;
                lstclasVisible = true;
            }
            else
            {
                
                lstclas.Visible = false;
                lstclasVisible = false;
            }
        }
    
    

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {



        }

        private void button1_Click_2(object sender, EventArgs e)
        {

        }


        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            try
            {
                if (listCtgMostrar.CheckedItems.Count > 0)
                {
                    string nombreTabla = Convert.ToString(listCtgMostrar.Text);
                    DtgMostrarDatosPuntos.DataSource = cargarTabla.cargarDatosImpresion(nombreTabla);
                }
            }
            catch (ApplicationException ex)
            {
                MessageBox.Show($"Compruebe si ha seleccionado una casilla {ex}", "Confirmar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void MostrarAviso(string mensaje)
        {
            ToolTip aviso = new ToolTip();
            aviso.ToolTipIcon = ToolTipIcon.Info;
            aviso.IsBalloon = true;
            aviso.Show(mensaje, this, this.Width / 5, this.Height / 5, 2000);
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.Control && e.KeyCode == Keys.P)
            {

                btnImprimir_Click(null, null);
            }

        }




        private void label1_Click(object sender, EventArgs e)
        {
            PrintDocument documento = new PrintDocument();
            documento.PrintPage += new PrintPageEventHandler(Documento_PrintPage);
            PrintPreviewDialog vistaPrevia = new PrintPreviewDialog();
            vistaPrevia.Document = documento;
            vistaPrevia.ShowDialog();
        }

        private void lst_DrawItem(object sender, DrawItemEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewPromedios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lstclas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
            {
                DtgMostrarDatosPuntos.Visible = false;
            }
            else
            {
                DtgMostrarDatosPuntos.Visible = true;
            }
        }

        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {
        }

        private void checkcat_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void final_CheckedChanged(object sender, EventArgs e)
        {
            if (final.Checked)
            {
                if (!DtgMostrarDatosPuntos.Columns.Contains("Sumatoria"))
                {
                    DataGridViewTextBoxColumn columnaPromedio = new DataGridViewTextBoxColumn();
                    columnaPromedio.HeaderText = "Sumatoria";
                    columnaPromedio.Name = "Sumatoria";
                    DtgMostrarDatosPuntos.Columns.Add(columnaPromedio);
                }



                lstclas.Items.Clear();

                var candidatasOrdenadas = sumaPromediosPorCandidata.OrderByDescending(x => x.Value);

                int lugar = 1;

                foreach (var kvp in candidatasOrdenadas)
                {

                   
                   
                        string lugarClasificacion = ObtenerLugarConOrdinalFinales(lugar);
                        lstclas.Items.Add($"{lugarClasificacion} {kvp.Key}: {kvp.Value.ToString("N2")}");
                        lugar++;
                    

                }
            }
            else
            {
                if (DtgMostrarDatosPuntos.Columns.Contains("Sumatoria"))
                {
                    DtgMostrarDatosPuntos.Columns.Remove("Sumatoria");
                }
            }
        }
    }
}
