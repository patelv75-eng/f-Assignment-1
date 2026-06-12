namespace Assignment1
{
	/// <summary>
	/// Represents a type/category of a post (e.g. Announcement, Tutorial).
	/// </summary>
	public class PostType
	{
		/// <summary>
		/// Primary key for the PostType.
		/// </summary>
		public int PostTypeId { get; set; }

		/// <summary>
		/// Status of the post type (Active/Inactive).
		/// </summary>
		public string Status { get; set; }

		/// <summary>
		/// Display name for the post type.
		/// </summary>
		public string Name { get; set; }

		/// <summary>
		/// Optional description for the post type.
		/// new
		/// </summary>
		public string Description { get; set; }

		/// <summary>
		/// Navigation property for posts of this type.
		/// </summary>
		public List<Post> Posts { get; set; }
	}
}