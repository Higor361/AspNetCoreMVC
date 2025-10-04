using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;
using P1504_MVCBiblio3_PROG21.Data;

namespace P1504_MVCBiblio3_PROG21
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<P1504_MVCBiblio3_PROG21Context>
    {
        public P1504_MVCBiblio3_PROG21Context CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var builder = new DbContextOptionsBuilder<P1504_MVCBiblio3_PROG21Context>();
            var connectionString = configuration.GetConnectionString("P1504_MVCBiblio3_PROG21Context");

            builder.UseSqlServer(connectionString);

            return new P1504_MVCBiblio3_PROG21Context(builder.Options);
        }
    }
}
