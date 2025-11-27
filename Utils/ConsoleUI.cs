using System;
using System.Runtime.InteropServices;
using APSBackendDemo.Services;
using Org.BouncyCastle.Asn1.Tsp;

namespace APSBackendDemo.Utils
{
    public class ConsoleUI
    {
        public void Start(string path)
        {
            string connectionString = File.ReadAllText(path);

            AddClients add = new AddClients(connectionString);
            ShowClients show = new ShowClients(connectionString);
            DeleteClients delete = new DeleteClients(connectionString);
            while(true)
            {
                System.Console.WriteLine("-==== miniCRM ====- ");
                System.Console.WriteLine("1. Show all clients ");
                System.Console.WriteLine("2. Add a new client ");
                System.Console.WriteLine("3. Delete a client ");
                System.Console.WriteLine("4. Find a client by ID ");
                System.Console.WriteLine("5. Orders... ");
                System.Console.WriteLine("0. Exit ");

                byte choice = Convert.ToByte(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        show.ShowAll();
                        break;
                    case 2:
                        add.AddClient();
                        break;
                    case 3:
                        System.Console.Write("Enter client ID to delete: ");
                        int IDToDelete = Convert.ToInt32(Console.ReadLine());
                        delete.Delete(IDToDelete);
                        break;
                    case 4:
                        System.Console.Write("Enter client ID to search: ");      
                        int IDToSearch = Convert.ToInt32(Console.ReadLine());
                        show.ShowSpecific(IDToSearch);
                        break;
                    case 5:
                        OrdersUI(path);
                        break;
                    case 0:
                        return;                           
                }
            }
        }

        void OrdersUI(string path)
        {
            string connectionString = File.ReadAllText(path);

            System.Console.WriteLine("Orders: ");
            System.Console.WriteLine("      1. Add order ");
            System.Console.WriteLine("      2. Change order status ");
            System.Console.WriteLine("      3. Show all orders ");
            System.Console.WriteLine("      4. Find order by ID ");
            System.Console.WriteLine("      5. Delete order ");
            System.Console.WriteLine("      6. Delete all ");
            System.Console.WriteLine("      0. Exit");

            byte choice = Convert.ToByte(Console.ReadLine());

            AddOrders addOrders = new AddOrders(connectionString);
            Editor editor = new Editor(connectionString);

            switch (choice)
            {
                case 1:
                    addOrders.AddOrder();
                    break;
                case 2:
                    System.Console.Write("Enter order ID: ");
                    int ID = Convert.ToInt32(Console.ReadLine());
                    System.Console.WriteLine("1. Accept" +
                                             "2. In processing" +
                                             "3. Completed");
                    byte numberOFstatus = Convert.ToByte(Console.ReadLine());                                             
                    editor.EditStatus(ID, numberOFstatus);
                    break;
                case 3:
                    editor.ShowAllOrders();
                    break;
                case 4: 
                    System.Console.WriteLine("Enter order ID to search: ");
                    int IDofOrder = Convert.ToInt32(Console.ReadLine());
                    editor.ShowSpecificOrder(IDofOrder);
                    break;
                case 5:
                    System.Console.Write("Enter order ID to delete: ");
                    int IDofOrderForDelete = Convert.ToInt32(Console.ReadLine());
                    editor.DeleteSpecificOrder(IDofOrderForDelete);
                    break;
                case 6:
                    editor.DeleteAll();
                    break;
                case 0:
                    break;    
            }
        }

        public async Task CreateConnectionStringUI(string filePath)
        {
            System.Console.Write("Enter Host(Default: 127.0.0.1 or localhost): ");
            string server = Console.ReadLine();
            System.Console.Write("Enter username(Default: root): ");
            string uid = Console.ReadLine();
            System.Console.Write("Enter password: ");
            string password = Console.ReadLine();
            System.Console.Write("Enter database(Default: mysql): ");
            string database = Console.ReadLine();
            System.Console.Write("Enter port(Default: 3306)");
            int port = Convert.ToInt32(Console.ReadLine());

            ConnectionStringCreated connection = new ConnectionStringCreated();
            await connection.Created(server, uid, password, database, port, filePath);
        }
    }
}