using System;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Domain;

namespace Persistance;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{ 
   public required DbSet<Activiti> Activities { get; set; }
}
