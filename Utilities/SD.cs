namespace Utilities
{
    public static class SD
    {

        public const string Role_Admin = "Admin";
        public const string Role_Manager = "Manager";
        public const string Role_Member = "Member";

        public static string[] Roles = new string[] { Role_Admin, Role_Manager, Role_Member };

        public enum RequestStatus
        {
            Accepted = 1,
            Pending = 2,
            Rejected = 3,
            Canceled = 4
        }

        public enum CalendarEventType
        {
            Holiday = 1,
            Leave = 2,
            Wfh = 3
        }

        public enum RequestTypes
        {
            Annual = 1,
            Sick = 2,
            Unpaid = 3,
            Marriage = 4,
            Maternity = 5,
            Paternity = 6,
            Bereavement = 7,
            WorkFromHome = 8
        }

        public enum AttachmentTypes
        {
            AdditionalDocuments = 1,
            Handbook = 2,
            Feed = 3,
            Profile = 4,
        }

        public enum MediaTypes
        {
            pdf = 1,
            png = 2,
            jpeg = 3,
            jpg = 4
            
        }
    }
}
