using dbconnection;
using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlClient.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Restaurant_Managment_Sys.components
{
    internal class Product
    {
        public Product(int values)
        {
            //Console.WriteLine(values);
            databaseConnection objconnection = new databaseConnection();
            SqlConnection connection = objconnection.getconnection();
            connection.Open();

            string query1 = "SELECT * from catgory_tb";

            SqlCommand cmd1 = new SqlCommand(query1, connection);

            SqlDataReader reader1 = cmd1.ExecuteReader();

            int indexe = 1;
            int id=0;
            while (reader1.Read())
            {
                if (values == indexe)
                {
                    id = Convert.ToInt32(reader1["id"]);
                    break;

                }
                indexe++;
            }



            string query2 = "SELECT * from product_tb where category_fk = @id";
            SqlCommand cmd2 = new SqlCommand(query2, connection);
            cmd2.Parameters.AddWithValue("id",id);
            SqlDataReader reader2 = cmd2.ExecuteReader();
            int index = 1;

            while (reader2.Read())
            {
                Console.WriteLine("Press " + index++ + " SELECT " + reader2["names"]);

            }
            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine("");

            Console.Write("Enter Choise:");

            int choise = int.Parse(Console.ReadLine());
            //if (reader1.Read())
            //{
            //    Restaurant_Managment_Sys.components.Category categorycomponent = new Category(reader);


            //}
            //Console.WriteLine(values);
            //int index = 1;

            //while (values.Read())
            //{
            //    Console.WriteLine("Press " + index++ + " SELECT " + values["names"]);

            //}
            //Console.WriteLine("");
            //Console.WriteLine("");
            //Console.WriteLine("");

            //Console.Write("Enter Choise:");

            //int choise = int.Parse(Console.ReadLine());
        }
        
    }
}
