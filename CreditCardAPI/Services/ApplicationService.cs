using CreditCardAPI.Data;
using CreditCardAPI.DTOs;
using CreditCardAPI.Models;

namespace CreditCardAPI.Services;

public class ApplicationService
{
    private readonly CreditCardDbContext _context;

    public ApplicationService(CreditCardDbContext context)
    {
        _context = context;
    }

    public string Apply(ApplicationRequestDto dto)
    {
        if (DateTime.Now.Year - dto.DateOfBirth.Year < 18)
            throw new Exception("Applicant must be above 18");

        var applicant = _context.Applicants
            .FirstOrDefault(a => a.PAN == dto.PAN);

        if (applicant == null)
        {
            applicant = new Applicant
            {
                FullName = dto.FullName,
                DateOfBirth = dto.DateOfBirth,
                PAN = dto.PAN,
                AnnualIncome = dto.AnnualIncome
            };
            _context.Applicants.Add(applicant);
            _context.SaveChanges();
        }

        var lastApp = _context.CreditCardApplications
            .Where(a => a.ApplicantId == applicant.Id &&
                   a.AppliedAt >= DateTime.Now.AddMonths(-6))
            .FirstOrDefault();

        if (lastApp != null)
            throw new Exception("Application already exists in last 6 months");

        //int creditScore = new Random().Next(650, 900);
        //decimal creditLimit = CalculateLimit(dto.AnnualIncome);

        //var application = new CreditCardApplication
        //{
        //    ApplicantId = applicant.Id,
        //    CreditScore = creditScore,
        //    CreditLimit = creditLimit
        //};

        //_context.CreditCardApplications.Add(application);
        //_context.SaveChanges();

        int creditScore = new Random().Next(650, 900);
        decimal creditLimit = CalculateLimit(dto.AnnualIncome);

        string status;

        if (creditScore > 800)
        {
            status = "Approved";
        }
        else
        {
            status = "Rejected";
        }

        var application = new CreditCardApplication
        {
            ApplicantId = applicant.Id,
            CreditScore = creditScore,
            CreditLimit = creditLimit,
            Status = status
        };

        _context.CreditCardApplications.Add(application);
        _context.SaveChanges();

        return application.ApplicationNumber.ToString();
    }

    private decimal CalculateLimit(decimal income)
    {
        if (income <= 200000) return 50000;
        if (income <= 300000) return 75000;
        if (income <= 500000) return 100000;
        return 0;
    }
}
