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
using CertamenCTI.Formularios;

namespace CertamenCTI.Clases.Clases_Propiedades
{
    class Modific_Inicio
    {
        public static readonly Color celeste_palido = Color.FromArgb(111, 165, 246);
        public static readonly Color azul_oscuro = Color.FromArgb(19, 27, 116);
        public static readonly Color amarillo = Color.FromArgb(238, 186, 30);
        public static readonly Color celeste_acua = Color.FromArgb(70, 207, 220);
        public static readonly Color blanco = Color.FromArgb(255, 255, 255);
        public static readonly Color negro = Color.FromArgb(0, 0, 0);
        public static readonly Color fucsia = Color.FromArgb(244, 83, 138);
        public static readonly Color naranja = Color.FromArgb(255, 95, 0);
        public static readonly Color amarillo_palido = Color.FromArgb(246, 241, 147);
        public static readonly Color gris = Color.FromArgb(53, 55, 75);
        public static readonly Color verde = Color.FromArgb(89, 163, 137);
        public static readonly Color oscuro = Color.FromArgb(52, 73, 85);
        public static readonly Color otro_azul = Color.FromArgb(26, 48, 91);
        public static readonly Color colorRich = Color.FromArgb(21, 92, 108);

        public static readonly Color rosa = Color.FromArgb(169, 68, 56);
        public static readonly Color cafe_palido = Color.FromArgb(174, 115, 77);
        public static readonly Color beige = Color.FromArgb(234, 209, 150);
        public static readonly Color cafeson = Color.FromArgb(94, 20, 2);


        public static readonly Color azulado = Color.FromArgb(0, 14, 41);
        public static readonly Color moradop = Color.FromArgb(46, 37, 66);

        public static void propiedad_form_inicio(Form name_form)
        {
            Image imagenDeFondo = Resources.fondo_sistema;
            name_form.BackgroundImage = imagenDeFondo;
            // Ajustar la forma en que la imagen se muestra en el fondo
            name_form.BackgroundImageLayout = ImageLayout.Stretch;
        }

        public static void propiedad_portadas(Form form)
        {
            Image imagenDeFondo = Resources.fondo_sistema__1_;
            form.BackgroundImage = imagenDeFondo;
            // Ajustar la forma en que la imagen se muestra en el fondo
            form.BackgroundImageLayout = ImageLayout.Stretch;
        }

        public static void propiedad_paneles_inicio(Panel panel_aspectos, Panel panel_candidata)
        {
            Image fondoPanel = Resources.panel_blue;

            panel_aspectos.BackColor = Color.Transparent;
            panel_candidata.BackgroundImage = fondoPanel;
            panel_candidata.BackColor = Color.Transparent;
            panel_candidata.BackgroundImageLayout = ImageLayout.Stretch;

            panel_aspectos.Location = new Point(-100, 100);
            panel_candidata.Location = new Point(890, 100);



        }
        public static void propiedad_Label_ctg_inicio(Label label_ctg,
       Label lbAspecto1, Label lbAspecto2, Label lbAspecto3, Label lbAspecto4, Label lbAspecto5, Label lbCandidata, Label lbNOjurado,
       Label lbr1, Label lbr2, Label lbr3, Label lbr4, Label lbr5)
        {
            Font fuente_categoria = new Font("Gadugi", 30);
            Font fuente_Nom = new Font("Trebuchet MS", 18);
            Font fuente_aspectos = new Font("Trebuchet MS", 30);
            Font fuente_jurado = new Font("Trebuchet MS", 15);
            Font fuente_puntos = new Font("Tahoma", 20);



            label_ctg.Font = fuente_categoria;
            label_ctg.ForeColor = blanco;
            label_ctg.BackColor = Color.Transparent;
            label_ctg.Location = new Point(50, 15);
            label_ctg.Font = new System.Drawing.Font(label_ctg.Font, FontStyle.Bold);


            lbAspecto1.Font = fuente_aspectos;
            lbAspecto1.ForeColor = blanco;
            lbAspecto1.BackColor = Color.Transparent;


            lbAspecto2.Font = fuente_aspectos;
            lbAspecto2.ForeColor = blanco;
            lbAspecto2.BackColor = Color.Transparent;


            lbAspecto3.Font = fuente_aspectos;
            lbAspecto3.ForeColor = blanco;
            lbAspecto3.BackColor = Color.Transparent;

            lbAspecto4.Font = fuente_aspectos;
            lbAspecto4.ForeColor = blanco;
            lbAspecto4.BackColor = Color.Transparent;

            lbAspecto5.Font = fuente_aspectos;
            lbAspecto5.ForeColor = blanco;
            lbAspecto5.BackColor = Color.Transparent;



            lbCandidata.Font = fuente_Nom;
            lbCandidata.ForeColor = moradop;
            lbCandidata.Location = new Point(150, 20);
            lbCandidata.Font = new System.Drawing.Font(lbCandidata.Font, FontStyle.Bold);


            lbNOjurado.Font = fuente_jurado;
            lbNOjurado.ForeColor = blanco;
            lbNOjurado.BackColor = Color.Transparent;
            lbNOjurado.Location = new Point(1200, 15);


            lbr1.Font = fuente_puntos;
            lbr1.BackColor = Color.Transparent;
            lbr1.ForeColor = blanco;


            lbr2.Font = fuente_puntos;
            lbr2.BackColor = Color.Transparent;
            lbr2.ForeColor = blanco;

            lbr3.Font = fuente_puntos;
            lbr3.BackColor = Color.Transparent;
            lbr3.ForeColor = blanco;

            lbr4.Font = fuente_puntos;
            lbr4.BackColor = Color.Transparent;
            lbr4.ForeColor = blanco;

            lbr5.Font = fuente_puntos;
            lbr5.BackColor = Color.Transparent;
            lbr5.ForeColor = blanco;



        }
        public static void tituloPortada(Label titulo)
        {
            Font fuente_ctg = new Font("Segoe UI", 40);
            titulo.Font = fuente_ctg;
            titulo.ForeColor = naranja;
            titulo.BackColor = Color.Transparent;
            titulo.Font = new System.Drawing.Font(titulo.Font, FontStyle.Bold);

        }

