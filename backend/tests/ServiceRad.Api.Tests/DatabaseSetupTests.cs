using ServiceRad.Api.Data;

namespace ServiceRad.Api.Tests;

/// <summary>Enhetstester för hur adressen till PostgreSQL görs om (driftsättning på Render och Neon).</summary>
public class DatabaseSetupTests
{
    [Fact]
    public void Postgres_url_gors_om_till_npgsql_format()
    {
        var result = DatabaseSetup.ToNpgsql("postgresql://anna:hemligt%21@ep-test.eu-central-1.aws.neon.tech/servicerad?sslmode=require");

        Assert.Contains("Host=ep-test.eu-central-1.aws.neon.tech", result);
        Assert.Contains("Database=servicerad", result);
        Assert.Contains("Username=anna", result);
        Assert.Contains("Password=hemligt!", result);
        Assert.Contains("Port=5432", result);
        Assert.Contains("SSL Mode=Require", result);
    }

    [Fact]
    public void Adress_i_npgsql_format_lamnas_som_den_ar()
    {
        const string value = "Host=db;Database=servicerad;Username=app;Password=x";

        Assert.Equal(value, DatabaseSetup.ToNpgsql(value));
    }
}
