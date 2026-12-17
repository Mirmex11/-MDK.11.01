namespace ChudoObuv.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Login { get; set; }

        public string LastName { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public UserRole Role { get; set; }

        public string FullName
        {
            get { return string.Join(" ", LastName, FirstName, MiddleName).Trim(); }
        }

        public bool CanManageOrders
        {
            get { return Role == UserRole.Manager || Role == UserRole.Administrator; }
        }

        public bool CanEditOrders
        {
            get { return Role == UserRole.Administrator; }
        }
    }
}
