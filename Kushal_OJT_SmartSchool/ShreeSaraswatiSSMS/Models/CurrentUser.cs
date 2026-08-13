namespace ShreeSaraswatiSSMS.Models
{
    /// <summary>Represents the currently logged-in application user for this session.</summary>
    public static class CurrentUser
    {
        public static int Id { get; set; }
        public static string Username { get; set; }
        public static string FullName { get; set; }
        public static string Role { get; set; }
        public static bool IsAdministrator => Role == "Administrator";
        public static void Clear()
        {
            Id = 0;
            Username = null;
            FullName = null;
            Role = null;
        }
    }
}
