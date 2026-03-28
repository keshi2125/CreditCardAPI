namespace CreditCardAPI.DTOs
{
    public class ApplicationRequestDto
    {
        public string FullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string PAN { get; set; }
        public decimal AnnualIncome { get; set; }
    }
}
