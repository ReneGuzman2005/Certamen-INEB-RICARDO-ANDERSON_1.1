using CertamenCTI.Formularios;
using CertamenCTI.Formularios.portadas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CertamenCTI
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //Application.Run(new Formularios.ctgInicio());
            //Application.Run(new Formularios.PortadaFantasia1());
            //Application.Run(new PortadaDeportes());
            //Application.Run(new PortadaTrajeGala());
            //Application.Run(new PortadaCoreografia());
            //Application.Run(new PortadaMensaje());

            //Application.Run(new PortadaFinal());


            // Application.Run(new Formularios.IngresarSemiFinales()); 
            Application.Run(new Form1());
            //Application.Run(new Formularios.SemiFinal());
            //Application.Run(new Formularios.administracion ()); 
            //Application.Run(new Formularios.formAgregarJurado());
            //
            //Application.Run(new IMPRIMIR.IMPRIMIR1());
            //Application.Run(new Formularios.controlpicturesCTG());
            //Application.Run(new Formularios.FormPuntos());
        }
    }
}
