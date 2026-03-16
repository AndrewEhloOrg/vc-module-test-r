using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using AndrewEhloOrg.TestR.Data.Repositories;

namespace AndrewEhloOrg.TestR.Data.SqlServer;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TestRDbContext>
{
    public TestRDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<TestRDbContext>();
        var connectionString = args.Length != 0 ? args[0] : "Server=(local);User=virto;Password=virto;Database=VirtoCommerce3;";

        builder.UseSqlServer(
            connectionString,
            options => options.MigrationsAssembly(typeof(SqlServerDataAssemblyMarker).Assembly.GetName().Name));

        return new TestRDbContext(builder.Options);
    }
}
