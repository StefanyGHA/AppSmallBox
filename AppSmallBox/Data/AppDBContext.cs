using AppSmallBox.Models;
using Microsoft.EntityFrameworkCore;

namespace AppSmallBox.Data
{
	public class AppDBContext : DbContext
	{
		public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
		{
		}
		public DbSet<Cliente> Clientes { get; set; }
	
	}
}
