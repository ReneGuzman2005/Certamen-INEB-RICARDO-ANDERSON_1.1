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

namespace CertamenCTI
{
    public partial class PortadaFinal : Form
    {
        public PortadaFinal()
        {
            InitializeComponent();
        }

        private void PortadaFinal_Load(object sender, EventArgs e)
        {
            Modific_Inicio.propiedad_portadas(this);
            this.MaximumSize = SystemInformation.PrimaryMonitorMaximizedWindowSize;
            this.WindowState = FormWindowState.Maximized;
           
            Modific_Inicio.tituloPortada2(lbfinal);

            lbfinal.AutoSize = true;
            lbfinal.Left = (this.ClientSize.Height - lbfinal.Height) / 2-100;

            lbfinal.Text = "CERTAMEN FINALIZADO";
        }

        private void btnfinal_Click(object sender, EventArgs e)
        {

        }
    }
}
