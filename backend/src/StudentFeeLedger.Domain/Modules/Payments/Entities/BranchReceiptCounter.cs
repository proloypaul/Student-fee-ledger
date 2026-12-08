using StudentFeeLedger.Domain.Modules.Admin.Entities;

namespace StudentFeeLedger.Domain.Modules.Payments.Entities;

public class BranchReceiptCounter
{
    public Guid BranchId { get; private set; }
    public Branch Branch { get; private set; } = null!;

    public long LastSequence { get; private set; }
    public uint RowVersion { get; private set; }

    private BranchReceiptCounter() { }

    public BranchReceiptCounter(Guid branchId, long lastSequence = 0)
    {
        BranchId = branchId;
        LastSequence = lastSequence;
    }

    public long IncrementAndGet()
    {
        LastSequence += 1;
        return LastSequence;
    }
}
