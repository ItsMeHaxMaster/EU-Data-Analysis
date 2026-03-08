using MySql.Data.MySqlClient;
using Mysqlx.Connection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EU_Data_Analysis
{
    internal class DatabaseService
    {
        private static string connStr = "host=localhost;username=root;password=;database=eueconomics;port=3306";

        public static int CreateTableAndInsertData(List<EconomicData> data)
        {
            int count = 0;
            using (var conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    using (var tran = conn.BeginTransaction())
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tran;

                        try
                        {
                            cmd.CommandText = "DROP TABLE IF EXISTS `economicdata`;";
                            cmd.ExecuteNonQuery();

                            cmd.CommandText = @"CREATE TABLE `economicdata` (
                                          `Id` INT NOT NULL AUTO_INCREMENT, 
                                          `CountryName` VARCHAR(255) NOT NULL, 
                                          `Year` DATE NOT NULL, 
                                          `GdpGrowth` DOUBLE NOT NULL, 
                                          `Inflation` DOUBLE NOT NULL, 
                                          PRIMARY KEY (`Id`))";
                            cmd.ExecuteNonQuery();

                            cmd.CommandText = @"INSERT INTO `economicdata` (CountryName, Year, GdpGrowth, Inflation) 
                                            VALUES (@country, @year, @gdp, @inflation);";
                            cmd.Parameters.Add(new MySqlParameter("@country", MySqlDbType.VarChar));
                            cmd.Parameters.Add(new MySqlParameter("@year", MySqlDbType.Date));
                            cmd.Parameters.Add(new MySqlParameter("@gdp", MySqlDbType.Double));
                            cmd.Parameters.Add(new MySqlParameter("@inflation", MySqlDbType.Double));

                            foreach (var d in data)
                            {
                                cmd.Parameters["@country"].Value = d.Country ?? string.Empty;
                                cmd.Parameters["@year"].Value = d.Year;
                                cmd.Parameters["@gdp"].Value = d.GdpGrowth;
                                cmd.Parameters["@inflation"].Value = d.Inflation;
                                cmd.ExecuteNonQuery();
                                count++;
                            }

                            tran.Commit();
                            return count;

                        }
                        catch (Exception ex)
                        {
                            try { tran.Rollback(); } catch (Exception e) { Console.WriteLine($"Rollback failed: {e.Message}"); }
                            Console.WriteLine($"Database operation error: {ex.Message}");
                        }

                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Error connecting to DB: {e.Message}");
                }
                return count;
            }
        }
    }
}