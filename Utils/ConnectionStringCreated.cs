using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using System.Reflection;

namespace APSBackendDemo.Utils
{
    public class ConnectionStringCreated
    {
        public async Task<string> Created(string server, string uid, string password, string database, int port, string directoryPath)
        {
            string connectionString = $"server={server};uid={uid};pwd={password};database={database};port={port}";

            using(StreamWriter writer = new StreamWriter(directoryPath, false))
            {
                await writer.WriteLineAsync(connectionString);
            }

            return connectionString;
        }
    }
}