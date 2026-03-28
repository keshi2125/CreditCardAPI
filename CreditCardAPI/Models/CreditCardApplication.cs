namespace CreditCardAPI.Models
{
    public class CreditCardApplication
    {
        public int Id { get; set; }
        public Guid ApplicationNumber { get; set; } = Guid.NewGuid();
        public int ApplicantId { get; set; }
        public int CreditScore { get; set; }
        public decimal CreditLimit { get; set; }
        public string Status { get; set; }
        public DateTime AppliedAt { get; set; } = DateTime.Now;

        public Applicant Applicant { get; set; }
    }
}
