using EU_Data_Analysis;
using EU_Data_Analysis.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EU_Data_Analysis.Models
{
    internal class AverageInflation
    {
        public string CountryName { get; set; }
        public double AverageInflationRate { get; set; }
        public double TotalInflaton { get; set; }

        public static AverageInflation[] Calc(List<EconomicData> data)
        {
            if (data == null) 
                return new AverageInflation[0];

            var results = data
                .GroupBy(d => d.Country)
                .Select(c =>
                {
                    var inflations = c.Select(x => x.Inflation).ToList();
                    double avg = inflations.Count > 0 ? inflations.Average() : 0.0;

                    double compounded = 1.0;
                    foreach (var inf in inflations)
                    {
                        compounded *= (1.0 + inf / 100);
                    }
                    double total = (compounded - 1.0) * 100;

                    return new AverageInflation
                    {
                        CountryName = c.Key,
                        AverageInflationRate = avg,
                        TotalInflaton = total
                    };
                })
                .OrderByDescending(x => x.AverageInflationRate)
                .ThenBy(x => x.CountryName)
                .ToArray();

            return results;
        }
    }
}