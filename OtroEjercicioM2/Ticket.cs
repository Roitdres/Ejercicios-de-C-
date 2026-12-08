using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace OtroEjercicioM2
{
    public enum TipoVehiculo
    {
        Automovil, 
        Motocicleta,
        Carga
    }
    public class Ticket
    {
      
        public string Placa { get; set; }
        public TipoVehiculo Tipo { get; set; }
        public string Conductor { get; set; }
        public DateTime HoraEntrada { get; set; }
        public DateTime? HoraSalida { get; set; }
        public double TotalPagado { get; set;}


        public void RegistrarSalida(DateTime fechaSalida)
        {
            HoraSalida = fechaSalida;

            TimeSpan tiempoDentro = HoraSalida.Value - HoraEntrada;

            // Math.Ceiling redondea hacia arriba (ej. 1.16 horas -> 2 horas)
            double horasCobradas = Math.Ceiling(tiempoDentro.TotalHours);

            // Si entró y salió en el mismo minuto (0 horas), el mínimo es 1 hora
            if (horasCobradas < 1)
            {
                horasCobradas = 1;
            }

            double tarifaPorHora = 0;
            switch (Tipo)
            {
                case TipoVehiculo.Automovil:
                    tarifaPorHora = 1.00;
                    break;
                case TipoVehiculo.Motocicleta:
                    tarifaPorHora = 0.50;
                    break;
                case TipoVehiculo.Carga:
                    tarifaPorHora = 2.50;
                    break;
            }

            TotalPagado = horasCobradas * tarifaPorHora;
        }
    }
}
