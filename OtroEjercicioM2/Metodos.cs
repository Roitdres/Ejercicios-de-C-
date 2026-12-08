using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtroEjercicioM2
{
    public class Metodos
    {
        public static void RegistrarIngreso(List<Ticket> estacionamiento)
        {
            string continuar;
            do
            {
                Console.WriteLine("Ingrese la Placa");
                string placa = MetodosReusables.PedirTextoNoVacio("Ingrese la placa: ").ToUpper();

                bool yaEstaDentro = estacionamiento.Any(t => t.Placa == placa && t.HoraSalida == null);
                if (yaEstaDentro)
                {
                    Console.WriteLine("Error: Ese vehículo ya se encuentra dentro del estacionamiento.");
                    return;
                }

                TipoVehiculo tipo = MetodosReusables.PedirTipoVehiculo();
                string conductor = MetodosReusables.PedirTextoNoVacio("Ingrese el nombre del conductor: ");
                DateTime fechaEntrada = MetodosReusables.PedirFechaHora("Ingrese fecha y hora de entrada (dd/MM/yyyy HH:mm): ");


                Ticket nuevoTicket = new Ticket
                {
                    Placa = placa,
                    Tipo = tipo,
                    Conductor = conductor,
                    HoraEntrada = fechaEntrada
                };

                estacionamiento.Add(nuevoTicket);
                Console.WriteLine("Desea registrar otro vehiculo s/n s:Si n:No");
                continuar = Console.ReadLine();
                 
            } while (continuar == "S");

          


        }

        public static void RegistrarSalida(List<Ticket> estacionamiento)
        {
            string placa = MetodosReusables.PedirTextoNoVacio("Ingrese la placa del vehículo que sale: ").ToUpper();

            Ticket ticketActivo = estacionamiento.FirstOrDefault(t => t.Placa == placa && t.HoraSalida == null);

            if (ticketActivo == null)
            {
                Console.WriteLine("Error: Esa placa no se encuentra dentro del estacionamiento.");
                return;
            }

            DateTime fechaSalida;
            while (true)
            {
                fechaSalida = MetodosReusables.PedirFechaHora("Ingrese fecha y hora de salida (dd/MM/yyyy HH:mm): ");

                if (fechaSalida >= ticketActivo.HoraEntrada)
                {
                    break;
                }

                Console.WriteLine($"Error: La salida no puede ser anterior a la entrada ({ticketActivo.HoraEntrada:dd/MM/yyyy HH:mm}).");
            }

            ticketActivo.RegistrarSalida(fechaSalida);

            TimeSpan permanencia = ticketActivo.HoraSalida.Value - ticketActivo.HoraEntrada;
            Console.WriteLine($"Salida registrada para {ticketActivo.Placa} ({ticketActivo.Tipo}).");
            Console.WriteLine($"Tiempo dentro: {(int)permanencia.TotalHours} h {permanencia.Minutes} min.");
            Console.WriteLine($"Total a pagar: ${ticketActivo.TotalPagado:F2}");
        }  
        

        public static void Consulta(List<Ticket> estacionamiento)
        {
          
            var dentro = estacionamiento.Where(t => t.HoraSalida == null).ToList();
            Console.WriteLine($"\n--- Vehículos dentro ({dentro.Count}) ---" );
            if (dentro.Count == 0)
            {
                Console.WriteLine("No hay vehículos adentro en este momento.");
            }
            else
            {
                foreach (var t in dentro)
                {
                    Console.WriteLine($"Placa: {t.Placa} | Tipo: {t.Tipo} | Conductor: {t.Conductor} | Entrada: {t.HoraEntrada:dd/MM/yyyy HH:mm}");
                }
            }

            var fuera = estacionamiento.Where(t => t.HoraSalida != null).ToList();
            Console.WriteLine($"\n--- Vehículos dentro ({fuera.Count}) ---");
            if(fuera.Count == 0)
            {
                Console.WriteLine("No han salido vehiculos en este momento");
            }else
            {
                foreach(var t in fuera)
                {

                    Console.WriteLine($"Placa: {t.Placa} | Tipo: {t.Tipo} | Conductor: {t.Conductor} | Entrada: {t.HoraEntrada:dd/MM/yyyy HH:mm}");
                }
            }

        }





        public static void ResumenFinal(List<Ticket> estacionamiento)
        {

        }

    }
}



//Roitman ANDRES pALACIOS USGSH