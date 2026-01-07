using System.ComponentModel.DataAnnotations;

namespace NADRA_API.Models
{
    public class CitizenUpdateRequest
    {
        [Key] 
        public int RequestId { get; set; }

        [Required]
        public int CitizenId { get; set; }

        [Required]
        public string RequestedField { get; set; }

        public string OldValue { get; set; }
        public string NewValue { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime RequestedDate { get; set; } = DateTime.Now;
    }
}
