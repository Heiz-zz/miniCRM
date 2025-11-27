using System;
using System.Threading.Tasks;
using APSBackendDemo.Services;
using APSBackendDemo.Utils;
using MySql.Data.MySqlClient;
using System.Reflection;

namespace APSBackendDemo
{
    class Program
    {
        public static async Task Main(string[] args)
        {
            string assemblyPath = Assembly.GetExecutingAssembly().Location;
            string directoryPath = Path.GetDirectoryName(assemblyPath);
            System.Console.WriteLine(directoryPath);

            string path = directoryPath.Substring(0, directoryPath.Length - 6);
            string currentPath = path + "connectionString.txt";
            
            string context = File.ReadAllText(currentPath);
            if (string.IsNullOrEmpty(context))
            {
                if (!File.Exists(currentPath))
                {
                    File.Create(currentPath);
                }
                ConsoleUI ui = new ConsoleUI();
                await ui.CreateConnectionStringUI(currentPath);
            }

            TablesCreated tablesCreated = new TablesCreated();
            tablesCreated.CreateDBForWorkingAnApp();

            ConsoleUI UI = new ConsoleUI();
            UI.Start(currentPath);
            
        }
    }
}