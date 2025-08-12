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
    public partial class PortadaMensaje : Form
    {
        public PortadaMensaje()
        {
            InitializeComponent();
        }

        private void PortadaMensaje_Load(object sender, EventArgs e)
        {
            Modific_Inicio.propiedad_portadas(this);
            this.MaximumSize = SystemInformation.PrimaryMonitorMaximizedWindowSize;
            this.WindowState = FormWindowState.Maximized;
            Modific_Inicio.propiedad_botonConfirmarPortada(btn_portadamsg);
            Modific_Inicio.tituloPortada(lb_portadamsg);

            btn_portadamsg.AutoSize = true;
            btn_portadamsg.Left = (this.ClientSize.Width - btn_portadamsg.Width) / 2;
            lb_portadamsg.AutoSize = true;
            lb_portadamsg.Left = (this.ClientSize.Height - lb_portadamsg.Height) / 2 + 120;

            lb_portadamsg.Text = "TRAJE DE GALA";
        }

        private void btn_portadamsg_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
