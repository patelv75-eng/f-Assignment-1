using Microsoft.EntityFrameworkCore;
using System;

namespace Assignment1
{
	
	/// <summary>
	/// Entity Framework Core database context for the application.
	/// Contains DbSet properties for each entity type.
	/// </summary>
	public class AppDbContext : DbContext
	{
		/// <summary>
		/// Blogs table mapping.
		/// </summary>
		public DbSet<Blog> Blogs { get; set; }

		/// <summary>
		/// BlogTypes table mapping.
		/// </summary>
		public DbSet<BlogType> BlogTypes { get; set; }

		/// <summary>
		/// Posts table mapping.
		/// </summary>
		public DbSet<Post> Posts { get; set; }

		/// <summary>
		/// PostTypes table mapping.
		/// </summary>
		public DbSet<PostType> PostTypes { get; set; }

		/// <summary>
		/// Users table mapping.
		/// </summary>
		public DbSet<User> Users { get; set; }

		/// <summary>
		/// Configures the database connection. Reads connection string from the
		/// EFCORE_CONNECTION environment variable if present, otherwise uses a default.
		/// </summary>
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			var connFromEnv = Environment.GetEnvironmentVariable("EFCORE_CONNECTION");
			var defaultConn = @"Server=localhost;Database=master;Trusted_Connection=True;";
			var connectionString = string.IsNullOrWhiteSpace(connFromEnv) ? defaultConn : connFromEnv;

			optionsBuilder.UseSqlServer(connectionString);
		}
	}
}