namespace Assignment1
{
	/// <summary>
	/// Represents a blog which can contain many posts.
	/// </summary>
	public class Blog
	{
		/// <summary>
		/// Primary key for Blog.
		/// </summary>
		public int BlogId { get; set; }

		/// <summary>
		/// URL associated with the blog.
		/// </summary>
		public string Url { get; set; } = string.Empty;

		/// <summary>
		/// Indicates whether the blog is public.
		/// </summary>
		public bool IsPublic { get; set; }

		/// <summary>
		/// Foreign key to BlogType.
		/// </summary>
		public int BlogTypeId { get; set; }

		/// <summary>
		/// Navigation property for posts within this blog.
		/// </summary>
		public List<Post> Posts { get; set; } = new List<Post>();

		/// <summary>
		/// Navigation property for the related BlogType.
		/// </summary>
		public BlogType? BlogType { get; set; }
	}
}