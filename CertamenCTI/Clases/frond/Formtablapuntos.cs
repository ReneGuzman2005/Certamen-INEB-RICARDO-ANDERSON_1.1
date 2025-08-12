using CertamenCTI.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CertamenCTI.Clases
{
    internal class Formtablapuntos
    {
        public static readonly Color celeste_palido = Color.FromArgb(229, 235, 240);
        public static readonly Color azul_oscuro = Color.FromArgb(18, 33, 63);
        public static readonly Color amarillo = Color.FromArgb(255, 210, 63);
        public static readonly Color celeste_acua = Color.FromArgb(70, 207, 220);
        public static readonly Color blanco = Color.FromArgb(255, 255, 255);
        public static readonly Color negro = Color.FromArgb(0, 0, 0);


        public static void Colors(Button button1)
        {
            Font cambio = new Font("HP Simplified Hans", 12);

            button1.BackColor = azul_oscuro;
            button1.ForeColor = blanco;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = cambio;
        }
        public static void listcolors(CheckedListBox checkedListBox3)
        {
            Font cambio = new Font("HP Simplified Hans", 11);

            checkedListBox3.BackColor = celeste_palido;
            checkedListBox3.ForeColor = azul_oscuro;
            checkedListBox3.Font = cambio;
        }

        public static void cambiosform(Form fondo)
        {
            Image fondoform = Resources.fondo_forms;
            fondo.BackgroundImage = fondoform;
            fondo.BackgroundImageLayout = ImageLayout.Stretch;
            fondo.FormBorderStyle = FormBorderStyle.None;
        }
        public static void insert_control(Form formulario)
        {
            PictureBox pbxminimizar = new PictureBox();
            PictureBox pbxcerrar = new PictureBox();

            Image imagencerrar = Resources.equis_verde;
            Image imagenminizar = Resources.menos__1_;

            pbxminimizar.Location = new Point(715, 6);
            pbxminimizar.Size = new Size(15, 15);
            pbxminimizar.Image = imagenminizar;
            pbxminimizar.SizeMode = PictureBoxSizeMode.Zoom;
            pbxminimizar.BackColor = Color.Transparent;

            pbxcerrar.Location = new Point(750, 6);
            pbxcerrar.Size = new Size(14, 14);
            pbxcerrar.Image = imagencerrar;
            pbxcerrar.SizeMode = PictureBoxSizeMode.Zoom;
            pbxcerrar.BackColor = Color.Transparent;

            formulario.Controls.Add(pbxminimizar);
            formulario.Controls.Add(pbxcerrar);
            pbxcerrar.Click += cerrar_programa;
            pbxminimizar.Click += minimizar_programa;
        }
        public static void cerrar_programa(object sender, EventArgs e)
        {
            Application.Exit();
        }
        public static void minimizar_programa(object sender, EventArgs e)
        {
            if (sender is PictureBox pictureBox)
            {
                Form form = pictureBox.FindForm();
                if (form != null)
                {
                    form.WindowState = FormWindowState.Minimized;
                }
            }
        }
        public static void cambiareditado(DataGridView nom_tabla)
        {
            Font letratabla = new Font("HP Simplified Hans", 12); //establecer tipo de letra y tamaño
            Font letratablacabeza = new Font("HP Simplified Hans", 12); //establecer tipo de letra y tamaño

            nom_tabla.BackgroundColor = celeste_palido; //fondo de la tabla
            nom_tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing; //permitir aumentar el tamallo de la cabecera
            nom_tabla.EnableHeadersVisualStyles = false; //permitir editar la tabla
            nom_tabla.BorderStyle = BorderStyle.None;// quitar bordes de la tabla


            nom_tabla.DefaultCellStyle.ForeColor = azul_oscuro; //color del texto de las casillas
            nom_tabla.DefaultCellStyle.BackColor = celeste_palido; // color para las casillas
            nom_tabla.DefaultCellStyle.Font = letratabla; // establecer el tipo de letra a las casillas
            nom_tabla.DefaultCellStyle.SelectionBackColor = celeste_acua; // al seleccionar las casillas se le asigna un color
            nom_tabla.DefaultCellStyle.SelectionForeColor = Color.White; // al seleccionar las casillas el texto cambia de color
            nom_tabla.GridColor = Color.Black; //dar color a las lineas de la tabla


            nom_tabla.ColumnHeadersDefaultCellStyle.BackColor = azul_oscuro; //dar color a los encabezados
            nom_tabla.ColumnHeadersDefaultCellStyle.ForeColor = blanco; //color de texto de los encabezados
            nom_tabla.ColumnHeadersDefaultCellStyle.Font = letratablacabeza; //tipo de fuente de los encabezados
            nom_tabla.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; //centrar texto de los encabezados

            nom_tabla.RowHeadersVisible = false; //dejar de ver la columna extra de la izquierda
            nom_tabla.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; //hacer que todo el texto sea visible en la cabecera
            nom_tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;//hacer que todo el texto sea visible en las casillas

        }
    }
}
