namespace CreditCardAPI.Models
{
    public class Applicant
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string PAN { get; set; }
        public decimal AnnualIncome { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<CreditCardApplication> Applications { get; set; }
    }
}
