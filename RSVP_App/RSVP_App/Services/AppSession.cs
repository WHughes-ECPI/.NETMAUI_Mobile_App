namespace RSVP_App.Services;

    public class AppSession
    {
        public static bool isLoggedIn { get; set; } = false;
        public static bool isGuest { get; set; } = false;

        public static int UserId { get; set; } = 0; // Default to 0, can be set to a specific value for hardcoded user if needed
        public static string Name { get; set; } = string.Empty;
        public static string Email { get; set; } = string.Empty;
        public static string Phone { get; set; } = string.Empty;

        public static string BasicAuthHeader { get; private set; } = string.Empty;

        public static void SetGuest()
        {
            isLoggedIn = false;
            isGuest = true;
            UserId = 0; // Guest users do not have a UserId
            Name = string.Empty;
            Email = string.Empty;
            Phone = string.Empty;
            BasicAuthHeader = string.Empty;
        }

        public static void SetLoggedIn(int userId, string name, string email, string phone, string basicAuthHeader)
        {
            isLoggedIn = true;
            isGuest = false;
            UserId = userId;
            Name = name;
            Email = email;
            Phone = phone;
            BasicAuthHeader = basicAuthHeader ?? "";
        }
        public static void Logout()
        {
            isLoggedIn = false;
            isGuest = false;
            Name = string.Empty;
            Email = string.Empty;
            Phone = string.Empty;
        }
}
