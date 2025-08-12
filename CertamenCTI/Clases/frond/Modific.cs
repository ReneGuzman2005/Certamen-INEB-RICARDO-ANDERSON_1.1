using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Net;
using System.Windows.Forms;
using System.Media;
using System.ComponentModel;
using System.Reflection;
using System.IO;
using MySql.Data.MySqlClient;
using System.Drawing;
using CertamenCTI.Properties;
using System.Runtime.CompilerServices;

namespace CertamenCTI
{
    public class Modific
    {
       
        public static readonly Color celeste_palido = Color.FromArgb(229, 235, 240);
        public static readonly Color azul_oscuro = Color.FromArgb(18, 33, 63);
        public static readonly Color amarillo = Color.FromArgb(255, 210, 63);
        public static readonly Color celeste_acua = Color.FromArgb(70, 207, 220);
        public static readonly Color blanco = Color.FromArgb(255, 255, 255);
        public static readonly Color negro = Color.FromArgb(0, 0, 0);
        public static readonly Color fucsia = Color.FromArgb(244, 83, 138);

        public static readonly Color beige = Color.FromArgb(234, 209, 150);
        public static readonly Color cafeson = Color.FromArgb(94, 20, 2);
        public static readonly Color rosa = Color.FromArgb(169, 68, 56);

        public static void propiedad_form_login(System.Windows.Forms.Form Form1)
        {
            Image imagenDeFondo = Resources.login_belleza;
            Form1.BackgroundImage = imagenDeFondo;

            // Ajustar la forma en que la imagen se muestra en el fondo
            Form1.BackgroundImageLayout = ImageLayout.Stretch;
            Form1.BackColor = Color.FromArgb(229, 235, 240);
            Form1.Size = new Size(626, 390); // ancho y largo del formulario
            Form1.StartPosition = FormStartPosition.CenterScreen;
        }

        public static void propiedad_Label(Label label_señoritaCTI)
        {
            Font nuevaFuente = new Font("Gabriola", 37);

            label_señoritaCTI.Visible = false;
           
        }

        public static void insertar_logos(Form formulario)
        {
            
            PictureBox pbx_cerrar = new PictureBox();
    
            Image imagenDeFondo_logo = Resources.CORONA_F;
            Image imagenDeFondo_cerrar = Resources.cruz;

            pbx_cerrar.Location = new Point(600, 10);
            pbx_cerrar.Size = new Size(13, 13);
            pbx_cerrar.Image = imagenDeFondo_cerrar;
            pbx_cerrar.SizeMode = PictureBoxSizeMode.Zoom;
            pbx_cerrar.BackColor = Color.Transparent;

            formulario.Controls.Add(pbx_cerrar);
            pbx_cerrar.Click += cerrar_programa;
         
        }

        private static void cerrar_programa(object sender, EventArgs e)
        {
            // Cerrar la aplicación
            Application.Exit();
        }


        public static void propiedad_txt_usuario(TextBox txt_user)
        {
            Font fuente_txtuser = new Font("Segoe Print", 10);
            txt_user.ForeColor = cafeson;
            txt_user.BackColor = beige;
            txt_user.Font = fuente_txtuser;
            txt_user.Location = new Point(220, 200);
            txt_user.Size = new Size(178, 29);
            txt_user.Text = "Usuario";
            txt_user.BorderStyle = BorderStyle.None;
        }

        public static void propiedad_txt_contra(TextBox txt_contra)
        {
            Font fuente_txtuser = new Font("Segoe Print", 10);
            txt_contra.ForeColor = cafeson;
            txt_contra.BackColor = beige;
            txt_contra.Font = fuente_txtuser;
            txt_contra.Location = new Point(220, 240);
            txt_contra.Size = new Size(178, 29);
            txt_contra.Text = "Contraseña";
            txt_contra.BorderStyle = BorderStyle.None;
        }

        public static void crear_panel(Form nombre_form)
        {
            Panel panel_user = new Panel();
            Panel panel_contra = new Panel();

            panel_user.BackColor = rosa;
            panel_user.Size = new Size (178, 3);
            panel_user.Location = new Point(221, 225);
            panel_contra.BackColor = rosa;
            panel_contra.Size = new Size(178, 3);
            panel_contra.Location = new Point(221, 265);

            nombre_form.Controls.Add(panel_user);
            nombre_form.Controls.Add(panel_contra);

        }

        public static void propiedad_botonEntrar(Button btnEntrar)
        {
            Font fuente_btn = new Font("HP Simplified Hans", 14);
            btnEntrar.Font = fuente_btn;
            btnEntrar.ForeColor = blanco;
            btnEntrar.BackColor = rosa;
            btnEntrar.Size = new Size (178, 30);
            btnEntrar.Location = new Point(222, 280);
            btnEntrar.FlatStyle = FlatStyle.Popup;
            btnEntrar.Font = new System.Drawing.Font(btnEntrar.Font, FontStyle.Bold);

        }

    }
}
