using Lesson_6_EF_DbFirst_1.DAL;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Lesson_6_EF_DbFirst_1.Contexts;


class AppDbContext : DbContext
{
    public DbSet<Product> Product { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=TestDB;Integrated Security=True;Connect Timeout=30;";

        optionsBuilder.UseSqlServer(connStr);

        base.OnConfiguring(optionsBuilder);
    }

}
