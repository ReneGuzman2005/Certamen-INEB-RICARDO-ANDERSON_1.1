using CertamenCTI.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace CertamenCTI.Formularios
{
    public partial class formAgregarJurado : Form
    {
        private ToolTip toolTipAyuda;
        Clases.cargaDatosDTB cargaDatos = new Clases.cargaDatosDTB();
        public formAgregarJurado()
        {
            InitializeComponent();
        }
        VariosOtros Sonido = new VariosOtros();
        private void formAgregarJurado_Load(object sender, EventArgs e)
        {

            DTGmotrarJurados.DataSource = cargaDatos.mostrarJurado();
            if (string.IsNullOrEmpty(txtNombreJurado.Text))
            {
                btn_IngresarJurado.Enabled = false;
                txtContrasena.Enabled = false;
            }
         
            toolTipAyuda = new ToolTip();
           
            if (help != null)
            {
                
                toolTipAyuda.SetToolTip(help, "Este es un mensaje de ayuda");
            }

            AgrJurado.Coloresbtn(btn_IngresarJurado);
            AgrJurado.Coloreslbs(lbText, label1);
            AgrJurado.Colorestxt(txtNombreJurado, txtContrasena);
            AgrJurado.cambiosformulario(this);
            AgrJurado.insertar_controles(this);
            AgrJurado.editar(DTGmotrarJurados);

        }
        private void help_MouseHover(object sender, EventArgs e)
        {
            toolTipAyuda.Show("Los nombre se registraran de manera ordenada y se enumeran de mismo" + Environment.NewLine
                            + "modo que se ingresen ala base de datos ", help);

            Sonido.EfectoSonidoErro();
        }
        private void help_Click(object sender, EventArgs e)
        {
           
        }

        private void btn_IngresarJurado_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtNombreJurado.Text))
                {
                    // Después de ingresar el jurado, actualiza la fuente de datos del DataGridView
                    DTGmotrarJurados.DataSource = cargaDatos.mostrarJurado();
                    // Después de ingresar, vacía el cuadro de texto
                    string nombre = Convert.ToString(txtNombreJurado.Text);
                    string contra = Convert.ToString(txtContrasena.Text);
                    cargaDatos.ingresarJurado(nombre, contra);
                    txtNombreJurado.Text = string.Empty;
                }
            }
            catch (ApplicationException error)
            {
                MessageBox.Show($"error en la comprovacion de datos:  {error}","Error de aplicación",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            finally
            {
                DTGmotrarJurados.DataSource = cargaDatos.mostrarJurado();
            }
       

            /* if(checkBoxAdmin.Checked)
             {


             }
             else
             {

             }*/
        }
        private void txtNombreJurado_TextChanged(object sender, EventArgs e)
        {
            btn_IngresarJurado.Enabled = !string.IsNullOrEmpty(txtNombreJurado.Text);
            txtContrasena.Enabled = !string.IsNullOrEmpty(txtNombreJurado.Text);
        }
        private void checkBoxAdmin_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxAdmin.Checked)
            {
                lbText.Text = "Nombre Del Administrador";
            }
            else
            {
                lbText.Text = "Nombre Del Jurado";

            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtNombreJurado.Text))
                {
                    // Después de ingresar, vacía el cuadro de texto
                    txtContrasena.Enabled = true;
                }
            }
            catch (ApplicationException error)
            {
                MessageBox.Show($"error en la comprovacion de datos:  {error}", "Error de aplicación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
