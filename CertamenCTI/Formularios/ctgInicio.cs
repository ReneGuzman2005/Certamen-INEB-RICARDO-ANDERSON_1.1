using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Linq.Expressions;
using CertamenCTI.Clases;
using CertamenCTI.Clases.Clases_Propiedades;
using CertamenCTI.Formularios.portadas;

namespace CertamenCTI.Formularios
{
    public partial class ctgInicio : Form
    {
        private TrackBar[] rangos;
        private Label[] labels;
        private Label[] labesNumRang;
        public ctgInicio()
        {
            InitializeComponent();
            rangos = new TrackBar[] { rangoPt1, rangoPt2, rangoPt3, rangoPt4, rangoPt5 };
            labels = new Label[] { lbAspecto1, lbAspecto2, lbAspecto3, lbAspecto4, lbAspecto5 };
            labesNumRang = new Label[] { RangNum1, RangNum2, RangNum3, RangNum4, RangNum5 };
        }
        
        public string ctg = "";
        private int indice = 1;
        public string nombre = Clases.NombreJurado.NombreUsuario;
        private string NombreCandidata;
        Clases.contadorCategoriasSql contador = new Clases.contadorCategoriasSql();
        Clases.insertarPuntos puntos = new Clases.insertarPuntos();
        VariosOtros cantidadCandidatas = new VariosOtros();
        Clases.contadorCategoriasSql CandtidadAspectos = new Clases.contadorCategoriasSql();


