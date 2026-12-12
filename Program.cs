
using System;
using dbconnection;
using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlClient.Server;
using Restaurant_Managment_Sys.components;
//class printer {
//    public void print()
//    {
//        try
//        {
//            string receipt = @"
//================================
//        ANEES RESTAURANT
//================================
//Receipt No : #1001
//Date       : 05-12-2026
//Time       : 03:30 PM
//--------------------------------
//ITEM              QTY     PRICE
//--------------------------------
//Zinger Burger      2      1100
//Cold Drink         2       200
//Fries              1       250
//--------------------------------
//Subtotal                 1550
//Discount                    50
//--------------------------------
//GRAND TOTAL              1500
//--------------------------------
//Payment Method: Cash
//Paid Amount   : Rs.1500
//Change        : Rs.0
//================================
//      THANK YOU!
//      VISIT AGAIN
//================================


//";

//            using TcpClient client =
//            //new TcpClient("127.0.0.1", 9100);
//            new TcpClient("192.168.0.124", 9100);


//            using NetworkStream stream =
//                client.GetStream();

//            byte[] initialize = { 0x1B, 0x40 };
//            stream.Write(initialize, 0, initialize.Length);

//            byte[] center = { 0x1B, 0x61, 0x01 };
//            stream.Write(center, 0, center.Length);

//            byte[] data = Encoding.ASCII.GetBytes(receipt);
//            stream.Write(data, 0, data.Length);

//            byte[] feed = { 0x1B, 0x64, 0x04 };
//            stream.Write(feed, 0, feed.Length);

//            stream.Flush();

//            Console.WriteLine("\nReceipt sent successfully!");
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine("\nPrinter Error: " + ex.Message);
//        }
//    }
//}



class Program
{
   
    static void Main()
    {

        //databaseConnection objconnection = new databaseConnection();

        //SqlConnection connection = objconnection.getconnection();
        //Console.WriteLine("Enter Your Category Name:");
        //string catename = Console.ReadLine();

        //connection.Open();

        //string query = "INSERT INTO catgory_tb (names) VALUES(@name)";

        //SqlCommand cmd = new SqlCommand(query, connection);
        //cmd.Parameters.AddWithValue("name",catename);
        //int result = cmd.ExecuteNonQuery();
        //if (result>0) {
        //    Console.WriteLine("Data Inserted Successfully!");
        //}
        //SqlDataReader reader = cmd.ExecuteReader();

        //if (reader.Read()) {

        //    while (reader.Read()) {
        //        Console.WriteLine("Category Name"+ reader["names"]);
        //    }

        //}


        //Console.WriteLine("Database Connected Sucessfully!");
        //connection.Close();


        string menu = @"
//================================================================
//              RESTAURANT MANAGEMENT SYSTEM
//================================================================
";

        Console.WriteLine(menu);
        Console.WriteLine("Press 01 to Enter MainMenu");
        Console.WriteLine("");
        Console.WriteLine("Press 02 For Total Sales");
        Console.WriteLine("");
        Console.WriteLine("Press 03 to Enter Checkout");
        Console.WriteLine("");
        Console.WriteLine("Press 04 For Order Detail");
        Console.WriteLine("");
        Console.WriteLine("Press 05 to Logout");
        Console.WriteLine("");
        Console.WriteLine("");
        Console.WriteLine("");
        Console.Write("Enter Choise:");
        int choise = int.Parse(Console.ReadLine());

        switch (choise) {
            case 1:
                Console.WriteLine("Welcome to Main Menu");

                databaseConnection objconnection = new databaseConnection();
                SqlConnection connection = objconnection.getconnection();
                connection.Open();
                string query = "SELECT * from catgory_tb";
                SqlCommand cmd = new SqlCommand(query, connection);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                Restaurant_Managment_Sys.components.category categorycomponent = new category(reader);

                   
                }

                    break;
            case 2:
                Console.WriteLine("Welcome to Total Sales of These Month");

                break;
            case 3:
                Console.WriteLine("Welcome to Checkout");

                break;
            case 4:
                Console.WriteLine("Welcome to Order Detail");

                break;
            case 5:
                Console.WriteLine("Logout Successfully!");

                break;
        }





        Console.ReadKey();







    }
}
