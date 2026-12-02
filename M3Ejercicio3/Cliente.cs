using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3Ejercicio3
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Ciudad { get; set; }
        public decimal Saldo { get; set; }

        public override string ToString()
        {
            return $"Id: {Id} | {Nombre} | {Ciudad} | Saldo: {Saldo:C2}";
        }
    }
}
