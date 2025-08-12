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

namespace CertamenCTI.Formularios
{
    public partial class FormPuntos : Form
    {
        public FormPuntos()
        {
            InitializeComponent();

        }
        Clases.cargaDatosDTB datosDTB = new Clases.cargaDatosDTB();
        private void FormPuntos_Load(object sender, EventArgs e)
        {
            NombreTblas.SelectionMode = SelectionMode.One;
            NombreTblas.ItemCheck += NombreTblas_ItemCheck;

            Formtablapuntos.Colors(btnCargar);
            Formtablapuntos.listcolors(NombreTblas);
            Formtablapuntos.cambiosform(this);
            Formtablapuntos.insert_control(this);
            Formtablapuntos.cambiareditado(dtgPts);

        }
        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
        private void btnCargar_Click(object sender, EventArgs e)
        {
            try
            {
               
                string descripCtg = "puntos_ctg_As_";
                if (NombreTblas.CheckedItems.Count > 0)
                {
                    string nombreTabla = Convert.ToString(NombreTblas.Text);
                    descripCtg+= nombreTabla; 
                    dtgPts.DataSource = datosDTB.mostrasPts(descripCtg);
                    DataGridViewColumn VisibilidadNo = dtgPts.Columns["no_linea"];
                    VisibilidadNo.Visible = false;

                }
            }
            catch (ApplicationException error)
            {
                MessageBox.Show($"Compruebe si ha seleccionado una casilla {error}", "Confirmar", MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void NombreTblas_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            for (int i = 0; i < NombreTblas.Items.Count; ++i)
            {
                if (i != e.Index)
                {
                    NombreTblas.SetItemChecked(i, false);
                }
            }   
        }

        private void dtgPts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
