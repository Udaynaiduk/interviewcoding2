using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;



namespace ConsoleApp9
{
    internal sealed class Singleton
    {
       private static readonly Lazy<Singleton> singleton=new Lazy<Singleton>(()=>new Singleton());

        public readonly  SqlConnection SqlConnection;
        private Singleton()
        {
            SqlConnection = new SqlConnection("Server=INL-9SHCPL3\\SQL2022EXPRESS;Database=FlipKart;User ID=sa;Password=Pasword@123;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;MultipleActiveResultSets=True");
        }

        public static Singleton GetInstance => singleton.Value;

        public SqlConnection OpenConnection()
        {
            try
            {
                if (SqlConnection.State == System.Data.ConnectionState.Closed)
                {
                    SqlConnection.Open();
                    Console.WriteLine("Connection opened successfully.");
                    return SqlConnection;
                }
                else
                {
                    Console.WriteLine("Connection is already open.");
                    return SqlConnection;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error opening connection: {ex.Message}");
                return null;
            }
        }
        public bool CloseConnection()
        {
            try
            {
                if(SqlConnection.State==System.Data.ConnectionState.Open)
                {
                    SqlConnection.Close();
                    Console.WriteLine("Connection closed successfully.");
                    return true;
                }
                else
                {
                    Console.WriteLine("Connection is already closed.");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error closing connection: {ex.Message}");
                return false;
            }
        
        }
    }
}
