using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RFIDAttendanceSystem.database
{
    public class databaseconnector
    {
        public string connectionString = ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;
        public string  GetConnection() { 
            return connectionString ?? String.Empty; 
        }
    }
}