        private void Inicio_Load(object sender, EventArgs e)
        {
            label1_Click(sender, e);
            lbJuradoNom.Visible = true;
            lbJuradoNom.Visible = true;
            for (int i = 0; i < 5; i++)
            {
                rangos[i].Value = 0;

            }
            
            byte[] bitImagen = contador.obtenerImagen(indice);
            NombreCandidata = contador.NombreCandidata(indice);
            lbNombreCand.Text = NombreCandidata;
            this.WindowState = FormWindowState.Maximized;
            if (bitImagen != null)
            {
                using (MemoryStream ms = new MemoryStream(bitImagen))
                {
                    imgCandidata.Image = Image.FromStream(ms);
                    imgCandidata.SizeMode = PictureBoxSizeMode.StretchImage;

                }

            }
         
            try
            {
                if (bitImagen != null)
                {
                    lbCtg.Text = categorias[0];
                    if (lbCtg.Text == "TRAJE COREOGRÁFICO")
                    {
                        for (int i = 0; i < 5; i++)
                        {
                            labels[i].Text = lbTrajeCoreografico[i];
                        }
                    }
                }
                else
                {
                    // Manejo de la situación cuando no se encuentra la imagen
                    MessageBox.Show("La imagen no pudo ser recuperada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar la imagen: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //----------------------------------------------------
            string rutaDirectorio = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "usuario");
            string rutaTxtNombreJurado = Path.Combine(rutaDirectorio, "usuario");

            if (File.Exists(rutaTxtNombreJurado))
            {
                string contenidoArchivo;
                using (StreamReader reader = new StreamReader(rutaTxtNombreJurado))
                {
                    contenidoArchivo = reader.ReadToEnd();
                    lbJuradoNom.Text = contenidoArchivo;
                }

            }
            else
            {
                MessageBox.Show("El archivo no existe.");
            }

            //PASO DE ARGUMENTOS A LA CLASE Modific_Inicio

            Modific_Inicio.propiedad_form_inicio(this);
            Modific_Inicio.propiedad_Label_ctg_inicio(lbCtg, lbAspecto1, lbAspecto2, lbAspecto3, lbAspecto4, lbAspecto5, 
                                                      lbNombreCand, lbJuradoNom, RangNum1, RangNum2, RangNum3, RangNum4, RangNum5);
            //Modific_Inicio.propiedad_panel_ctg_inicio(panel_color1, panel_color2);
            Modific_Inicio.propiedad_trackbar_inicio(rangoPt1, rangoPt2, rangoPt3, rangoPt4, rangoPt5);
            Modific_Inicio.propiedad_botonConfirmar(button1);
            Modific_Inicio.propiedad_richCTG(RitchdescripCandidata);
            Modific_Inicio.propiedad_paneles_inicio(panel_aspectos, panel_candidata);
            Modific_Inicio.propiedad_logo(logo_fray, imgCandidata);



        }
        private int indiceCategoriasArray = 0;
        private int contadorClick = 0;
        private int CantidadCandidatasObtenidasDTB = 0;
        private int cantidadAspectos = 0;
        private string[] categorias = { "TRAJE COREOGRÁFICO", "TRAJE ESCOLAR", "TRAJE TIPICO", "TRAJE DE GALA", "Completado Certamen" };
        private string[] categoriasDTB = { "trajeCoreografico","trajeEscolar", "trajeTipico", "trajeGala" };
        private string CtgDtb = "trajeCoreografico";
        //coreografia
        private string[] lbTrajeCoreografico = { "Sincronización", "Expresión y Emoción", "Habilidad", "Actitud", "Fluidez y Transición" };
        //Escolar
        private string[] lbTrajeEscolar = { "Colocación Correcta", "Peinado Acorde", "Dominio Escenario" };
        //tipico
        private string[] lbTrajeTipico = { "Autenticidad Cultural", "Originalidad", "Impacto visual", "Exhibición del traje" };
        //gala
        private string[] lbTrajeGala = { "Elegancia", "Armonía de colores", "Originalidad", "Presentación y actitud" };
        private void button1_Click(object sender, EventArgs e)
        {
            lbNombreCand.Visible = true;
            //final 
            if (lbCtg.Text == "Completado Certamen")
            {
                PortadaFinal a = new PortadaFinal();
                a.ShowDialog();
            }
            try
            {

                if (MessageBox.Show("¿Esta seguro de ese puntaje?", "CONFIRMAR", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {

                    if (lbCtg.Text == "TRAJE ESCOLAR" || lbCtg.Text == "TRAJE COREOGRÁFICO" || lbCtg.Text == "TRAJE DE GALA" || lbCtg.Text == "TRAJE TIPICO" || lbCtg.Text == "Completado Certamen")
                    {

                      
                        int Rpt1 = rangoPt1.Value;
                        int Rpt2 = rangoPt2.Value;
                        int Rpt3 = rangoPt3.Value;
                        int Rpt4 = rangoPt4.Value;
                        int Rpt5 = rangoPt5.Value;

                        string user = lbJuradoNom.Text;
                        contadorClick++;
                        puntos.aspectos(user, CtgDtb, NombreCandidata, Rpt1, Rpt2, Rpt3, Rpt4, Rpt5);
                        indice++;
                        NombreCandidata = contador.NombreCandidata(indice);
                        lbNombreCand.Text = NombreCandidata;


                        rangoPt1.Value = 0;
                        rangoPt2.Value = 0;
                        rangoPt3.Value = 0;
                        rangoPt4.Value = 0;
                        rangoPt5.Value = 0;


                        for (int i = 0; i < 5; i++)
                        {
                            labesNumRang[i].Text = "-";
                        }

                        //------------------------------------------------------CONTADORES-------------------------------------------------------------------------
                        CantidadCandidatasObtenidasDTB = Convert.ToInt32(cantidadCandidatas.obtenerCantidadCandidatas());
                        if (contadorClick == CantidadCandidatasObtenidasDTB)
                        {
                            indice = 1;
                            contadorClick = 0;
                            NombreCandidata = contador.NombreCandidata(indice);
                            lbNombreCand.Text = NombreCandidata;

                            indiceCategoriasArray++;

                            if (indiceCategoriasArray >= categorias.Length)
                            {
                                indiceCategoriasArray = 0;
                            }
                            lbCtg.Text = categorias[indiceCategoriasArray];
                            CtgDtb = Convert.ToString(categoriasDTB[indiceCategoriasArray]);
                            cantidadAspectos = contador.CantidadAspectos(CtgDtb);
                            // fase de pruebas
                            for (int i = 0; i < 5; i++)
                            {
                                labesNumRang[i].Visible = false;
                                rangos[i].Visible = false;
                                labels[i].Visible = false;
                            }
                            if (cantidadAspectos > labesNumRang.Length)
                            {
                                cantidadAspectos = labesNumRang.Length;
                            }


                            //---------------------------------------------------ESCOLAR-------------------------------------------------
                            if (lbCtg.Text == "TRAJE ESCOLAR")
                            {
                                PortadaCoreografia a = new PortadaCoreografia();
                                a.ShowDialog();
                                for (int i = 0; i < cantidadAspectos; i++)
                                {
                                    labesNumRang[i].Visible = true;
                                    rangos[i].Visible = true;
                                    labels[i].Visible = true;
                                    labels[i].Text = lbTrajeEscolar[i];
                                }
                            }
                            //--------------------------------------------------TIPICO-----------------------------------------------
                            else if (lbCtg.Text == "TRAJE TIPICO")
                            {
                                Formularios.portadas.PortadaTrajeGala a = new Formularios.portadas.PortadaTrajeGala();
                                a.ShowDialog();
                                for (int i = 0; i < cantidadAspectos; i++)
                                {
                                    labesNumRang[i].Visible = true;
                                    rangos[i].Visible = true;
                                    labels[i].Visible = true;
                                    labels[i].Text = lbTrajeTipico[i];
                                }
                            }
                            //-----------------------------------------------GALA--------------------------------------------------
                            else if (lbCtg.Text == "TRAJE DE GALA")
                            {
                                PortadaMensaje a = new PortadaMensaje ();
                                a.ShowDialog();
                                for (int i = 0; i < cantidadAspectos; i++)
                                {
                                    labesNumRang[i].Visible = true;
                                    rangos[i].Visible = true;
                                    labels[i].Visible = true;
                                    labels[i].Text = lbTrajeGala[i];
                                }
                            }
                            else if (lbCtg.Text == "Completado Certamen")
                            {
                                PortadaFinal a = new PortadaFinal();
                                a.ShowDialog();
                            }

                        }
                        byte[] imagenBytes = contador.obtenerImagen(indice); // Obtén la imagen en forma de arreglo de bytes
                        if (imagenBytes != null && imagenBytes.Length > 0 )
                        {

                            using (MemoryStream ms = new MemoryStream(imagenBytes))
                            {
                                imgCandidata.Image = Image.FromStream(ms);
                                imgCandidata.SizeMode = PictureBoxSizeMode.StretchImage;
                              //  RitchdescripCandidata.Text = descripcionObtenida;
                            }
                        }
                        else
                        {
                            MessageBox.Show("La imagen no pudo ser recuperada o descripcion", "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        }
                    }
                }

            }
            catch (Exception error)
            {
                MessageBox.Show($"Error inicio Meter puntos: {error}. ", "Error Codificacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pbx_salida_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }
        private void lbNoJurado_Click(object sender, EventArgs e)
        {

        }
        private void descripCandidata_TextChanged(object sender, EventArgs e)
        {

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void rangoPt1_Scroll(object sender, EventArgs e)
        {
            RangNum1.Text = rangoPt1.Value.ToString();
        }

        private void rangoPt2_Scroll(object sender, EventArgs e)
        {
            RangNum2.Text = rangoPt2.Value.ToString();

        }

        private void rangoPt3_Scroll(object sender, EventArgs e)
        {
            RangNum3.Text = rangoPt3.Value.ToString();

        }
  

 

        private void ctgInicio_Resize(object sender, EventArgs e)
        {


        }

        private void imgCandidata_Click(object sender, EventArgs e)
        {

        }

        private void panel_candidata_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rangoPt1_CausesValidationChanged(object sender, EventArgs e)
        {

        }

        private void lbAspecto5_Click(object sender, EventArgs e)
        {

        }

        private void rangoPt5_Scroll(object sender, EventArgs e)
        {
            RangNum5.Text = rangoPt5.Value.ToString();
        }

        private void rangoPt4_Scroll(object sender, EventArgs e)
        {
            RangNum4.Text = rangoPt4.Value.ToString();
        }
    }

}