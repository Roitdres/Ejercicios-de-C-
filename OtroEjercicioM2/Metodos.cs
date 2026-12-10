using System;
using System.Collections.Generic;
using System.Linq;

namespace OtroEjercicioM2
{
    public class Metodos
    {
        public static void RegistrarIngreso(List<Ticket> estacionamiento)
        {
            string continuar;
            do
            {
                string placa;
                while (true)
                {
                    placa = MetodosReusables.PedirPlaca("Ingrese la placa (7 caracteres): ");

                    bool yaEstaDentro = estacionamiento.Any(t => t.Placa == placa && t.HoraSalida == null);
                    if (!yaEstaDentro) break;

                    Console.WriteLine("Error: Ese vehículo ya se encuentra dentro del estacionamiento.");
                }

                TipoVehiculo tipo = MetodosReusables.PedirTipoVehiculo();
                string conductor = MetodosReusables.PedirSoloLetras("Ingrese el nombre del conductor: ");
                DateTime fechaEntrada = MetodosReusables.PedirFechaHora("Ingrese fecha y hora de entrada (dd/MM/yyyy HH:mm): ");

                estacionamiento.Add(new Ticket
                {
                    Placa = placa,
                    Tipo = tipo,
                    Conductor = conductor,
                    HoraEntrada = fechaEntrada
                });

                Console.WriteLine("Vehículo registrado correctamente.");
                Console.Write("¿Desea registrar otro vehículo? (s/n): ");
                continuar = Console.ReadLine()?.Trim().ToUpper();

            } while (continuar == "S");
        }
        public static void RegistrarSalida(List<Ticket> estacionamiento)
        {
            Ticket ticketActivo = null;

            while (ticketActivo == null)
            {
                string placa = MetodosReusables.PedirPlaca("Ingrese la placa del vehículo que sale: ");

                ticketActivo = estacionamiento.FirstOrDefault(t => t.Placa == placa && t.HoraSalida == null);

                if (ticketActivo == null)
                {
                    Console.WriteLine("Error: Esa placa no se encuentra dentro del estacionamiento.");
                    Console.Write("¿Desea intentar de nuevo? (s/n): ");
                    string reintentar = Console.ReadLine()?.Trim().ToUpper();

                    if (reintentar != "S")
                    {
                        return; // aquí sí vuelve al menú, porque el usuario lo decidió
                    }
                }
            }

            DateTime fechaSalida;
            while (true)
            {
                fechaSalida = MetodosReusables.PedirFechaHora("Ingrese fecha y hora de salida (dd/MM/yyyy HH:mm): ");

                if (fechaSalida >= ticketActivo.HoraEntrada) break;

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
            Console.WriteLine("\n=== CONSULTA DE ESTADO ===");
            var dentro = estacionamiento.Where(t => t.HoraSalida == null).ToList();
            Console.WriteLine($"\n--- Vehículos dentro ({dentro.Count}) ---");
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

            Console.WriteLine($"\n--- Vehículos fuera ({fuera.Count}) ---");
            if (fuera.Count == 0)
            {
                Console.WriteLine("No han salido vehiculos en este momento");
            }
            else
            {
                foreach (var t in fuera)
                {

                    Console.WriteLine($"Placa: {t.Placa} | Tipo: {t.Tipo} | Conductor: {t.Conductor} | Entrada: {t.HoraEntrada:dd/MM/yyyy HH:mm}");
                }
            }
            double totalAuto = fuera.Where(t => t.Tipo == TipoVehiculo.Automovil).Sum(t => t.TotalPagado);
            double totalMoto = fuera.Where(t => t.Tipo == TipoVehiculo.Motocicleta).Sum(t => t.TotalPagado);
            double totalCarga = fuera.Where(t => t.Tipo == TipoVehiculo.Carga).Sum(t => t.TotalPagado);

            Console.WriteLine("\n--- Dinero acumulado por tipo de vehículo ---");
            Console.WriteLine($"Automóvil:   ${totalAuto:F2}");
            Console.WriteLine($"Motocicleta: ${totalMoto:F2}");
            Console.WriteLine($"Carga:       ${totalCarga:F2}");

            Console.WriteLine("\n--- Dinero acumulado por tipo de vehículo ---");
            Console.WriteLine($"Automóvil:   ${totalAuto:F2}");
            Console.WriteLine($"Motocicleta: ${totalMoto:F2}");
            Console.WriteLine($"Carga:       ${totalCarga:F2}");

        }





        public static void ResumenFinal(List<Ticket> estacionamiento)
        {
           
            Console.WriteLine("==========RESUMEN FINAL DEL DÍA=======");
           

            int totalIngresos = estacionamiento.Count;
            var salieron = estacionamiento.Where(t => t.HoraSalida != null).ToList();
            int totalSalidas = salieron.Count;
            int siguenDentro = estacionamiento.Count(t => t.HoraSalida == null);
            double recaudacionTotal = salieron.Sum(t => t.TotalPagado);

            Console.WriteLine($"Total de ingresos:            {totalIngresos}");
            Console.WriteLine($"Total de salidas:             {totalSalidas}");
            Console.WriteLine($"Vehículos que siguen dentro:  {siguenDentro}");
            Console.WriteLine($"Recaudación total:            ${recaudacionTotal:F2}");

            if (salieron.Count > 0)
            {
                double promedioMinutos = salieron.Average(t => (t.HoraSalida.Value - t.HoraEntrada).TotalMinutes);
                TimeSpan tiempoPromedio = TimeSpan.FromMinutes(promedioMinutos);

                Console.WriteLine($"Permanencia promedio:         {(int)tiempoPromedio.TotalHours} h {tiempoPromedio.Minutes} min");
            }
            else
            {
                Console.WriteLine("Permanencia promedio:         N/A (ningún vehículo ha salido aún)");
            }
        }

    }
}



//Roitman ANDRES pALACIOS USGSH