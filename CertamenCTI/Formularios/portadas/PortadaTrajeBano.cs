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
    public partial class PortadaDeportes : Form
    {
        public PortadaDeportes()
        {
            InitializeComponent();
        }

        private void PortadaDeportes_Load(object sender, EventArgs e)
        {
            Modific_Inicio.propiedad_portadas(this);
            this.MaximumSize = SystemInformation.PrimaryMonitorMaximizedWindowSize;
            this.WindowState = FormWindowState.Maximized;
            Modific_Inicio.propiedad_botonConfirmarPortada(button1Deportes);
            Modific_Inicio.tituloPortada(lbCtgDeportes);

            
            button1Deportes.AutoSize = true; 
            button1Deportes.Left = (this.ClientSize.Width - button1Deportes.Width) / 2  ;
            lbCtgDeportes.AutoSize = true;
            lbCtgDeportes.Left = (this.ClientSize.Height - lbCtgDeportes.Height) /2 +115;

            lbCtgDeportes.Text = "TRAJE DE BAÑO";
        }

        private void button1Deportes_Click(object sender, EventArgs e)
        { 
            this.Close();   
        }
    }
}
