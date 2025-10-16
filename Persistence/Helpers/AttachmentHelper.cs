using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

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
    }

}
