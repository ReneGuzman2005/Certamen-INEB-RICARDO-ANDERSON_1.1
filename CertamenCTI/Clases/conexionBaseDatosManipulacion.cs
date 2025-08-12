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

namespace CertamenCTI.Clases
{
    public static class NombreJurado
    {
        public static string NombreUsuario { get; set; }
    }

    class conexionBaseDatos
  {



        public static string cadenaConexion = "user id=us2wcf2m5mwsps7y;password=2jWIvENA5RPKL9mF9rg;host=bxba2ohtqneip6tjzlqa-mysql.services.clever-cloud.com;database=bxba2ohtqneip6tjzlqa;port=20555;persist security info=False";
            



        public string nameDTB = "";
        public MySqlConnection entrarDB()


        {

            MySqlConnection entrar = new MySqlConnection(cadenaConexion);
            entrar.Open();
            return entrar;

        }
        public void conectarVerificar()
        {
            MySqlConnection connDB = new MySqlConnection(cadenaConexion);
            try
            {
                nameDTB = connDB.Database;
                connDB.Open();
                if (connDB.State == ConnectionState.Open)
                {
                    MessageBox.Show($"Conexion a la base de datos: ''{nameDTB}'' a sido un exito","Verificacion de Conexión",MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
                else 
                {
                    MessageBox.Show($"La conexión no se pudo abrir correctamente", "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (MySqlException ERROR)
            {
                MessageBox.Show($"Error Metho Conexion: {ERROR.Message}. ","Error Codificacion",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

    }
  class procesosInicio 
    {
        conexionBaseDatos instanciaConn = new conexionBaseDatos();
     public bool sesion( string nombre, string password)
     {
            MySqlConnection conn = null;
            try
            {
                using(conn = instanciaConn.entrarDB())
                {
                    string consulta = "SELECT rol FROM sesion WHERE nombre=@nom AND contrasena=@contra";
                    using(MySqlCommand comandos = new MySqlCommand(consulta,conn))
                    {
                        comandos.Parameters.AddWithValue("@nom", nombre);
                        comandos.Parameters.AddWithValue("@contra", password);
                        Object resultado = comandos.ExecuteScalar();

                        if(resultado!=null && resultado.ToString() == "dmin")
                        {
                            Formularios.administracion admin = new Formularios.administracion();
                            
                                MessageBox.Show("Administracion", "Information", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                admin.Show();
                            return true;
                               
                        }
                        else if (resultado!=null && resultado.ToString()=="jurado")
                        {

                            Formularios.PortadaFantasia1 jurado = new Formularios.PortadaFantasia1();
                           
                                MessageBox.Show("Hola Bienvenido", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                jurado.Show();
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
            catch (MySqlException error) 
            {
                MessageBox.Show($"Error Metho sesion: {error.Message}. ", "Error Codificacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
     }
    }

    

 }
