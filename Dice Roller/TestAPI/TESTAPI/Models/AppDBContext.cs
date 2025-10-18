using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TESTAPI.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<DiceRoll> DiceRolls { get; set; }
}