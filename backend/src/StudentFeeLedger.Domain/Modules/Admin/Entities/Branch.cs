using System.Text.RegularExpressions;
using StudentFeeLedger.Domain.Common;
using StudentFeeLedger.Domain.Modules.Admission.Entities;
using StudentFeeLedger.Domain.Modules.Payments.Entities;

namespace StudentFeeLedger.Domain.Modules.Admin.Entities;

public partial class Branch : BaseEntity
{
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Address { get; private set; }
    public bool IsActive { get; private set; } = true;

    public BranchReceiptCounter? ReceiptCounter { get; private set; }
    public ICollection<Enrollment> Enrollments { get; private set; } = new List<Enrollment>();
    public ICollection<Payment> Payments { get; private set; } = new List<Payment>();

    private Branch() { }

    public Branch(string code, string name, string? address = null)
    {
        if (string.IsNullOrWhiteSpace(code) || !TwoDigitCodeRegex().IsMatch(code.Trim()))
            throw new DomainException("Branch code must be a two-digit number (e.g., 01, 02).", "INVALID_BRANCH_CODE");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Branch name is required.", "BRANCH_NAME_REQUIRED");

        Code = code.Trim();
        Name = name.Trim();
        Address = address?.Trim();
    }

    [GeneratedRegex(@"^\d{2}$")]
    private static partial Regex TwoDigitCodeRegex();
}
