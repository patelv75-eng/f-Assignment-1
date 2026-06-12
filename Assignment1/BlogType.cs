using System.Collections.Generic;

namespace Assignment1
{
	/// <summary>
	/// Represents a category or type for blog entries.
	/// </summary>
	public class BlogType
	{
		/// <summary>
		/// Primary key identifier for the BlogType.
		/// </summary>
		public int BlogTypeId { get; set; }

		/// <summary>
		/// Current status of the blog type (e.g. Active, Inactive).
		/// </summary>
		public string Status { get; set; }

		/// <summary>
		/// Display name for the blog type.
		/// </summary>
		public string Name { get; set; }

		/// <summary>
		/// Optional description providing more details about the blog type.
		/// </summary>
		public string Description { get; set; }

		/// <summary>
		/// Blogs that belong to this BlogType.
		/// </summary>
		public List<Blog> Blogs { get; set; }
	}
}