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
using System.Drawing.Printing;
namespace CertamenCTI
{
        public class VariosOtros
         {
        Clases.conexionBaseDatos instanciaConn = new Clases.conexionBaseDatos();
        public int obtenerCantidadCandidatas()
        {
            int cantida = 0;
            try
            {
                MySqlConnection conn = null;
                using (conn = instanciaConn.entrarDB())
                {
                    string consulta = "SELECT cantidad FROM cantidadCandidatas LIMIT 1";
                    using (MySqlCommand command = new MySqlCommand(consulta, conn))
                    {

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                cantida = reader.GetInt32(reader.GetOrdinal("cantidad"));
                                return cantida;
                            }
                            else
                            {
                                return 0;
                            }

                        }
                    }
                }
            }
            catch (MySqlException error)
            {
                MessageBox.Show(error.Message);
                return 0;
            }
        }
        public void ingresarCantidadCandidatas(int cantidad)
        {
            try
            {
                MySqlConnection conn = null;
                using (conn = instanciaConn.entrarDB())
                {

                    string DeleteConsulta = "DELETE FROM cantidadCandidatas";
                    using (MySqlCommand command = new MySqlCommand(DeleteConsulta, conn))
                    {
                        command.ExecuteNonQuery();
                        string consulta = " INSERT INTO cantidadCandidatas (cantidad) " +
                                           "VALUES(@cand)";
                        using (MySqlCommand inserComan = new MySqlCommand(consulta, conn))
                        {
                            inserComan.Parameters.AddWithValue("@cand", cantidad);
                            object insertar = inserComan.ExecuteNonQuery();
                        }

                    }
                }

            }
            catch (MySqlException error)
            {
                MessageBox.Show(error.Message);
            }
        }
        public DataTable cargarDatosImpresion(string categoria)
        {
            try
            {
                Clases.conexionBaseDatos instanciaConn = new Clases.conexionBaseDatos();
                MySqlConnection conn = null;
                using (conn = instanciaConn.entrarDB())
                {
                    string consulta = "";


                    if (categoria == "trajeCoreografico")
                    {
                        consulta = $"SELECT nombre_user, candidata, aspecto1, aspecto2, aspecto3, aspecto4, aspecto5 FROM puntos_ctg_As_{categoria}";
                    }
                    else if (categoria == "trajeEscolar")
                    {
                        consulta = $"SELECT nombre_user, candidata, aspecto1, aspecto2, aspecto3 FROM puntos_ctg_As_{categoria}";
                    }
                    else if (categoria == "trajeTipico")
                    {
                        consulta = $"SELECT nombre_user, candidata, aspecto1, aspecto2, aspecto3, aspecto4 FROM puntos_ctg_As_{categoria}";
                    }
                    else if (categoria == "trajeGala")
                    {
                        consulta = $"SELECT nombre_user, candidata, aspecto1, aspecto2, aspecto3, aspecto4 FROM puntos_ctg_As_{categoria}";
                    }


                    using (MySqlDataAdapter lecturaCategorias = new MySqlDataAdapter(consulta, conn))
                    {
                        DataTable Datos = new DataTable();
                        lecturaCategorias.Fill(Datos);
                        return Datos;
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Error clase Varios Procesos, método cargarDatosImpresion: {ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
        public void EfectoSonidoErro()
        {

            SoundPlayer sound = new SoundPlayer(Properties.Resources.ErrorConvertido);
            sound.Play();


        }
        public void EfectoSonidoExcelente()
        {

            SoundPlayer excelente = new SoundPlayer(Properties.Resources.ExcelenteConvertido);

            excelente.Play();

        }

    }
}
