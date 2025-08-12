using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms; 

namespace CertamenCTI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Clases.conexionBaseDatos DTB = new Clases.conexionBaseDatos();
        Clases.procesosInicio Mtd = new Clases.procesosInicio();
        Clases.insertarPuntos jurado = new Clases.insertarPuntos();
        
       
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                DTB.conectarVerificar();
            }
            catch (Exception   ERROR)
            {
                MessageBox.Show($"Error Conexion:     {ERROR.Message}", "Error Codificacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //PASO DE ARGUMENTOS A LA CLASE Modific
            Modific.propiedad_Label(label_señoritaCTI);
            Modific.propiedad_form_login(this);
            Modific.insertar_logos(this);
            Modific.propiedad_txt_usuario(txtUser);
            Modific.propiedad_txt_contra(txtPasword);
            Modific.crear_panel(this);
            Modific.propiedad_botonEntrar(btnEntrar);

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private bool Verificar = false;
        private void button1_Click(object sender, EventArgs e)
        {
            try {
                if (!string.IsNullOrEmpty(txtUser.Text) && !string.IsNullOrEmpty(txtPasword.Text))
                {
                    string user = txtUser.Text.Trim();
                    string password = txtPasword.Text.Trim();
                   Verificar= Mtd.sesion(user, password);
                    if (Verificar)
                    {

                        string rutaDirectorio = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "usuario");
                        string rutaTxtNombreJurado = Path.Combine(rutaDirectorio, "usuario");
                        if (!Directory.Exists(rutaDirectorio))
                        {
                            Directory.CreateDirectory(rutaDirectorio);
                            if (!File.Exists(rutaTxtNombreJurado))
                            {
                                using (StreamWriter writer = new StreamWriter(rutaTxtNombreJurado))
                                {
                                    // Escribir contenido en el archivo
                                    writer.WriteLine(user);
                                    MessageBox.Show("Se a creado correctamente y ingresados datos");
                                }

                            }

                        }

                        else if (File.Exists(rutaTxtNombreJurado))
                        {
                            using (StreamWriter writer = new StreamWriter(rutaTxtNombreJurado,false))
                            {
                                writer.WriteLine(user);
                                this.Hide();

                            }
                        }
                 
                    }
                    else
                    {
                        MessageBox.Show($"No exiten en la base de datos \nNombre: {user}\nContraseña: {password}", "Usuario no verificado", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                    this.Hide();

                }
                else
                {
                    MessageBox.Show("Por favor, ingrese sus credenciales.", "Datos no ingresados", MessageBoxButtons.OK, MessageBoxIcon.Stop);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el nombre de usuario: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtUser_Click(object sender, EventArgs e)
        {
            if (txtUser.Text != "")
            {
                txtUser.Text = "";
            }
        }

        private void txtUser_Leave(object sender, EventArgs e)
        {
            if (txtUser.Text == "")
            {
                txtUser.Text = "Usuario";
            }
        }

        private void txtPasword_Click(object sender, EventArgs e)
        {

            if (txtPasword.Text != "")
            {
                txtPasword.Text = "";
            }
        }

        private void txtPasword_Leave(object sender, EventArgs e)
        {
            if (txtPasword.Text == "")
            {
                txtPasword.Text = "Contraseña";
            }
        }
    }
}

