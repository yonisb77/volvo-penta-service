using Microsoft.EntityFrameworkCore;

namespace ServiceRad.Api.Data;

/// <summary>
/// Samma modell som <see cref="AppDbContext"/>, men för PostgreSQL i produktionen (Render och Neon).
/// En egen klass behövs för att PostgreSQL ska ha egna migreringar i Data/PostgresMigrations.
/// </summary>
public class PostgresDbContext(DbContextOptions<PostgresDbContext> options) : AppDbContext(options);
