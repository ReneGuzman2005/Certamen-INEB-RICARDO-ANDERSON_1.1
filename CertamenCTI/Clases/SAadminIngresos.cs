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
using MySql.Data.MySqlClient;
using System.IO;

namespace CertamenCTI.Clases
{
    class SAadminIngresos
    {
        conexionBaseDatos instaciaConn = new conexionBaseDatos();
        MySqlConnection conn = null;
        private int nombreIMGnumerico(string nombreIMG)
        {
            string nombre = Path.GetFileNameWithoutExtension(nombreIMG);
            int nombreNum;
            if (int.TryParse(nombre, out nombreNum))
            {
                return nombreNum;
            }
            return int.MaxValue;
        }
        public void IngresoIMG(string rutaCarpetaIMG)
        {
            string[] archivosIMG = Directory.GetFiles(rutaCarpetaIMG, "*.*")
                .Where(s => s.ToLower().EndsWith(".jpg") || s.ToLower().EndsWith(".jpeg") || s.ToLower().EndsWith(".png") || s.ToLower().EndsWith(".gif") || s.ToLower().EndsWith(".bmp") || s.ToLower().EndsWith(".tiff") || s.ToLower().EndsWith(".webp") || s.ToLower().EndsWith(".svg"))
                .ToArray();
            try
            {
                using (conn = instaciaConn.entrarDB())
                {


                    foreach (var rutaIMG in archivosIMG.OrderBy(nombreIMGnumerico))
                    {
                        string nombre = Path.GetFileName(rutaIMG);
                        insertarIMG(rutaIMG, nombre);
                    }
                };
            }
            catch (ApplicationException Error)
            {
                MessageBox.Show($"---------{Error}");

            }
        }
        private void insertarIMG(string ruta, string nombre)
        {

            byte[] datosIMG = File.ReadAllBytes(ruta);
            try
            {
                using (conn = instaciaConn.entrarDB())
                {
                    string ingresoIMG = $"INSERT INTO Img_ctg_general(Imagen, nombre) VALUES (@img, @nombre)";
                    using (MySqlCommand commandIMG = new MySqlCommand(ingresoIMG, conn))
                    {
                        MessageBox.Show("se ingresó correctamente las imágenes de la categoría seleccionada");

                        // Convertir los datos de la imagen a un tipo compatible con la columna image
                        MySqlParameter imgParameter = new MySqlParameter("@img", MySqlDbType.Blob);
                        imgParameter.Value = datosIMG;
                        commandIMG.Parameters.Add(imgParameter);
                        commandIMG.Parameters.AddWithValue("@nombre", nombre);
                        commandIMG.ExecuteNonQuery();
                    }
                }
            }
            catch (MySqlException error)
            {
                MessageBox.Show($"Error Metho insertarIMG: {error.Message}. ", "Error Codificacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        public void ingresarNombreCandidatas(string nombreCandidata)
        {
            try
            {
                using (conn = instaciaConn.entrarDB())
                {
                    string consulta = "INSERT INTO nombreCandidatas (nombre) VALUES (@Nom)";
                    using (MySqlCommand command = new MySqlCommand(consulta, conn))
                    {
                        command.Parameters.AddWithValue("@Nom", nombreCandidata);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (MySqlException ErrorConsulta)
            {
                MessageBox.Show($"Error consulta method: ingresarNombreCandidatas ={ErrorConsulta}", "Error consulta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public DataTable tablaNombresCandidatas()
        {
            try
            {
                using (conn = instaciaConn.entrarDB())
                {
                    string BuscarOrden = "SELECT nombre FROM nombreCandidatas ORDER BY id ASC ";

                    using (MySqlDataAdapter leerDatos = new MySqlDataAdapter(BuscarOrden, conn))
                    {
                        DataTable NombresTablas = new DataTable();
                        leerDatos.Fill(NombresTablas);
                        return NombresTablas;
                    }
                }
            }
            catch (MySqlException ErrorConsulta)
            {
                MessageBox.Show($"Error consulta method: tablaNombresCandidatas ={ErrorConsulta}", "Error consulta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
       

    }
}
