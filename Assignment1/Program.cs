using Microsoft.EntityFrameworkCore;

namespace Assignment1
{
	internal class Program
	{
		static void Main(string[] args)
		{
			using (var context = new AppDbContext())
			{
				// Create some sample users and save them to the database
				var user1 = new User { Name = "varun patel", EmailAddress = "patelv75@email.com", PhoneNumber = "4555458515" };
				var user2 = new User { Name = "domino's", EmailAddress = "domino's@email.com", PhoneNumber = "666262652" };
				var user3 = new User { Name = "red swan", EmailAddress = "redswan@email.com", PhoneNumber = "646126865" };
				var user4 = new User { Name = "74 pizza", EmailAddress = "74pizza@email.com", PhoneNumber = "5466546556" };
				var user5 = new User { Name = "boston", EmailAddress = "boston@email.com", PhoneNumber = "8464849898" };

				context.Users.AddRange(user1, user2, user3, user4, user5);
				context.SaveChanges();
				Console.WriteLine("5 users added!");

				// Create a new post and associate it with the first user
				var newPost = new Post
				{
					Title = "My First Post",
					Content = "Hello from EF Core!",
					BlogId = 1,
					PostTypeId = 1,
					UserId = user1.UserId
				};

				context.Posts.Add(newPost);
				context.SaveChanges();
				Console.WriteLine("New post added with user!");

				// Query and print all posts with their associated user name
				Console.WriteLine("\n--- All Posts ---");

				var allPosts = context.Posts
					.Include(p => p.User)
					.ToList();

				foreach (var post in allPosts)
				{
					Console.WriteLine($"\"{post.Title}\" by {post.User?.Name ?? "Unknown"}");
				}
			}
		}
	}
}