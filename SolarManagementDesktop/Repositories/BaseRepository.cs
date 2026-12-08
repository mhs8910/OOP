using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace SolarManagement
{
    // BASE CLASS for every SQL Server repository.
    // Provides shared connection creation and parameterized query/command helpers.
    public class BaseRepository
    {
        protected SqlConnection CreateConnection()
        {
            return DatabaseHelper.GetConnection();
        }

        protected int ExecuteNonQuery(string sql, Action<SqlCommand> bindParams = null)
        {
            try
            {
                using (SqlConnection conn = CreateConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        bindParams?.Invoke(cmd);
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw;
            }
        }

        protected List<T> ExecuteQuery<T>(string sql, Func<SqlDataReader, T> mapRow, Action<SqlCommand> bindParams = null)
        {
            List<T> results = new List<T>();
            try
            {
                using (SqlConnection conn = CreateConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        bindParams?.Invoke(cmd);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                results.Add(mapRow(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw;
            }
            return results;
        }
    }
}
