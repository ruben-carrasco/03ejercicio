using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.DataResources
{
    public class Connection
    {
        public static string GetConnectionString() { 
            return "Server=carrasco.database.windows.net;Database=PersonaDB;User Id=Prueba;Password=Try12345.;";
        }
    }
}
