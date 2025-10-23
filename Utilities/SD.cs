namespace Utilities
{
    public static class SD
    {

        public const string Role_CEO = "CEO";
        public const string Role_Admin = "Admin";
        public const string Role_Manager = "Manager";
        public const string Role_Member = "Member";

        public static string[] Roles = new string[] { Role_Admin, Role_Manager, Role_Member, Role_CEO };

        public enum RequestStatus
        {
            Accepted = 1,
            Pending = 2,
            Rejected = 3,
            Canceled = 4,
            NoDecision = 5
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
            WorkFromHome = 8,
            BusinessTrip = 9,
            Educational = 10,
            Wedding = 11,
            NSSFStatement = 12,
            Attestation = 13
        }

        public enum AttachmentTypes
        {
            AdditionalDocuments = 1,
            Handbook = 2,
            Procedure = 3,
            Feed = 4,
            Profile = 5,
            CV = 6,
            JobDescription = 7,
            Boost = 8,
            Degrees = 9,
            Certificates = 10,
            ID = 11,
            Passport = 12,
            Agreement = 13,
            NDA = 14
        }
        public enum MediaTypes
        {
            pdf = 1,
            png = 2,
            jpeg = 3,
            jpg = 4,
            mp4 = 5,
            gif = 6,
            webp = 7,
            mov = 8,
            avi = 9,
            mkv = 10,
            webm = 11,
            docx = 12,
            xlsx = 13,
            pptx = 14,
            txt = 15
        }
    }
}
