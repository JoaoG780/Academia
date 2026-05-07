using System;
using System.Collections.Generic;
using System.Text;

namespace Academia.Configurations
{
    public static class DatabaseConfig
    {



        public static string ConnectionString => @"

            Server=(localdb)\MSSQLLocalDB;
            Database=AcademiaDB;
            Trusted_Connection=True;
        ";
    }
}