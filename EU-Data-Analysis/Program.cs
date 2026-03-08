using EU_Data_Analysis.Models;
using EU_Data_Analysis.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EU_Data_Analysis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ensure box characters render correctly
            Console.OutputEncoding = Encoding.UTF8;

            string path = "..\\..\\eu_economic_data.csv";
            List<EconomicData> data = new List<EconomicData>();

            //Exercise 1
            try
            {
                data = CsvReader.Read(path);
            } 
            catch (Exception ex)
            {
                Console.WriteLine($"File is corrupt or doesn't exist: \n{ex.Message}");
            }
            Console.WriteLine($"Read {data.Count} records");

            //Exercise 2
            int inserted = DatabaseService.CreateTableAndInsertData(data);
            Console.WriteLine($"Inserted {inserted} rows into DB");

            //Exercise 3
            EconomicData gmax = DataAnalyzer.HighestGrowth(data);
            EconomicData gmin = DataAnalyzer.LowestGrowth(data);
            EconomicData fmax = DataAnalyzer.HighestInflation(data);
            EconomicData fmin = DataAnalyzer.LowestInflation(data);
            WriteExtremes(gmax, gmin, fmax, fmin);

            //Exercise 4
            var avgs = AverageInflation.Calc(data);
            WriteInfs(avgs);

            //Exercise 5
            var annualGdp = DataAnalyzer.AnnualGdpGrowth(data);
            WriteAnnualGdpTable(annualGdp);

            //Exercise 6
            Console.Write("\nPlease enter a country name: ");
            string country = Console.ReadLine();
            
            AverageInflation search = avgs.Where(c => c.CountryName.ToLower() == country.ToLower()).SingleOrDefault();

            if(search != null)
            {
                Console.WriteLine("\n" + new string('═', 60));
                Console.WriteLine("COUNTRY INFLATION STATISTIC");
                Console.WriteLine(new string('═', 60) + "\n");

                Console.WriteLine($"Country: {search.CountryName}" +
                    $"\nAvg Inflation: {search.AverageInflationRate:0.00}%" +
                    $"\nTotal Inflation Since 2019: {search.TotalInflaton:0.00}%");
            }
            else
                Console.WriteLine($"The country '{country}' cannot be found in the database!");

            

        }


        static void WriteExtremes(EconomicData gmax, EconomicData gmin, EconomicData fmax, EconomicData fmin)
        {
            if(gmin == null || gmax == null || fmax == null || fmin == null)
            {
                Console.WriteLine("Not enough data");
                return;
            }

            Console.WriteLine(new string('═', 60));
            Console.WriteLine("GDP GROWTH EXTREMES");
            Console.WriteLine(new string('═', 60) + "\n");

            Console.WriteLine("HIGHEST GDP GROWTH:" +
                $"\n\tCountry: {gmax.Country}" +
                $"\n\tYear: {gmax.Year.Year}" +
                $"\n\tGdp growth: {gmax.GdpGrowth}%\n");

            Console.WriteLine("LOWEST GDP GROWTH:" +
                $"\n\tCountry: {gmin.Country}" +
                $"\n\tYear: {gmin.Year.Year}" +
                $"\n\tGdp growth: {gmin.GdpGrowth}%\n");


            Console.WriteLine(new string('═', 60));
            Console.WriteLine("INFLATION EXTREMES");
            Console.WriteLine(new string('═', 60) + "\n");

            Console.WriteLine("HIGHEST INFLATION:" +
                $"\n\tCountry: {fmax.Country}" +
                $"\n\tYear: {fmax.Year.Year}" +
                $"\n\tInflation: {fmax.Inflation}%\n");

            Console.WriteLine("LOWEST INFLATION:" +
                $"\n\tCountry: {fmin.Country}" +
                $"\n\tYear: {fmin.Year.Year}" +
                $"\n\tInflation: {fmin.Inflation}%\n");
        }

        static void WriteInfs(AverageInflation[] avgs)
        {
            Console.WriteLine(new string('═', 60));
            Console.WriteLine("AVG ANNUAL INFLATION (2019-2025)");
            Console.WriteLine(new string('═', 60) + "\n");

            foreach (AverageInflation a in avgs)
                Console.WriteLine($"{a.CountryName}: " +
                    $"\n\tAverage Inflation: {a.AverageInflationRate:0.00}% " +
                    $"\n\tTotal Inflation Since 2019: {a.TotalInflaton:0.00}%\n");
        }

        static void WriteAnnualGdpTable(List<KeyValuePair<int, double>> data)
        {
            Console.WriteLine(new string('═', 60));
            Console.WriteLine("EU AVERAGE GDP GROWTH BY YEAR");
            Console.WriteLine(new string('═', 60));
            Console.WriteLine("Year\tGDP growth (%)");
            Console.WriteLine(new string('─', 60));

            foreach (var y in data)
            {
                Console.WriteLine($"{y.Key}\t{y.Value:0.00}");
            }
        }
    }
}
