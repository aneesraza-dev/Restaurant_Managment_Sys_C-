
using System;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.Data.SqlClient;
using dbconnection;
class printer {
    public void print()
    {
        try
        {
            string receipt = @"
================================
        ANEES RESTAURANT
================================
Receipt No : #1001
Date       : 05-12-2026
Time       : 03:30 PM
--------------------------------
ITEM              QTY     PRICE
--------------------------------
Zinger Burger      2      1100
Cold Drink         2       200
Fries              1       250
--------------------------------
Subtotal                 1550
Discount                    50
--------------------------------
GRAND TOTAL              1500
--------------------------------
Payment Method: Cash
Paid Amount   : Rs.1500
Change        : Rs.0
================================
      THANK YOU!
      VISIT AGAIN
================================


";

            using TcpClient client =
            //new TcpClient("127.0.0.1", 9100);
            new TcpClient("192.168.0.124", 9100);


            using NetworkStream stream =
                client.GetStream();

            byte[] initialize = { 0x1B, 0x40 };
            stream.Write(initialize, 0, initialize.Length);

            byte[] center = { 0x1B, 0x61, 0x01 };
            stream.Write(center, 0, center.Length);

            byte[] data = Encoding.ASCII.GetBytes(receipt);
            stream.Write(data, 0, data.Length);

            byte[] feed = { 0x1B, 0x64, 0x04 };
            stream.Write(feed, 0, feed.Length);

            stream.Flush();

            Console.WriteLine("\nReceipt sent successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("\nPrinter Error: " + ex.Message);
        }
    }
}



class Program
{
   
    static void Main()
    {


        var connection = databaseConnection.databaseConnection();
        connection.Open();
        Console.WriteLine("Database Connected Sucessfully!");
        connection.Close();


        Console.ReadKey();





    }
}
