using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Ontrak.PO.Persistence;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<OntrakPODbContext>
{
    public OntrakPODbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<OntrakPODbContext>();
        builder.UseSqlServer("Server=localhost;Database=OntrakPO;Trusted_Connection=True;Encrypt=False;");
        return new OntrakPODbContext(builder.Options);
    }
}
