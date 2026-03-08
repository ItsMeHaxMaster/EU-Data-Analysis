using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EU_Data_Analysis
{
    internal class CsvReader
    {
        public static List<EconomicData> Read(string path)
        {
            List<EconomicData> data = new List<EconomicData>();
            string line;

            using (var rdr = new StreamReader(path))
            {
                line = rdr.ReadLine();
                while ((line = rdr.ReadLine()) != null)
                {
                    string[] parts = line.Split(';');
                    if (parts.Length < 4)
                        continue;

                    DateTime date;
                    string temp = parts[0].Trim();

                    if (Int32.TryParse(temp, out int year) && temp.Length == 4)
                    {
                        date = new DateTime(year, 12, 31);
                    } 
                    else if (!DateTime.TryParse(temp, out date))
                    {
                        continue;
                    }

                    if (date.Year < 2019 || date.Year > 2025)
                        continue;

                    double.TryParse(parts[2].Trim().Replace("%", "").Replace(" ", "").Replace(".", ",").Trim(), NumberStyles.Any, CultureInfo.GetCultureInfo("hu-HU"), out double gdp);
                    double.TryParse(parts[3].Trim().Replace("%", "").Replace(" ", "").Replace(".", ",").Trim(), NumberStyles.Any, CultureInfo.GetCultureInfo("hu-HU"), out double inflation);

                    data.Add(new EconomicData(date, parts[1], gdp, inflation));
                }
            }

            return data;
        }
    }
}