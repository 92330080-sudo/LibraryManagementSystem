namespace LibraryManagementSystem
{
    // Keeps the user who is logged in, so every form can know who is using the program
    public static class Session
    {
        public static User? CurrentUser = null;

        public static string GetUsername()
        {
            if (CurrentUser == null)
                return "unknown";
            return CurrentUser.Username;
        }
    }
}