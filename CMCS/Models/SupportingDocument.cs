using System;
using System.ComponentModel.DataAnnotations;

namespace CMCS.Models
{
    public class SupportingDocument
    {
        [Key]
        public int DocId { get; set; }

        public int ClaimId { get; set; }
        public Claim Claim { get; set; }

        [MaxLength(260)]
        public string FileName { get; set; }

        [MaxLength(1024)]
        public string FilePath { get; set; }

        public DateTime UploadedAt { get; set; }
    }
}