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
    public partial class PortadaCoreografia : Form
    {
        public PortadaCoreografia()
        {
            InitializeComponent();
        }

        private void PortadaTrajeEpoca_Load(object sender, EventArgs e)
        {
            Modific_Inicio.propiedad_portadas(this);
            this.MaximumSize = SystemInformation.PrimaryMonitorMaximizedWindowSize;
            this.WindowState = FormWindowState.Maximized;
            Modific_Inicio.propiedad_botonConfirmarPortada(btnContinuar1TrajeEpoca);
            Modific_Inicio.tituloPortada(lbCtg1TrajeEpoca);


            btnContinuar1TrajeEpoca.AutoSize = true;
            btnContinuar1TrajeEpoca.Left = (this.ClientSize.Width - btnContinuar1TrajeEpoca.Width) / 2;
            lbCtg1TrajeEpoca.AutoSize = true;
            lbCtg1TrajeEpoca.Left = (this.ClientSize.Height - lbCtg1TrajeEpoca.Height) / 2 + 120;

            lbCtg1TrajeEpoca.Text = "TRAJE ESCOLAR";
        }

        private void button1TrajeEpoca_Click(object sender, EventArgs e)
        {
          
           
            this.Close();
        }
    }
}
