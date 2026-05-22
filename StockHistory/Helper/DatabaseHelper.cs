using Microsoft.Data.Sqlite;
using Newtonsoft.Json;
using StockHistory.Helper.Interface;


namespace StockHistory.Helper
{
    public class DatabaseHelper : IDatabaseHelper
    {
        private readonly string _connectionString;
        public DatabaseHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        private SqliteConnection GetConnection()
        {
            var databasePath = "Data Source ="+ _connectionString;
            // "Data Source=" + Path.Combine(AppContext.BaseDirectory, "DB", "stock.db");//"Data Source ="+ Path.GetFullPath( Path.Combine(AppContext.BaseDirectory, @"..\..\..\" + _connectionString)) ;
            var connection = new SqliteConnection(databasePath);
            connection.Open();
            return connection;
        }

        public int ExecuteQuery(string query, Dictionary<string, object> parameters)
        {

            using (var connection = GetConnection())
            using (var command = new SqliteCommand(query, connection))
            {
                foreach (var param in parameters)
                {
                    command.Parameters.AddWithValue(param.Key, param.Value);
                }

              return  command.ExecuteNonQuery();
            }
        }

        public T ExecuteScalar<T>( string query, Dictionary<string, object> parameters)
        {
            using var connection = GetConnection();
            using (var command = new SqliteCommand(query, connection))
            {
                foreach (var param in parameters)
                {
                    command.Parameters.AddWithValue(param.Key, param.Value);
                }

                string result = (string)command.ExecuteScalar();
                if (result != null)                    
                    return  JsonConvert.DeserializeObject<T>(result);
                return default(T);
            }
            
        }

        public  List<T> QueryList<T>(      
        string sql,
        Func<SqliteDataReader, T> map,
        params SqliteParameter[] parameters)
        {
            List<T> results = new List<T>();
            using var connection = GetConnection();         

                using (var command = new SqliteCommand(sql, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            T item = map(reader);
                            results.Add(item);
                        }
                    }
                }
            

            return results;
        }

        //public T ExecuteScalar<T>(string query)
        //{
        //    using var connection = GetConnection();
        //    using (var command = new SqliteCommand(query, connection))
        //    {
        //        using (var reader = command.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                stock = new Stock
        //                {
        //                    Id = reader.GetInt32(0),
        //                    Symbol = reader.GetString(1),
        //                    Price = reader.GetDecimal(2)
        //                };
        //            }
        //        }
        //    }

        //}
    }
}
