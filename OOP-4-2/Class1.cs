using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceLibrary
{
    public class Banknote
    {
        public int Denomination { get; set; }
        public int Quantity { get; set; }

        public Banknote(int denomination, int quantity)
        {
            Denomination = denomination;
            Quantity = quantity;
        }

        public decimal CalculateTotal() => (decimal)Denomination * Quantity;
    }

    public class EuroConverter : Banknote
    {
        public decimal EuroRate { get; set; }

        public EuroConverter(int denomination, int quantity, decimal euroRate)
            : base(denomination, quantity)
        {
            EuroRate = euroRate;
        }

        public decimal GetTotalInEuro() => EuroRate > 0 ? CalculateTotal() / EuroRate : 0;
    }
}
