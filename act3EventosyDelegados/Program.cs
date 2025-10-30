using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace act3EventosyDelegados
{

    public class BackupEventArgs : EventArgs
    {
        public string NombreArchivo { get; }
        public DateTime FechaCompletado { get; }

        public BackupEventArgs(string nombre, DateTime fecha)
        {
            NombreArchivo = nombre;
            FechaCompletado = fecha;
        }
    }

    public class GestorBackups
    {
        public event EventHandler<BackupEventArgs> BackupCompletado;

        public void CrearBackup(string archivo)
        {
            Console.WriteLine($"\nIniciando backup de: {archivo}...");
            System.Threading.Thread.Sleep(500);

            DateTime fecha = DateTime.Now;
            Console.WriteLine("Backup completado");

            BackupCompletado?.Invoke(this, new BackupEventArgs(archivo, fecha));
        }
    }

    public class ServicioNotificacion
    {
        public void EnviarNotificacion(object sender, BackupEventArgs e)
        {
            Console.WriteLine($"Backup de '{e.NombreArchivo}' finalizado a las {e.FechaCompletado:HH:mm:ss}");
        }
    }

    public class ServicioLog
    {
        public void RegistrarOperacion(object sender, BackupEventArgs e)
        {
            Console.WriteLine($"Backup registrado: {e.NombreArchivo} - {e.FechaCompletado}");
        }


        public static void Main(string[] args)
        {
            var gestor = new GestorBackups();
            var notificacion = new ServicioNotificacion();
            var log = new ServicioLog();
            gestor.BackupCompletado += notificacion.EnviarNotificacion;
            gestor.BackupCompletado += log.RegistrarOperacion;
            gestor.CrearBackup("archivo.pdf");
        }

    }
}
