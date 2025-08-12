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

    class insertarPuntos
    {
        conexionBaseDatos instanciaConn = new conexionBaseDatos();
        public void aspectos(string user, string CTG, string NomCand, int pt1, int pt2, int pt3, int pt4, int pt5)
        {
            MySqlConnection conn = null;
            try
            {

                 if (CTG == "trajeCoreografico") 
                {
                    string insertarPuntos = $"INSERT INTO puntos_ctg_As_{CTG} (nombre_user,candidata,aspecto1,aspecto2,aspecto3,aspecto4,aspecto5)" +
                                 $"VALUES(@user,@a,@pt1,@pt2,@pt3,@pt4,@pt5)";
                    using (conn = instanciaConn.entrarDB())
                    {
                        using (MySqlCommand insert = new MySqlCommand(insertarPuntos, conn))
                        {
                            insert.Parameters.AddWithValue("@user", user);
                            insert.Parameters.AddWithValue("@a", NomCand);
                            insert.Parameters.AddWithValue("@pt1", pt1);
                            insert.Parameters.AddWithValue("@pt2", pt2);
                            insert.Parameters.AddWithValue("@pt3", pt3);
                            insert.Parameters.AddWithValue("@pt4", pt4);
                            insert.Parameters.AddWithValue("@pt5", pt5);
                            object insertar = insert.ExecuteNonQuery();

                        }
                    }
                }
                else if (CTG == "trajeEscolar")
                {
                    string insertarPuntos = $"INSERT INTO puntos_ctg_As_{CTG} (nombre_user,candidata,aspecto1,aspecto2,aspecto3)" +
                                 $"VALUES(@user,@a,@pt1,@pt2,@pt3)";
                    using (conn = instanciaConn.entrarDB())
                    {
                        using (MySqlCommand insert = new MySqlCommand(insertarPuntos, conn))
                        {
                            insert.Parameters.AddWithValue("@user", user);
                            insert.Parameters.AddWithValue("@a", NomCand);
                            insert.Parameters.AddWithValue("@pt1", pt1);
                            insert.Parameters.AddWithValue("@pt2", pt2);
                            insert.Parameters.AddWithValue("@pt3", pt3);
                            object insertar = insert.ExecuteNonQuery();

                        }
                    }
                }
                else if (CTG == "trajeTipico")
                {
                    string insertarPuntos = $"INSERT INTO puntos_ctg_As_{CTG} (nombre_user,candidata,aspecto1,aspecto2,aspecto3,aspecto4)" +
                                         $"VALUES(@user,@a,@pt1,@pt2,@pt3,@pt4)";
                    using (conn = instanciaConn.entrarDB())
                    {
                        using (MySqlCommand insert = new MySqlCommand(insertarPuntos, conn))
                        {
                            insert.Parameters.AddWithValue("@user", user);
                            insert.Parameters.AddWithValue("@a", NomCand);
                            insert.Parameters.AddWithValue("@pt1", pt1);
                            insert.Parameters.AddWithValue("@pt2", pt2);
                            insert.Parameters.AddWithValue("@pt3", pt3);
                            insert.Parameters.AddWithValue("@pt4", pt4);

                            object insertar = insert.ExecuteNonQuery();

                        }
                    }
                }
                else if (CTG == "trajeGala")
                {
                    string insertarPuntos = $"INSERT INTO puntos_ctg_As_{CTG} (nombre_user,candidata,aspecto1,aspecto2,aspecto3,aspecto4)" +
                                         $"VALUES(@user,@a,@pt1,@pt2,@pt3,@pt4)";
                    using (conn = instanciaConn.entrarDB())
                    {
                        using (MySqlCommand insert = new MySqlCommand(insertarPuntos, conn))
                        {
                            insert.Parameters.AddWithValue("@user", user);
                            insert.Parameters.AddWithValue("@a", NomCand);
                            insert.Parameters.AddWithValue("@pt1", pt1);
                            insert.Parameters.AddWithValue("@pt2", pt2);
                            insert.Parameters.AddWithValue("@pt3", pt3);
                            insert.Parameters.AddWithValue("@pt4", pt4);

                            object insertar = insert.ExecuteNonQuery();

                        }
                    }
                }
            }

            catch (MySqlException Error)
            {
                MessageBox.Show($"Error Metho puntos: {Error.Message}. ", "Error Codificacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }

}
