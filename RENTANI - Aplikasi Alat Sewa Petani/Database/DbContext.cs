using System;
using System.Collections.Generic;
using System.Text;
using DotNetEnv;

namespace RENTANI.Database
{
    public class DbContext
    {
        public string? connStr;

        public DbContext()
        {
            Env.Load();
            connStr = Environment.GetEnvironmentVariable("CONN_STR");
        }
    }
}
