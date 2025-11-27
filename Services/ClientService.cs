using System;
using MySql.Data;
using MySql.Data.MySqlClient;
using System.Net.Mail;
using System.Text.RegularExpressions;
using ZstdSharp.Unsafe;
using System.Threading.Tasks;

namespace APSBackendDemo.Services
{
    public class AddClients
    {
        string connectionString;
        public AddClients(string _connectionString)
        {
            connectionString = _connectionString;
        }

        private string first_name, last_name, email, phone;
        public void AddClient()
        {
            try{
                int ID = GenerateRandomID();

                System.Console.Write("First name: ");
                first_name = Console.ReadLine();

                System.Console.Write("Last name: ");
                last_name = Console.ReadLine();

                System.Console.Write("Enter email: ");
                while (true)
                {
                    email = Console.ReadLine();
                    if (IsValid(email) == true)
                        break;
                    System.Console.Write("Invalid email! Try again: ");
                }

                System.Console.Write("Enter phone: ");
                phone = Console.ReadLine();

                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO clients_information (id, first_name, last_name, email, phone) VALUES (@id, @fn, @ln, @email, @phone)";

                    using (var command = new MySqlCommand(query, conn))
                    {
                        command.Parameters.AddWithValue("@id", ID);
                        command.Parameters.AddWithValue("@fn", first_name);
                        command.Parameters.AddWithValue("@ln", last_name);
                        command.Parameters.AddWithValue("@email", email);
                        command.Parameters.AddWithValue("@phone", phone);

                        command.ExecuteNonQuery();
                    }
                }

                System.Console.WriteLine($"Successfully: Client ID: {ID}");
            } catch(Exception ex)
            {
                System.Console.WriteLine($"Error: {ex}");
            }
        }

        bool IsValid(string email)
        {
            string pattern = "[.\\-_a-z0-9]+@([a-z0-9][\\-a-z0-9]+\\.)+[a-z]{2,6}";
            Match match = Regex.Match(email, pattern, RegexOptions.IgnoreCase);
            return match.Success;
            
        }

        List<int> GetID()
        {
            List<int> existingID = new List<int>();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT id FROM clients_information";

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

        int GenerateRandomID()
        {
            List<int> existingID = GetID();

            Random rng = new Random();
            int ID = rng.Next(10000000, 100000000);

            while (existingID.Contains(ID)) ;

            return ID;
        }
    }
    
    public class ShowClients
    {
        string connectionString;
        public ShowClients(string _connectionString)
        {
            connectionString = _connectionString;   
        }
        
        public void ShowAll()
        {
            using(var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT id, first_name, last_name, email, phone, created_at FROM clients_information";
                using(var command = new MySqlCommand(query, conn))
                {
                    using(MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32(0);
                            string first_name = reader.GetString(1);
                            string last_name = reader.GetString(2);
                            string email = reader.GetString(3);
                            string phone = reader.GetString(4);
                            DateTime created_at = reader.GetDateTime(5);

                            System.Console.Write("{0,5} |{1,5}", id, first_name);
                            System.Console.Write(" | {0,5} | {1,5}", last_name, email);
                            System.Console.WriteLine(" | {0,5} | {1,5}", phone, created_at);
                        }
                    }
                }
            }
        }

        public void ShowSpecific(int ID)
        {
            using(var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT first_name, last_name, email, phone, created_at FROM clients_information WHERE id = @id";

                using(var command = new MySqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@id", ID);

                    using(MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string first_name = reader.GetString("first_name");
                            string last_name = reader.GetString("last_name");
                            string email = reader.GetString("email");
                            string phone = reader.GetString("phone");
                            DateTime created_at = reader.GetDateTime("created_at");

                            System.Console.Write("{0,5} | {1,5}", first_name, last_name);
                            System.Console.Write(" | {0,5} | {1,5}", email, phone);
                            System.Console.WriteLine(" | {0,5}", created_at);
                        }
                    }
                } 
            }
        }
    }

    public class DeleteClients
    {   
        string connectionString;

        public DeleteClients(string _connectionString)
        {
            connectionString = _connectionString;
        }
        public void Delete(int ID)
        {
            using(var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE clients_information WHERE id = @id";

                using(var command = new MySqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@id", ID);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteTable()
        {
            using(var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE clients_information";

                using(var command = new MySqlCommand(query, conn))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}