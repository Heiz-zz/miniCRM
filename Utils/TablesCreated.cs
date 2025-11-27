using System;
using MySql.Data.MySqlClient;

namespace APSBackendDemo.Utils
{
    public class TablesCreated
    {
        public void CreateDBForWorkingAnApp()
        {
            string connectionString = "server=127.0.0.1;uid=root;pwd=zero0987;database=mysql;port=3306;";

            try{
                using(var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string queryForCreateClientsDB = "CREATE DATABASE IF NOT EXISTS clientsdb;";
                    using(var command = new MySqlCommand(queryForCreateClientsDB, conn))
                    {
                        command.ExecuteNonQuery();
                    }

                    string queryForCreateOrdersDB = "CREATE DATABASE IF NOT EXISTS ordersdb";   
                    using(var command = new MySqlCommand(queryForCreateOrdersDB, conn))
                    {
                        command.ExecuteNonQuery();
                    }
                }

                string connectionString_clientsdb = "server=127.0.0.1;uid=root;pwd=zero0987;database=clientsdb;port=3306;";
                using(var conn = new MySqlConnection(connectionString_clientsdb))
                {
                    conn.Open();
                    string queryForCreateTable_clientsdb = "CREATE TABLE IF NOT EXISTS clients_information(" +
                                                            "id int NOT NULL PRIMARY KEY AUTO_INCREMENT COMMENT 'Primary Key'," +
                                                            "first_name VARCHAR(50) NOT NULL," +
                                                            "last_name VARCHAR(50) NOT NULL," +
                                                            "email VARCHAR(255) NOT NULL," +
                                                            "phone VARCHAR(20) NOT NULL," +
                                                            "created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP" +
                                                            ")";

                    using(var command = new MySqlCommand(queryForCreateTable_clientsdb, conn))
                    {
                            command.ExecuteNonQuery();
                    }
                }
                
                string connectionString_ordersdb = "server=127.0.0.1;uid=root;pwd=zero0987;database=ordersdb;port=3306;";
                using(var conn = new MySqlConnection(connectionString_ordersdb))
                {
                    conn.Open();
                    string queryForCreateTable_ordersdb = "CREATE TABLE IF NOT EXISTS orders(" +
                                                            "id int NOT NULL PRIMARY KEY AUTO_INCREMENT COMMENT 'Primary Key'," +
                                                            "name VARCHAR(50) NOT NULL," +
                                                            "status VARCHAR(15)," +
                                                            "created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP" +
                                                            ")";
                    using(var command = new MySqlCommand(queryForCreateTable_ordersdb, conn))
                    {
                        command.ExecuteNonQuery();
                    }
                                                        
                }
            } catch(Exception ex)
            {
                System.Console.WriteLine($"Error: {ex}");
            }
        }
    }
}