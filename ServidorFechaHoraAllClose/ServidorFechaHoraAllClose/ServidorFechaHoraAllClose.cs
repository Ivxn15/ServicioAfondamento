using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ServidorFechaHoraAllClose
{
    public partial class ServidorFechaHoraAllClose : ServiceBase

    {
        private Thread hilo1;
        private Servidor servidor;
        public ServidorFechaHoraAllClose()
        {
            InitializeComponent();
            ServiceName = "ServidorFechaHoraAllClose";
            CanStop = true;
            CanPauseAndContinue = false;
            AutoLog = false;
        }

        protected override void OnStart(string[] args)
        {
            
                servidor = new Servidor();
                hilo1 = new Thread(servidor.iniciarServidor);
                hilo1.IsBackground = true;
                hilo1.Start();
    
        }

        protected override void OnStop()
        {
            servidor.pararServidor();
        }
       
    }
}
