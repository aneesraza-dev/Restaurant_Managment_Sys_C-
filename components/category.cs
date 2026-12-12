using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlClient.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_Managment_Sys.components
{
    public class category
    {
        public category(SqlDataReader values)
        {
      Console.WriteLine(values);
            int index = 1;
           
            while (values.Read())
            {
                Console.WriteLine("Press " + index++ + " SELECT Category" + values["names"]);
            }
            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine("");
            Console.Write("Enter Choise:");
            int choise = int.Parse(Console.ReadLine());

        }
        
}
}
