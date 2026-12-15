using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlClient.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using Restaurant_Managment_Sys.components;

namespace Restaurant_Managment_Sys.components
{
    public class Category
    {
        public Category(SqlDataReader values)
        {
            Console.WriteLine(values);
            int index = 1;

            while (values.Read())
            {
                Console.WriteLine("Press " + index++ + " SELECT " + values["names"]);

            }
            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine("");
           
            Console.Write("Enter Choise:");
                
            int choise = int.Parse(Console.ReadLine());
            Restaurant_Managment_Sys.components.Product productcomponent = new Product(choise);


        }
    }
}
