namespace Assignment1
{
    /// <summary>
    /// Represents an application user who can create posts.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Primary key for the user.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Full name of the user.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Email address for the user.
        /// </summary>
        public string EmailAddress { get; set; } = string.Empty;

        /// <summary>
        /// Phone number for the user.
        /// </summary>
        public string PhoneNumber { get; set; } = string.Empty;

        /// <summary>
        /// Navigation property for posts authored by this user.
        /// </summary>
        public List<Post> Posts { get; set; } = new List<Post>();
    }
}