using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace EduGrade.Data
{
    public static class DBHelper
    {
        public static string ConnectionString => "Server=localhost\\SQLEXPRESS;Database=EduGrade_DB1;Trusted_Connection=True;TrustServerCertificate=True;";
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
