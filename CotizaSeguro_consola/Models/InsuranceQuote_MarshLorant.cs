using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CotizaSeguro_consola.Models
{
    class InsuranceQuote_MarshLorant
    {
        public int IdCotizacion { get; set; }
        public int IdPaquete { get; set; }
        public int IdEstado { get; set; }
        public int IdNuevas { get; set; }
        public int IdEmpleado { get; set; }
        public int IdOperacion { get; set; }
        public int IdPlazo { get; set; }
        public int IdTipoUnidad { get; set; }
        public int IdUso { get; set; }
        public int IdDescripcion { get; set; }
        public int Modelo { get; set; }
        public int NumeroAgencia { get; set; }
        public int IdAseguradora { get; set; }
        public int IdFormaPago { get; set; }
        public decimal SumaAseguradora { get; set; }
        public decimal SumaAccesorio { get; set; }
        public decimal SumaEquipoEspecial { get; set; }
        public int IdTipoIva { get; set; }
        public int IdCliente { get; set; }
        public decimal PrimaTotal { get; set; }
        public int NumeroCredito { get; set; }
        public decimal SaldoInsoluto { get; set; }
        public int IdPlazoFinanciado { get; set; }
        public int CodigoPostal { get; set; }
        public int IdentificadorCliente { get; set; }

    }
}
