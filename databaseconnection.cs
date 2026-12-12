
using System;
using Microsoft.Data.SqlClient;

namespace dbconnection { 
public class databaseConnection
{
		private static string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=restaurant_management_sys_db;TrustServerCertificate=true;";	
	public static SqlConnection databaseConnection()
	{
		return new SqlConnection(connectionString);

	}





}
}