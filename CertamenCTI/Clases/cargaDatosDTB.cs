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
    public static class archivosCTG
    {
        public static string tipoCTG { get; set; }
    }

   
    class cargaDatosDTB
    {
        Clases.conexionBaseDatos instaciaConn = new conexionBaseDatos();
        MySqlConnection conn = null;
        public DataTable mostrasPts(string NombreTabla)
        {
            try
            {
                using (conn = instaciaConn.entrarDB())
                {
                    string mostrar = $"SELECT * FROM {NombreTabla} " +
                        $"ORDER BY CAST(SUBSTRING_INDEX(nombre_user, '[0-9]+', -1) AS UNSIGNED)";
                    using (MySqlDataAdapter adaptarTipoDatosDTB = new MySqlDataAdapter(mostrar, conn))
                    {
                        DataTable tablaDatos = new DataTable();
                        adaptarTipoDatosDTB.Fill(tablaDatos);
                        return tablaDatos;
                    }
                }
            }
            catch (ApplicationException error)
            {
                MessageBox.Show($"Error al obtener datos: {error.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return null;
            }
        }
        public DataTable mostrarJurado()
        {
            MySqlConnection conn = null;
            try
            {
                using (conn= instaciaConn.entrarDB())
                {
                    /*    string buscarNumero = "SELECT [nombre], [contrasena] FROM sesion " +
                            "ORDER BY CAST(SUBSTRING(nombre, 7, LEN(nombre)-6) AS INT )";
                        using (  ) 
                        {

                        }*/
                    string mostrarJurados = "SELECT nombre, contrasena FROM sesion " +
                                                    "WHERE rol = 'jurado' " +
                                                    "ORDER BY CAST(SUBSTRING(nombre, INSTR(nombre, '[0-9]')) AS UNSIGNED)";

                    using (MySqlDataAdapter command = new MySqlDataAdapter(mostrarJurados,conn) ) 
                    {
                        DataTable tablaJurado = new DataTable();
                        command.Fill(tablaJurado);
                        return tablaJurado;
                    }
                }
            }
            catch (MySqlException error)
            {
                MessageBox.Show($"Error al obtener datos jurados: {error.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null; 
            }
        }
        public void ingresarJurado(string nombreJurado,string contraJurado)
        {
            string rol = "jurado";
            MySqlConnection conn = null;
            try
            {
                using ( conn=instaciaConn.entrarDB()) 
                {
                    string NewNombre=nombreJurado;
                    int siguienteNumero = ObtenerUltimoNumero(NewNombre);
                    string NombreCompleto = $"{NewNombre}{siguienteNumero}";

                    string ingresarJurado = " INSERT INTO sesion(nombre,contrasena,rol)" +
                        "VALUES(@NomJurado,@Contra,@rol)";
                    using (MySqlCommand ingresarUser = new MySqlCommand(ingresarJurado, conn))
                    {
                        ingresarUser.Parameters.AddWithValue("@NomJurado", NombreCompleto);
                        ingresarUser.Parameters.AddWithValue("@Contra", contraJurado);
                        ingresarUser.Parameters.AddWithValue("@rol", rol);
                        ingresarUser.ExecuteNonQuery();
                        MessageBox.Show("Se a ingresado correctamente el nuevo User: jurado", "Se Agrego Correctamente", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
            }
            catch (MySqlException Error)
            {
                MessageBox.Show($"Error Metho ingresarJurado: {Error.Message}. ", "Error Codificacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private int ObtenerUltimoNumero(string nombreJurado)
        {
            try
            {
                int Numero = 0;
                MySqlConnection conn = null;
                using (conn = instaciaConn.entrarDB())
                {
                    string consulta = "SELECT nombre " +
                                      "FROM sesion " +
                                      "WHERE rol='jurado' " +
                                      "ORDER BY CAST(SUBSTRING(nombre, LOCATE('[0-9]', nombre)) AS UNSIGNED) DESC " +
                                      "LIMIT 1";


                    object resultado = new MySqlCommand(consulta, conn).ExecuteScalar();

                    if (resultado != DBNull.Value && resultado != null)
                    {
                        string nombreCompleto = resultado.ToString();
                        int indiceNumero = nombreCompleto.LastIndexOfAny("0123456789".ToCharArray());

                        if (indiceNumero != -1)
                        {
                            if (int.TryParse(nombreCompleto.Substring(indiceNumero), out Numero))
                            {
                                // La conversión fue exitosa
                                return Numero+1;
                            }
                            else
                            {
                                MessageBox.Show("La cadena no es un número válido");
                                return 1;
                            }
                        }
                    }

                    MessageBox.Show("Número no encontrado");
                    return 0;
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Error al obtener el último número: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0; // Devuelve 0 en caso de error.
            }
        }
    }
    
}
