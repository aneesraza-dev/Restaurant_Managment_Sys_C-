
using System;
using Microsoft.Data.SqlClient;

namespace dbconnection { 
public class databaseConnection
{
		private static string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=restaurant_management_sys_db;TrustServerCertificate=true;";	
	public  SqlConnection  getconnection()
	{

			SqlConnection obj = new SqlConnection(connectionString);

			return obj;

	}





}
}