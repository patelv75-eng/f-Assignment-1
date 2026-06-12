namespace Assignment1
{
	/// <summary>
	/// Represents a blog post written by a user and associated with a blog and post type.
	/// </summary>
	public class Post
	{
		/// <summary>
		/// Primary key for the post.
		/// </summary>
		public int PostId { get; set; }

		/// <summary>
		/// Title of the post.
		/// </summary>
		public string Title { get; set; }

		/// <summary>
		/// Body content of the post.
		/// </summary>
		public string Content { get; set; }

		/// <summary>
		/// Foreign key referencing the Blog containing this post.
		/// </summary>
		public int BlogId { get; set; }

		/// <summary>
		/// Foreign key referencing the PostType for this post.
		/// </summary>
		public int PostTypeId { get; set; }

		/// <summary>
		/// Foreign key referencing the User who created the post.
		/// </summary>
		public int UserId { get; set; }

		/// <summary>
		/// Navigation property to the Blog entity.
		/// </summary>
		public Blog Blog { get; set; }

		/// <summary>
		/// Navigation property to the PostType entity.
		/// </summary>
		public PostType PostType { get; set; }

		/// <summary>
		/// Navigation property to the User entity.
		/// </summary>
		public User User { get; set; }
	}
}