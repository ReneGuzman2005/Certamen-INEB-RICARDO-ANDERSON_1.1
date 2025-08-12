using CertamenCTI.Clases.Clases_Propiedades;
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
    public partial class PortadaFantasia1 : Form
    {
        public PortadaFantasia1()
        {
            InitializeComponent();
        }

        private void PortadaFantasia1_Load(object sender, EventArgs e)
        {
            Modific_Inicio.propiedad_portadas(this);
            this.MaximumSize = SystemInformation.PrimaryMonitorMaximizedWindowSize;
            this.WindowState = FormWindowState.Maximized;
            Modific_Inicio.propiedad_botonConfirmarPortada(button1fantasia);
            Modific_Inicio.tituloPortada(lbCtgfantasia);

            button1fantasia.AutoSize = true; 
            button1fantasia.Left = (this.ClientSize.Width - button1fantasia.Width) / 2  ;
            lbCtgfantasia.AutoSize = true;
            lbCtgfantasia.Left = (this.ClientSize.Height - lbCtgfantasia.Height) /2 + 50;

            lbCtgfantasia.Text = "TRAJE COREOGRÁFICO";
        }

        private void button1Fantasia_Click(object sender, EventArgs e)
        {
            this.Close();
            Formularios.ctgInicio a = new ctgInicio();
            a.ShowDialog();

        }
    }
}