        public static void tituloPortada2(Label titulo)
        {
            Font fuente_ctg = new Font("Segoe UI", 60);
            titulo.Font = fuente_ctg;
            titulo.ForeColor = naranja;
            titulo.BackColor = Color.Transparent;
            titulo.Font = new System.Drawing.Font(titulo.Font, FontStyle.Bold);

        }
        public static void propiedad_botonConfirmarPortada(Button btnC)
        {
            Font fuente_btn = new Font("Gadugi", 24);
            btnC.Font = fuente_btn;
            btnC.ForeColor = Color.White;
            btnC.BackColor = azulado;
            btnC.Size = new Size(400, 100);
            btnC.FlatStyle = FlatStyle.Flat;
            btnC.Location = new Point(510, 560);
            btnC.Font = new System.Drawing.Font(btnC.Font, FontStyle.Bold);


        }
        public static void propiedad_botonConfirmarPortada2(Button btnC)
        {
            Font fuente_btn = new Font("Gadugi", 24);
            btnC.Font = fuente_btn;
            btnC.ForeColor = blanco;
            btnC.BackColor = azulado;
            btnC.Size = new Size(400, 100);
            btnC.FlatStyle = FlatStyle.Flat;
            btnC.Location = new Point(510, 570);
            btnC.Font = new System.Drawing.Font(btnC.Font, FontStyle.Bold);


        }
        public static void propiedad_trackbar_inicio(TrackBar nom_track, TrackBar nom_track2, TrackBar nom_track3,
                                                        TrackBar nom_track4, TrackBar nom_track5)
        {
            nom_track.BackColor = beige;
            nom_track.Size = new Size(230, 45);

            nom_track2.BackColor = beige;
            nom_track2.Size = new Size(230, 45);

            nom_track3.BackColor = beige;
            nom_track3.Size = new Size(230, 45);

            nom_track4.BackColor = beige;
            nom_track4.Size = new Size(230, 45);

            nom_track5.BackColor = beige;
            nom_track5.Size = new Size(230, 45);


        }

        public static void propiedad_botonConfirmar(Button btnC)
        {
            Font fuente_btn = new Font("Tahoma", 14);
            btnC.Font = fuente_btn;
            btnC.ForeColor = Color.White;
            btnC.BackColor = naranja;
            btnC.Size = new Size(178, 60);
            btnC.FlatStyle = FlatStyle.Popup;
            btnC.Font = new System.Drawing.Font(btnC.Font, FontStyle.Bold);
            btnC.Location = new Point(580, 590);
        }
        public static void propiedad_richCTG(RichTextBox name_rich)
        {
            Font fuente_rich = new Font("Comic Sans MS", 40);
            name_rich.BackColor = azulado;
            name_rich.Font = fuente_rich;
            name_rich.ForeColor = Color.White;
        }

        public static void propiedad_logo(PictureBox name_logo, PictureBox image)
        {
            name_logo.BackColor = Color.Transparent;
            name_logo.Size = new Size(210, 210);
            name_logo.Location = new Point(150, 350);
            image.Location = new Point(120, 110);
            image.BorderStyle = BorderStyle.None;
        }
    }
}

