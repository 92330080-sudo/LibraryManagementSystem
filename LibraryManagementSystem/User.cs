namespace LibraryManagementSystem
{
    public class User
    {
        public string Username { get; private set; }
        public string Password { get; set; }
        public string FullName { get; set; }

        public User(string username, string password, string fullName)
        {
            Username = username;
            Password = password;
            FullName = fullName;
        }

        public override string? ToString()
        {
            return FullName;
        }
    }
}