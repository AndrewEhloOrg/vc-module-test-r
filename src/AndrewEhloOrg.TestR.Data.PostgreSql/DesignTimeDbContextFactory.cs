using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using AndrewEhloOrg.TestR.Data.Repositories;

namespace AndrewEhloOrg.TestR.Data.PostgreSql;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TestRDbContext>
{
    public TestRDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<TestRDbContext>();
        var connectionString = args.Length != 0 ? args[0] : "Server=localhost;Username=virto;Password=virto;Database=VirtoCommerce3;";

        builder.UseNpgsql(
            connectionString,
            options => options.MigrationsAssembly(typeof(PostgreSqlDataAssemblyMarker).Assembly.GetName().Name));

        return new TestRDbContext(builder.Options);
    }
}
