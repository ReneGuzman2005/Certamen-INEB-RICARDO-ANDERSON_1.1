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

namespace CertamenCTI.Formularios.portadas
{
    public partial class PortadaTrajeGala : Form
    {
        public PortadaTrajeGala()
        {
            InitializeComponent();
        }

        private void PortadaTrajeGala_Load(object sender, EventArgs e)
        {
            Modific_Inicio.propiedad_portadas(this);
            this.MaximumSize = SystemInformation.PrimaryMonitorMaximizedWindowSize;
            this.WindowState = FormWindowState.Maximized;
            Modific_Inicio.propiedad_botonConfirmarPortada(btn_portadagala);
            Modific_Inicio.tituloPortada(lb_portadagala);

            btn_portadagala.AutoSize = true;
            btn_portadagala.Left = (this.ClientSize.Width - btn_portadagala.Width) / 2;
            lb_portadagala.AutoSize = true;
            lb_portadagala.Left = (this.ClientSize.Height - lb_portadagala.Height) / 2 + 145;

            lb_portadagala.Text = "TRAJE TIPICO";
        }

        private void btn_portadagala_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
