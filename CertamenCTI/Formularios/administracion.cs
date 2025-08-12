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
using System.Diagnostics;
using System.Security.AccessControl;
using IMPRIMIR;
using CertamenCTI.Clases;
using MySql.Data.MySqlClient;
using System.Media;


namespace CertamenCTI.Formularios
{
    public partial class administracion : Form
    {
        private ToolTip toolTipAyuda;
        public administracion()
        {
            InitializeComponent();

        }
        VariosOtros sonidos = new VariosOtros();
        
        private void administracion_Load(object sender, EventArgs e)
        {
             btnSubirIMG.Enabled = true;
            if (btnSubirIMG.Enabled == true)
            {
                help.Visible = false;
            }
            else if (btnSubirIMG.Enabled == true)
            {
                help.Visible = true;
            }
            toolTipAyuda = new ToolTip();

            // Verificar que el control 'help' no sea null antes de configurar el ToolTip
            if (help != null)
            {
                // Asociar el ToolTip con el control 'help'
                toolTipAyuda.SetToolTip(help, "Este es un mensaje de ayuda");

            }

            fAdministracion.cambiosformulario(this);
            fAdministracion.insertar_controles(this);
            fAdministracion.Label_color(label1);
            fAdministracion.Aplicarcolores(btnFormImprimir, btnCtgPts, btnAgreJurado, btnSubirIMG, btnCandidatas, btnFullDelete);


        }

        private void btnBloqueo_Click(object sender, EventArgs e)
        {
           
        }

        private void btnCandidatas_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Ingresar las imágenes de una, enumeradas por ejemplo:" + Environment.NewLine + " 1.(nombre candidata)" + Environment.NewLine + Environment.NewLine + "Ingresar las imágenes en su respectiva carpeta.", "Indicaciones", MessageBoxButtons.OK, MessageBoxIcon.Information);
            try
            {
                string rutaDirectorio = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "adminSA");
                string carpetaIMG = Path.Combine(rutaDirectorio, "descripciones_Ctg");
                string carpetaDescrip = Path.Combine(rutaDirectorio, "fotos_candidatas");

                // Verificar si la carpeta ya existe
                if (!Directory.Exists(rutaDirectorio))
                {
                    // Crear las carpetas
                    Directory.CreateDirectory(rutaDirectorio);
                    Directory.CreateDirectory(carpetaDescrip);
                    Directory.CreateDirectory(carpetaIMG);
                    MessageBox.Show("Carpetas creadas correctamente.", "Confirmar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                
                Process abrirExplorer = Process.Start("explorer.exe", rutaDirectorio);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    
        private void btnCtg_Click(object sender, EventArgs e)
        {
            Formularios.FormPuntos puntos = new FormPuntos();
            puntos.Show();
        }

        private void btnSubirIMG_Click(object sender, EventArgs e)
        {
            sonidos.EfectoSonidoExcelente();

            DialogResult resultado = MessageBox.Show("¿Está seguro que ya subió todas las imágenes a la carpeta?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.Yes)
                {
                    Formularios.controlpicturesCTG controlCTG = new Formularios.controlpicturesCTG();
                    controlCTG.Show();
                }
           

        }


        
        private void help_Click(object sender, EventArgs e)
        {

        }
        private void help_MouseHover(object sender, EventArgs e)
        {
            toolTipAyuda.Show("1.Para subir los informacion a la base de datos necesita"+Environment.NewLine 
                             +"primero ingresar las fotografias y las descripciones de como se le solicita",help);
        }

        private void btnAgreJurado_Click(object sender, EventArgs e)
        {
            Formularios.formAgregarJurado formAgregarJurado = new formAgregarJurado();
            formAgregarJurado.Show();
        }

        private conexionBaseDatos conexion = new conexionBaseDatos();
        private void btnFormImprimir_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form formulario = new IMPRIMIR1();
            formulario.Show();

            sonidos.EfectoSonidoExcelente();

        }

        private void button1_Click(object sender, EventArgs e)
        {

        
        }

        private void btnIngresarNomCand_Click(object sender, EventArgs e)
        {

        }

        private void btnFullDelete_Click(object sender, EventArgs e)
        {
          
            DialogResult elimiNar = MessageBox.Show("ESTA SEGURO DE BORRARLO ?");
          
            if(elimiNar == DialogResult.Yes)
            {
                conexionBaseDatos conexionBD = new conexionBaseDatos();


                MySqlConnection connection = conexionBD.entrarDB();

                try
                {

                    List<string> tablasExcluidas = new List<string> { "sesion" };


                    List<string> todasLasTablas = new List<string>();
                    using (MySqlCommand command = new MySqlCommand("SHOW TABLES", connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                todasLasTablas.Add(reader.GetString(0));
                            }
                        }
                    }


                    foreach (string tabla in todasLasTablas)
                    {
                        if (!tablasExcluidas.Contains(tabla))
                        {
                            string query = $"TRUNCATE TABLE `{tabla}`";
                            using (MySqlCommand command = new MySqlCommand(query, connection))
                            {
                                command.ExecuteNonQuery();
                            }
                        }
                    }

                    MessageBox.Show("Tablas vaciadas correctamente.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
                finally
                {

                    connection.Close();
                }
               
            }
            else
            {

            }

            sonidos.EfectoSonidoErro();


        }

    
    }
}
    
        
/*----------para cuando se instale el programa-----------
         // Obtener la ruta de la carpeta 'adminSA' después de la instalación
         string rutaCarpetaInstalacion = AppDomain.CurrentDomain.BaseDirectory;
         rutaCarpetaInstalacion = Path.Combine(rutaCarpetaInstalacion, "adminSA");

         // Guardar la ruta en un archivo de configuración
         carpeta.rutaCarpeta = rutaCarpetaInstalacion;
         if (Directory.Exists(carpeta.rutaCarpeta))
         {
             Process.Start("explorer.exe", rutaCarpeta);
         }
        */