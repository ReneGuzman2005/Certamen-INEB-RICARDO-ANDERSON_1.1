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
    public class ModificSemiFinal
    {
        public static readonly Color celeste_palido = Color.FromArgb(229, 235, 240);
        public static readonly Color azul_oscuro = Color.FromArgb(18, 33, 63);
        public static readonly Color amarillo = Color.FromArgb(255, 210, 63);
        public static readonly Color celeste_acua = Color.FromArgb(70, 207, 220);
        public static readonly Color blanco = Color.FromArgb(255, 255, 255);
        public static readonly Color negro = Color.FromArgb(0, 0, 0);
        public static readonly Color fucsia = Color.FromArgb(244, 83, 138);
        public static readonly Color naranja = Color.FromArgb(239, 153, 13);
        public static readonly Color amarillo_palido = Color.FromArgb(246, 241, 147);
        public static readonly Color gris = Color.FromArgb(53, 55, 75);
        public static readonly Color verde = Color.FromArgb(89, 163, 137);
        public static readonly Color oscuro = Color.FromArgb(52, 73, 85);
        public static readonly Color otro_azul = Color.FromArgb(26, 48, 91);
        public static readonly Color colorRich = Color.FromArgb(21, 92, 108);


        public static void propiedad_form_inicio(Form name_form)
        {
            Image imagenDeFondo = Resources.fondoDEFI3;
            name_form.BackgroundImage = imagenDeFondo;
            // Ajustar la forma en que la imagen se muestra en el fondo
            name_form.BackgroundImageLayout = ImageLayout.Stretch;
        }
        public static void propiedad_paneles_inicio(Panel panel_ctg2, Panel panel_aspectos2,
                                                    Panel panel_candidata2, Panel panelJurado2, Panel panel_btn2)
                                                     
        {
            Image fondoPanel = Resources.panelInfoCTI;
            panel_ctg2.BackColor = Color.Transparent; 
    
            Image fondoPanel2 = Resources.panelInfoCTI;
            panel_ctg2.BackColor = Color.Transparent;
            panel_aspectos2.BackColor = Color.Transparent;
            panel_candidata2.BackgroundImage = fondoPanel;
            panel_candidata2.BackgroundImageLayout = ImageLayout.Stretch;
            panelJurado2.BackColor = Color.Transparent;
            panel_btn2.BackColor = Color.Transparent;

            panel_candidata2.Location = new Point (790, 128);
            panel_aspectos2.Location = new Point(10, 20);
            panelJurado2.Location = new Point(1030, -60); 
            panel_ctg2.Location = new Point(240, -60);
            panel_btn2.Location = new Point(485, 650); 
            panel_btn2.Size = new Size(207, 64);

        }
        public static void propiedad_Label_ctg_inicio(Label label_ctg2,
       Label lbAspecto1s, Label lbAspecto2s, Label lbAspecto3s, Label lbAspecto4s,
       Label lbCandidata2, Label lbNOjurado2,
       Label lbr1s, Label lbr2s, Label lbr3s, Label lbr4s)
        {
            Font fuente_titulos = new Font("Gabriola", 30);
            Font fuente_subt = new Font("Gabriola", 25);
            Font fuente_t = new Font("Gabriola", 15);
            Font fuente_candidata = new Font("Gabriola", 23);
            Font fuente_ctg = new Font("Gabriola", 40);


            label_ctg2.Font = fuente_ctg;
            label_ctg2.ForeColor = blanco;
            label_ctg2.BackColor = Color.Transparent;



            lbAspecto1s.Font = fuente_titulos;
            lbAspecto1s.ForeColor = otro_azul;
            lbAspecto1s.BackColor = Color.Transparent;



            lbAspecto2s.Font = fuente_titulos;
            lbAspecto2s.ForeColor = otro_azul;
            lbAspecto2s.BackColor = Color.Transparent;


            lbAspecto3s.Font = fuente_titulos;
            lbAspecto3s.ForeColor = otro_azul;
            lbAspecto3s.BackColor = Color.Transparent;


            lbAspecto4s.Font = fuente_titulos;
            lbAspecto4s.ForeColor = otro_azul;
            lbAspecto4s.BackColor = Color.Transparent;


            lbCandidata2.Font = fuente_candidata;
            lbCandidata2.ForeColor = Color.White;

            lbNOjurado2.Font = fuente_t;
            lbNOjurado2.ForeColor = blanco;
            lbNOjurado2.BackColor = Color.Transparent;


            lbr1s.Font = fuente_subt;
            lbr1s.BackColor = celeste_palido;


            lbr2s.Font = fuente_subt;
            lbr2s.BackColor = celeste_palido;

            lbr3s.Font = fuente_subt;
            lbr3s.BackColor = celeste_palido;

            lbr4s.Font = fuente_subt;
            lbr4s.BackColor = celeste_palido;


        }

        public static void propiedad_trackbar_inicio(TrackBar nom_tracks, TrackBar nom_track2s, TrackBar nom_track3s, 
                                                     TrackBar nom_track4s)
        {
            nom_tracks.BackColor = oscuro;
            nom_tracks.Size = new Size(215, 45);

            nom_track2s.BackColor = oscuro;
            nom_track2s.Size = new Size(215, 45);

            nom_track3s.BackColor = oscuro;
            nom_track3s.Size = new Size(215, 45);

            nom_track4s.BackColor = oscuro;
            nom_track4s.Size = new Size(215, 45);
        }

        public static void propiedad_botonConfirmar(Button btnC2)
        {
            Font fuente_btn = new Font("HP Simplified Hans", 14);
            btnC2.Font = fuente_btn;
            btnC2.ForeColor = blanco;
            btnC2.BackColor = gris;
            btnC2.Size = new Size(195, 30);
            btnC2.FlatStyle = FlatStyle.Popup;

        }

        public static void propiedad_richCTG(RichTextBox name_rich2)
        {
            Font fuente_rich = new Font("Franklin Gothic", 12);
            name_rich2.BackColor = colorRich;
            name_rich2.Font = fuente_rich;
            name_rich2.ForeColor = Color.White;

        }

    }
}
