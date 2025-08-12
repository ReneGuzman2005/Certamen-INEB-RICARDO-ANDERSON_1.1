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
using System.Windows;
using System.Diagnostics;
using CertamenCTI.Clases;


namespace CertamenCTI.Formularios
{
    public partial class controlpicturesCTG : Form
    {
        private ToolTip toolTipAyuda;

        public controlpicturesCTG()
        {
            InitializeComponent();

        }
        Clases.SAadminIngresos ingresoImgCtg = new Clases.SAadminIngresos();
        Clases.SAadminIngresos ingresoDescripCtg = new Clases.SAadminIngresos();
        VariosOtros cantidadCandidatas = new VariosOtros();
        VariosOtros SoniDo = new VariosOtros();
        private void controlCTGcs_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(menuNumCandidatas.Text))
            {
                btnSubirImg.Enabled = false;
                btnSubirDescrip.Enabled = false;
                btnIngresarNombres.Enabled = false;
                txtNombreCandidata.Enabled = false;
                label_ContadorNombre.Enabled = false;
            }
            toolTipAyuda = new ToolTip();

            // Verificar que el control 'help' no sea null antes de configurar el ToolTip
            if (help != null)
            {
                // Asociar el ToolTip con el control 'help'
                toolTipAyuda.SetToolTip(help, "Este es un mensaje de ayuda");

                // Manejar el evento MouseHover para mostrar el ToolTip
            }


            FormControlCTG.Aplicarcolores(btnIngresarNombres, btnSubirDescrip, btnSubirImg);
            FormControlCTG.Aplicarlabel(label_Categorias, label_cantnom, label_numCand, label_ContadorNombre);
            FormControlCTG.color_txt(txtNombreCandidata);
            FormControlCTG.menu_listado(menuNumCandidatas);
            FormControlCTG.cambiosformulario(this);
            FormControlCTG.insertar_controles(this);
            FormControlCTG.editar(DtgTablaNombresCandidatas);

        }
        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSubirImg_Click(object sender, EventArgs e)
        {

            try
            {

                string rutaDirectorio = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "adminSA");
                string rutaImg = Path.Combine(rutaDirectorio, "fotos_candidatas");
                if (Directory.Exists(rutaImg))
                 {
                        ingresoImgCtg.IngresoIMG(rutaImg);

                 }
                    else
                    {
                        MessageBox.Show(" Error de seleccion---------");
                    }
                
            }
            catch (Exception error)
            {
                MessageBox.Show("Compruebe las opciones disponibles", "Confirmar", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                MessageBox.Show($"Compruebe las opciones disponibles {error}", "Confirmar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void help_MouseHover(object sender, EventArgs e)
        {
            toolTipAyuda.Show("1.Asegure que las imagenes esten enumeradas" + Environment.NewLine +
                "                y situadas en la carpeta correspondiente." + Environment.NewLine + Environment.NewLine +
                "              2. formato correcto de las imagenes png, pjp, etc." + Environment.NewLine + Environment.NewLine +
                "              3. seleciones una por una de las categorias para" + Environment.NewLine +
                "                  el control de subida de las imagenes." + Environment.NewLine + Environment.NewLine +
                "              4. no seleciones vario o no dejar cargar las subida" + Environment.NewLine + Environment.NewLine +
                "                 de las imagenes. ", help);

            SoniDo.EfectoSonidoErro();
        }

        private void menuNumCandidatas_SelectedIndexChanged(object sender, EventArgs e)
        {
            int cantidad = 0;
            try
            {
                if (!string.IsNullOrEmpty(menuNumCandidatas.Text))
                {
                    // Si no se ha seleccionado nada, deshabilita los botones
                    btnSubirImg.Enabled = true;
                    btnSubirDescrip.Enabled = true;
                    btnIngresarNombres.Enabled = true;
                    txtNombreCandidata.Enabled = true;
                    label_ContadorNombre.Enabled = true;
                    DialogResult yexOno;
                    yexOno = MessageBox.Show("Esta seguro de la cantidad de candidatas selecionadas", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (yexOno == DialogResult.Yes)
                    {
                        cantidad = Convert.ToInt32(menuNumCandidatas.Text);
                        cantidadCandidatas.ingresarCantidadCandidatas(cantidad);
                        menuNumCandidatas.Enabled = false;
                    }
                    else
                    {
                        btnSubirImg.Enabled = false;
                        btnSubirDescrip.Enabled = false;
                        menuNumCandidatas.Enabled = true;
                        btnIngresarNombres.Enabled = false;
                        txtNombreCandidata.Enabled = false;
                        label_ContadorNombre.Enabled = false;
                    }
                }
                else
                {
                    // Si se ha seleccionado algo, habilita los botones
                    btnSubirImg.Enabled = true;
                    btnSubirDescrip.Enabled = true;
                    btnIngresarNombres.Enabled = true;
                    txtNombreCandidata.Enabled = true;
                    label_ContadorNombre.Enabled = true;

                }
            }
            catch (ApplicationException error)
            {
                MessageBox.Show(error.Message);
            }
        }

        private void btnSubirDescrip_Click(object sender, EventArgs e)
        {
            try
            {


                string rutaDirectorio = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "adminSA");
                string rutaDescrip = Path.Combine(rutaDirectorio, "descripciones_Ctg");
                    if (Directory.Exists(rutaDescrip))
                    {
                        //ingresoDescripCtg.IngresoDescripcion(rutaDescrip);
                        MessageBox.Show("Se a subido la descripcion correctamente");

                    }
                    else
                    {
                        MessageBox.Show(" Error carpeta no encontrada---------");
                    }
                
            }
            catch (ApplicationException error)
            {
                MessageBox.Show(error.Message);
            }
        }
           private int indiceCantCandidata = 1;
           private int indiceCantCand = 0;
        private void btnIngresarNombres_Click(object sender, EventArgs e)
        {
            int Cantidad = Convert.ToInt32(menuNumCandidatas.Text);
           
            string nombreCand=Convert.ToString(txtNombreCandidata.Text);
            try
            {
                if (MessageBox.Show($"¿Está seguro del nombre?\nYa no se podrá modificar el nombre de: --[{txtNombreCandidata.Text}]--", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                  

                    label_ContadorNombre.Text = "Nombre";
                    indiceCantCandidata++;
                    indiceCantCand++;
                    DtgTablaNombresCandidatas.DataSource = ingresoDescripCtg.tablaNombresCandidatas();
                        if (!string.IsNullOrEmpty(nombreCand))
                        {
                            ingresoDescripCtg.ingresarNombreCandidatas($"{indiceCantCand}.{nombreCand}");
                        }
                        else
                        {
                            MessageBox.Show($"Error: datos no ingresados ingresar nombre", "Incompletado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    
                    if (indiceCantCandidata > Cantidad)
                    {
                        MessageBox.Show($"Se completo el ingreso de cantidad de nombres ", "Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        label_ContadorNombre.Text = "--Completado--";
                        txtNombreCandidata.Enabled = false;
                        btnIngresarNombres.Enabled = false;
                        DtgTablaNombresCandidatas.DataSource = ingresoDescripCtg.tablaNombresCandidatas();
                    }

                    DtgTablaNombresCandidatas.DataSource = ingresoDescripCtg.tablaNombresCandidatas();
                }

            }
            catch (ApplicationException erro)
            {
                MessageBox.Show($"Error da carga de datos en proceso: {erro}", "Error Compilacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void help_Click(object sender, EventArgs e)
        {

        }
    }
}
