using StudentFeeLedger.Domain.Common;
using StudentFeeLedger.Domain.Modules.Admission.Entities;

namespace StudentFeeLedger.Domain.Modules.Students.Entities;

public class Student : BaseEntity
{
    public string StudentCode { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public string? Email { get; private set; }
    public string Phone { get; private set; } = string.Empty;

    public ICollection<Enrollment> Enrollments { get; private set; } = new List<Enrollment>();

    private Student() { }

    public Student(string studentCode, string fullName, string phone, string? email = null)
    {
        if (string.IsNullOrWhiteSpace(studentCode))
            throw new DomainException("Student code is required.", "STUDENT_CODE_REQUIRED");
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("Full name is required.", "STUDENT_NAME_REQUIRED");
        if (string.IsNullOrWhiteSpace(phone))
            throw new DomainException("Phone number is required.", "STUDENT_PHONE_REQUIRED");

        StudentCode = studentCode.Trim().ToUpperInvariant();
        FullName = fullName.Trim();
        Phone = phone.Trim();
        Email = email?.Trim();
    }
}
