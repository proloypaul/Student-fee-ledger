using StudentFeeLedger.Application.Modules.Students.DTOs;
using StudentFeeLedger.Application.Modules.Students.Interfaces;
using StudentFeeLedger.Application.Modules.Students.Services;

namespace StudentFeeLedger.UnitTests;

public class StudentLedgerServiceTests
{
    private sealed class FakeStudentLedgerRepository : IStudentLedgerRepository
    {
        private readonly List<StudentListItemDto> _items;
        private readonly Dictionary<Guid, StudentDetailsDto> _details = new();

        public FakeStudentLedgerRepository(List<StudentListItemDto> items)
        {
            _items = items;
        }

        public void AddDetails(StudentDetailsDto dto) => _details[dto.StudentId] = dto;

        public Task<PagedResult<StudentListItemDto>> GetStudentsAsync(
            StudentListQuery query,
            CancellationToken cancellationToken = default)
        {
            IEnumerable<StudentListItemDto> filtered = _items;
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim().ToLowerInvariant();
                filtered = filtered.Where(s =>
                    s.Name.ToLowerInvariant().Contains(term) ||
                    s.Mobile.ToLowerInvariant().Contains(term));
            }

            var list = filtered.ToList();
            var paged = list
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToList();

            var totalPages = (int)Math.Ceiling(list.Count / (double)query.PageSize);
            return Task.FromResult(new PagedResult<StudentListItemDto>(paged, query.Page, query.PageSize, list.Count, totalPages));
        }

        public Task<StudentDetailsDto?> GetStudentDetailsAsync(Guid studentId, CancellationToken cancellationToken = default)
            => Task.FromResult(_details.TryGetValue(studentId, out var dto) ? dto : null);
    }

    [Fact]
    public async Task GetStudentsAsync_SearchByNameAndMobile_AndPagination_Work()
    {
        var items = new List<StudentListItemDto>
        {
            new(Guid.NewGuid(), "STU-1", "Rahim Ahmed", "01711000001", "Web Dev", 38250, 23000, 15250),
            new(Guid.NewGuid(), "STU-2", "Karim Hasan", "01711000002", "Web Dev", 38250, 38250, 0),
            new(Guid.NewGuid(), "STU-3", "Nusrat Jahan", "01711000003", "Data Sci", 25000, 0, 25000),
        };

        var repo = new FakeStudentLedgerRepository(items);
        var sut = new StudentLedgerService(repo);

        var byName = await sut.GetStudentsAsync(new StudentListQuery(Search: "Rahim"));
        Assert.Single(byName.Items);
        Assert.Equal("Rahim Ahmed", byName.Items[0].Name);

        var byMobile = await sut.GetStudentsAsync(new StudentListQuery(Search: "01711000002"));
        Assert.Single(byMobile.Items);
        Assert.Equal(0L, byMobile.Items[0].TotalDue);

        var page1 = await sut.GetStudentsAsync(new StudentListQuery(Page: 1, PageSize: 2));
        Assert.Equal(2, page1.Items.Count);
        Assert.Equal(3, page1.TotalCount);
        Assert.Equal(2, page1.TotalPages);
    }

    [Fact]
    public async Task GetStudentDetailsAsync_NotFound_ThrowsKeyNotFoundException()
    {
        var repo = new FakeStudentLedgerRepository([]);
        var sut = new StudentLedgerService(repo);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => sut.GetStudentDetailsAsync(Guid.NewGuid()));
    }
}
