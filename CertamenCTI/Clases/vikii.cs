using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CertamenCTI.Clases
{
    public partial class vikii : Form
    {
        public vikii()
        {
            InitializeComponent();
        }
        Clases.operacios operar = new Clases.operacios();
        private void btnOperar_Click(object sender, EventArgs e)
        {
            int a = 4;
            int b = 5;
            int c;
            c =  operar.misaSuma(a, b);
            MessageBox.Show($"su resultado es: {c}", "huevo");
        }
    }
}
