using CrudUsuarios.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudUsuarios.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Esta tabla se mapea a la tabla "Users" en tu base de datos (DBeaver)
    public DbSet<User> Users { get; set; }
}
