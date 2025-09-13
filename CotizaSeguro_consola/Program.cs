using CotizaSeguro_consola.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CotizaSeguro_consola
{
    class Program
    {
        static void Main(string[] args)
        {
            InsuranceQuoter_MarshLorant_Service insuranceQuoter_MarshLorant_Service = new InsuranceQuoter_MarshLorant_Service();


            insuranceQuoter_MarshLorant_Service.InsuranceQuoter(51288);
            insuranceQuoter_MarshLorant_Service.InsuranceQuoter(51217);
            insuranceQuoter_MarshLorant_Service.InsuranceQuoter(45155);
            insuranceQuoter_MarshLorant_Service.InsuranceQuoter(36183);

        }
    }
}
