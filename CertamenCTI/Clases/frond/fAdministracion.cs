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
    public class fAdministracion
    {
        public static readonly Color Azul_Marino = Color.FromArgb(45, 50, 80);
        public static readonly Color blanco = Color.FromArgb(251, 249, 241);
        public static readonly Color Azul_Fuerte = Color.FromArgb(18, 33, 63);
        public static readonly Color turquesa = Color.FromArgb(70, 207, 220);
        public static readonly Color turquesa_Fuerte = Color.FromArgb(140, 185, 189);
        public static readonly Color negro = Color.FromArgb(0, 0, 0);
        public static readonly Color turquesa1 = Color.FromArgb(9, 160, 171);
        public static readonly Color naranja = Color.FromArgb(247, 206, 76);
        public static readonly Color azul2 = Color.FromArgb(31, 90, 138);
        public static readonly Color gris = Color.FromArgb(115, 115, 115);
        public static readonly Color amarillo = Color.FromArgb(255, 210, 63);
        public static readonly Color otro_Azul = Color.FromArgb(44, 69, 133);
        public static readonly Color otro_acua = Color.FromArgb(66, 152, 153);
        public static readonly Color rojo_rosa = Color.FromArgb(208, 72, 72);

        public static void Aplicarcolores(Button button1, Button button2, Button button3, Button button5, Button button6, Button button7)
        {
            Font cambio = new Font("HP Simplified Hans", 9);

            button1.BackColor = turquesa1;
            button1.ForeColor = blanco;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = cambio;
            button1.Size = new Size(120, 40);

            button2.BackColor = turquesa1;
            button2.ForeColor = blanco;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = cambio;
            button2.Size = new Size(120, 40);

            button3.BackColor = turquesa1;
            button3.ForeColor = blanco;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = cambio;
            button3.Size = new Size(120, 40);



            button5.BackColor = otro_Azul;
            button5.ForeColor = blanco;
            button5.FlatStyle = FlatStyle.Popup;
            button5.Font = cambio;
            button5.Size = new Size(120, 40);

            button6.BackColor = otro_Azul;
            button6.ForeColor = blanco;
            button6.FlatStyle = FlatStyle.Popup;
            button6.Font = cambio;
            button6.Size = new Size(120, 40);

            button7.BackColor = rojo_rosa;
            button7.ForeColor = blanco;
            button7.FlatStyle = FlatStyle.Popup;
            button7.Font = cambio;
            button7.Size = new Size(120, 40);
        }
        public static void Label_color(Label label1)
        {
            Font fuente = new Font("Gabriola", 40);
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Azul_Marino;
            label1.FlatStyle = FlatStyle.Popup;
            label1.Font = fuente;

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

            pbxminimizar.Location = new Point(585, 7);
            pbxminimizar.Size = new Size(15, 15);
            pbxminimizar.Image = imagenminizar;
            pbxminimizar.SizeMode = PictureBoxSizeMode.Zoom;
            pbxminimizar.BackColor = Color.Transparent;

            pbxcerrar.Location = new Point(620, 6);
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

    }
}
