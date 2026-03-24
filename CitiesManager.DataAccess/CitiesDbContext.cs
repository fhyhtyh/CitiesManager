using CitiesManager.DataAccess.Identity;
using CitiesManager.DataAccess.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CitiesManager.DataAccess;

public class CitiesDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
	public DbSet<City> Cities { get; set; }
	public CitiesDbContext(DbContextOptions options) : base(options)
	{

	}
	public CitiesDbContext()
	{

	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<City>(entity =>
		{
			entity.HasKey(e => e.Id);
		});

	}

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		base.OnConfiguring(optionsBuilder);
	}
}
