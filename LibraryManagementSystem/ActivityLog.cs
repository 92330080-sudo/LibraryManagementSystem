namespace LibraryManagementSystem
{
    // One row of the ActivityLog table:
    // every Add / Edit / Delete is saved here in the same transaction
    public class ActivityLog
    {
        public int LogID { get; private set; }
        public string ActionType { get; set; }      // "Add", "Edit" or "Delete"
        public string BookTitle { get; set; }
        public string Username { get; set; }
        public DateTime ActionDate { get; set; }

        public ActivityLog(string actionType, string bookTitle, string username)
        {
            ActionType = actionType;
            BookTitle = bookTitle;
            Username = username;
            ActionDate = DateTime.Now;
        }
    }
}