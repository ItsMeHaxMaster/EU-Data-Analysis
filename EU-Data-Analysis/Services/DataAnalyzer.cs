using EU_Data_Analysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EU_Data_Analysis.Services
{
    internal class DataAnalyzer
    {
        public static EconomicData HighestGrowth(List<EconomicData> data)
        {
            if (data == null || data.Count == 0)
                return null;

            return data.OrderByDescending(d => d.GdpGrowth).FirstOrDefault();
        }

        public static EconomicData LowestGrowth(List<EconomicData> data)
        {
            if (data == null || data.Count == 0)
                return null;
            return data.OrderBy(d => d.GdpGrowth).FirstOrDefault();
        }

        public static EconomicData HighestInflation(List<EconomicData> data)
        {
            if (data == null || data.Count == 0)
                return null;

            return data.OrderByDescending(d => d.Inflation).FirstOrDefault();
        }

        public static EconomicData LowestInflation(List<EconomicData> data)
        {
            if (data == null || data.Count == 0)
                return null;
            return data.OrderBy(d => d.Inflation).FirstOrDefault();
        }

        

        public static List<KeyValuePair<int, double>> AnnualGdpGrowth(List<EconomicData> data)
        {
            var list = new List<KeyValuePair<int, double>>();

            if (data == null || data.Count == 0)
            {
                return list;
            }

            for (int year = 2019; year <= 2025; year++)
            {
                var values = data
                    .Where(d => d != null && d.Year.Year == year)
                    .Select(d => d.GdpGrowth)
                    .ToList();

                double avg = 0.0;

                if (values.Count > 0)
                    avg = Math.Round(values.Average(), 2);

                list.Add(new KeyValuePair<int, double>(year, avg));
            }

            return list;
        }
    }
}