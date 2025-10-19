using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;
using static Utilities.SD;

namespace Persistence.Helpers
{
    public static class AttachmentHelper
    {
        private static readonly HashSet<string> StaticNameTypes =
        [
            SD.AttachmentTypes.Handbook.ToString(),
            SD.AttachmentTypes.Procedure.ToString()
        ];

        public static bool UsesOriginalFileName(string attachmentType) =>
            StaticNameTypes.Contains(attachmentType);

        private static readonly HashSet<AttachmentTypes> skipTypes =
        [
            AttachmentTypes.Boost,
            AttachmentTypes.Agreement,
            AttachmentTypes.NDA,
            AttachmentTypes.Certificates,
            AttachmentTypes.Degrees
        ];

        public static bool ShouldFetchExisting(AttachmentTypes attachmentType) =>
            !skipTypes.Contains(attachmentType);
    }

}
