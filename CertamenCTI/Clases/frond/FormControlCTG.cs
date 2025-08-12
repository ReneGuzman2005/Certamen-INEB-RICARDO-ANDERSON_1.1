using CertamenCTI.Properties;
using Org.BouncyCastle.Tls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CertamenCTI.Clases
{
    public static class FormControlCTG
    {
     
        public static readonly Color celeste_palido = Color.FromArgb(229, 235, 240);
        public static readonly Color azul_oscuro = Color.FromArgb(18, 33, 63);
        public static readonly Color amarillo = Color.FromArgb(255, 210, 63);
        public static readonly Color celeste_acua = Color.FromArgb(70, 207, 220);
        public static readonly Color blanco = Color.FromArgb(255, 255, 255);
        public static readonly Color negro = Color.FromArgb(0, 0, 0);


        public static void Aplicarcolores(Button button1, Button button2, Button button3)
        {
            Font cambio = new Font("HP Simplified Hans", 9);

            button1.BackColor = azul_oscuro;
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = cambio;

            button2.BackColor = azul_oscuro;
            button2.ForeColor = Color.White;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = cambio;

            button3.BackColor = azul_oscuro;
            button3.ForeColor = Color.White;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = cambio;

        }

        public static void Aplicarlabel(Label label1, Label label2, Label label3, Label label4)
        {
            Font fuente = new Font ("Gabriola", 26);
            Font lab = new Font("Gabriola", 16);
            Font cap = new Font("Gabriola", 16);
            
            label1.BackColor = Color.Transparent;
            label1.ForeColor = azul_oscuro;
            label1.FlatStyle = FlatStyle.Popup;
            label1.Font = fuente;

            label2.BackColor = Color.Transparent;
            label2.ForeColor = azul_oscuro;
            label2.FlatStyle = FlatStyle.Popup;
            label2.Font = fuente;

            label3.BackColor = Color.Transparent;
            label3.ForeColor = azul_oscuro;
            label3.FlatStyle = FlatStyle.Popup;
            label3.Font = lab;

            label4.BackColor = Color.Transparent;
            label4.ForeColor = azul_oscuro;
            label4.FlatStyle = FlatStyle.Popup;
            label4.Font = cap;

        }


        public static void color_txt(TextBox textBox1)
        {
            Font cambio = new Font("HP Simplified Hans", 10);

            textBox1.BackColor = blanco;
            textBox1.ForeColor = azul_oscuro;
            textBox1.Font = cambio;

           
        }

        public static void menu_listado(ComboBox comboBox1)
        {
            Font cambio = new Font("HP Simplified Hans", 10);

            comboBox1.BackColor = blanco;
            comboBox1.ForeColor = azul_oscuro;
            comboBox1.Font = cambio;


        }

        public static void cambiosformulario(Form fondo)
        {
            Image fondoform = Resources.fondo_forms;
            fondo.BackgroundImage = fondoform;
            fondo.BackgroundImageLayout = ImageLayout.Stretch;
            fondo.FormBorderStyle = FormBorderStyle.None;
        }
        public static void insertar_controles(Form formulario)
        {
            PictureBox pbxminimizar = new PictureBox();
            PictureBox pbxcerrar = new PictureBox();

            Image imagencerrar = Resources.equis_verde;
            Image imagenminizar = Resources.menos__1_;

            pbxminimizar.Location= new Point(790,7);
            pbxminimizar.Size = new Size(15,15);
            pbxminimizar.Image = imagenminizar;
            pbxminimizar.SizeMode=PictureBoxSizeMode.Zoom;
            pbxminimizar.BackColor = Color.Transparent;

            pbxcerrar.Location = new Point(820, 7);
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
        public static void editar(DataGridView nom_tabla)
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

