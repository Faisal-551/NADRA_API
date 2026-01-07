namespace NADRA_API.Models
{
    public class Citizen
    {
        public int CitizenId { get; set; }
        public string FullName { get; set; }
        public string CNIC { get; set; }
        public string FatherName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public bool IsAlive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
