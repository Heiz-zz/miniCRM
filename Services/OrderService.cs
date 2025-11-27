using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using APSBackendDemo.Services;
using APSBackendDemo.Utils;
using MySql.Data.MySqlClient.Authentication;

namespace APSBackendDemo.Services
{
    public class AddOrders
    {
        string connectionString;

        public AddOrders(string _connectionString)
        {
            connectionString = _connectionString;
        }
        public void AddOrder()
        {
            try{
                int ID = GenerateRandomID();
                System.Console.Write("Enter order name: ");
                string name = Console.ReadLine();

                using(var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO orders (id, name, status) VALUES (@id, @name, @status)";

                    using(var command = new MySqlCommand(query, conn))
                    {
                        command.Parameters.AddWithValue("@id", ID);
                        command.Parameters.AddWithValue("@name", name);
                        command.Parameters.AddWithValue("@status", "accepted");

                        command.ExecuteNonQuery();
                    }
                }

                System.Console.WriteLine($"Successfully! Order ID: {ID}");
            } catch(MySqlException ex)
            {
                System.Console.WriteLine($"Error: {ex}");
            } catch(Exception ex)
            {
                System.Console.WriteLine($"Error: {ex}");
            }
        }

        int GenerateRandomID()
        {
            List<int> existingID = GetID();

            Random rng = new Random();
            int ID = rng.Next(100000000, 1000000000);

            while (existingID.Contains(ID)) ;

            return ID;
        }

        List<int> GetID()
        {
            List<int> existingID = new List<int>();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT id FROM orders";

                using (MySqlCommand command = new MySqlCommand(query, conn))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            existingID.Add(reader.GetInt32(0));
                        }
                        return existingID;
                    }
                }
            }
        }
    }

    public class Editor
    {
        string connectionString;

        public Editor(string _connectionString)
        {
            connectionString = _connectionString;
        }
        string status;

        public void ShowAllOrders()
        {
            using(var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT id, name, status, created_at FROM orders";
                using(var command = new MySqlCommand(query, conn))
                {
                    using(MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32("id");
                            string name = reader.GetString("name");
                            string status = reader.GetString("status");
                            DateTime created_at = reader.GetDateTime("created_at");

                            System.Console.Write("{0,5} | {1,5}", id, name);
                            System.Console.WriteLine(" | {0,5} | {1,5}", status, created_at);
                        }
                    }
                }
            }
        }

        public void ShowSpecificOrder(int ID)
        {
            using(var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT name, status, created_at FROM orders WHERE id = @id";

                using(var command = new MySqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@id", ID);

                    using(MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string name = reader.GetString("name");
                            string status = reader.GetString("status");
                            DateTime created_at = reader.GetDateTime("created_at");

                            System.Console.Write("{0,5} | {1,5}", name, status);
                            System.Console.WriteLine(" | {0,5}", created_at);
                        }
                    }
                }
            }
        }

        public void EditStatus(int ID, byte numberOFstatus)
        {
            switch (numberOFstatus)
            {
                case 1:
                    status = "accepted";
                    break;
                case 2:
                    status = "in processing";
                    break;    
                case 3:
                    status = "completed";
                    break;    
            }

            using(var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO orders (status) VALUES (@status) WHERE id = @id";

                using(var command = new MySqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@id", ID);
                    command.Parameters.AddWithValue("@status", status);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteSpecificOrder(int ID)
        {
            using(var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE orders WHERE id = @id";

                using(var command = new MySqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@id", ID);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteAll()
        {
            using(var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE orders";

                using(var command = new MySqlCommand(query, conn))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}