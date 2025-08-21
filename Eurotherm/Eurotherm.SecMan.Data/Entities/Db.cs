using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SecMan.Model.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eurotherm.SecMan.Data.Entities
{
    public class Db : DbContext
    {
        public Db(bool runMigration = false)
        {
            var configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();
            var dbPathConfig = configuration.GetSection("DBPath").Value;
            DbPath = System.IO.Path.Join(dbPathConfig, "SecMan.db");
            if (runMigration) Database.Migrate();
        }


        public Db(DbContextOptions<Db> options, string databaseFile)
        : base(options)
        {
            DbPath = databaseFile;
        }


        public DbSet<Product> Product { get; set; }


        public string DbPath { get; }


        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            if (!options.IsConfigured)
            {
                var connection = InitializeSQLiteConnection(DbPath);
                options.UseSqlite(connection);
            }
        }


        private static SqliteConnection InitializeSQLiteConnection(string databaseFile)
        {
            var configuration = new ConfigurationBuilder()
              .SetBasePath(Directory.GetCurrentDirectory())
              .AddJsonFile("appsettings.json")
              .Build();
            string dbPassword = RegistryHelper.RetrieveAndDecryptPassword(configuration);
            var connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = databaseFile,
                Password = dbPassword
            };
            return new SqliteConnection(connectionString.ToString());
        }
    }
}
