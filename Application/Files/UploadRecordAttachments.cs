using Domain;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Files
{

    public class UploadRecordAttachments
    {
        public int Id { get; set; }
        public string AttachmentType { get; set; }
        public int RecordTypeId { get; set; }
        public int RecordId { get; set; }
        public string MediaType { get; set; }
        public string DocumentName { get; set; }

        public List<IFormFile> FormFiles { get; set; }


    }

}
