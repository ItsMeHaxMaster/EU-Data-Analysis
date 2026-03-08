using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EU_Data_Analysis
{
    internal class EconomicData
    {
        public DateTime Year { get; set; }
        public string Country { get; set; }
        public double GdpGrowth { get; set; }
        public double Inflation { get; set; }

        public EconomicData(DateTime year, string country, double gdpGrowth, double inflation)
        {
            this.Year = year;
            this.Country = country;
            this.GdpGrowth = gdpGrowth;
            this.Inflation = inflation;
        }
    }
}
