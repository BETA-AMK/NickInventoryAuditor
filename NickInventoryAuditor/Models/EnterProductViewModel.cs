using NickInventoryAuditor.DataAccess.Models;

namespace NickInventoryAuditor.Models;

public class EnterProductViewModel
{
    public required Product Product { get; set; }
    public int StoreId { get; set; }
    public int StageNumber { get; set; }
}
