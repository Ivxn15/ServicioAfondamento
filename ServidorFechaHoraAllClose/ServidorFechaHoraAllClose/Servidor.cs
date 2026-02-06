using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ServidorFechaHoraAllClose
{
    internal class Servidor
    {
        private Socket s;
        private bool flag = true;
        private String carpeta;
        private string archivolog;
        private string archivoPuerto;
        private int port;
        private int port2 = 31416;
        private String nombreServicio = "ServicioFechaHoraAfondamento";
        public Servidor()
        {
            carpeta = Environment.GetEnvironmentVariable("PROGRAMDATA") + "\\ServicioFechaHoraAllClose";
            archivoPuerto = carpeta + "\\puerto.txt";
            archivolog = carpeta + "\\log.txt";
            Directory.CreateDirectory(carpeta);

        }
        public void iniciarServidor()
        {
            port = leerPuerto();
            if (!abrirSocket(port))
            {
                if (!abrirSocket(port2))
                {
                    ponerEvento("Los puertos estan ocupados, esto hace que el servicio se detenga");
                    flag = false;
                    pararServidor();
                    return;
                }
                port = port2;
            }
            ponerEvento("Servidor en escucha en el puerto " + port);
            while (flag)
            {
                try
                {
                    Socket cliente = s.Accept();
                    Thread hilo = new Thread(() => escuchaCliente(cliente));
                    hilo.IsBackground = true;
                    hilo.Start();
                }
                catch
                {
                    Console.WriteLine("Socket cerrado");
                }
            }
            pararServidor();
        }

        public void pararServidor()
        {
            flag = false;
            if (s != null)
            {
                s.Close();
            }
        }
        private bool abrirSocket(int puerto)
        {
            try
            {
                s = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                s.Bind(new IPEndPoint(IPAddress.Any, puerto));
                s.Listen(10);
                return true;
            }
            catch (SocketException se)
            {
                return false;
            }
        }
        private int leerPuerto()
        {
            try
            {
                if (File.Exists(archivoPuerto))
                {
                    return int.Parse(File.ReadAllText(archivoPuerto));
                }
            }
            catch (Exception e)
            {
                ponerEvento("Error al intentar leer el archivo del puerto" + e.Message);
            }
            return port2;
        }
        private void escuchaCliente(Socket s1)
        {
            IPEndPoint ie = (IPEndPoint)s1.RemoteEndPoint;
            String msg;
            using (s1)
            using (NetworkStream ns = new NetworkStream(s1))
            using (StreamReader sr = new StreamReader(ns))
            using (StreamWriter sw = new StreamWriter(ns))
            {
                sw.AutoFlush = true;
                msg = sr.ReadLine();
                ponerLog(ie, msg);
                msg = msg.ToLower().Trim();
                DateTime dt = DateTime.Now;
                if (msg != null)
                {
                    
                    if (msg == "time")
                    {
                        sw.WriteLine(dt.ToString("HH:mm:ss"));
                    }
                    else if (msg == "date")
                    {
                        sw.WriteLine(dt.ToString("dd/MM/yyyy"));
                    }
                    else if (msg == "all")
                    {
                        sw.WriteLine(dt.ToString("HH:mm:ss dd/MM/yyyy"));
                    }
                    
                    else
                    {
                        sw.WriteLine("El comando no es valido");
                        ponerEvento("El comando no es valido: " + msg);
                    }
                }
            }
        }
        private void ponerLog(IPEndPoint ie, String msg)
        {
            try
            {
                String muestra = "[" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + "-@" + ie.Address + ":" + ie.Port + "]" + msg;
                File.AppendAllText(archivolog, muestra + Environment.NewLine);
            }
            catch (Exception e)
            {
                ponerEvento("Error mientras escribias el log" + e.Message);
            }
        }
        private void ponerEvento(string msg1)
        {
            try
            {
                if (!EventLog.SourceExists(nombreServicio))
                {
                    EventLog.CreateEventSource(nombreServicio, "Application");
                }

                EventLog.WriteEntry(nombreServicio, msg1);
            }
            catch
            {
                try
                {
                    Directory.CreateDirectory(carpeta);
                    File.AppendAllText(
                        archivolog,
                        "[ERROR] " + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + " " + msg1 + Environment.NewLine
                    );
                }
                catch
                {
                    
                }
            }
        }



    }
}





