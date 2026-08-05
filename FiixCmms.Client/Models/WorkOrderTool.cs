namespace FiixCmms.Client.Models;

/// <summary>
/// Represents a record in the 'WorkOrderTool' table.
/// </summary>
public partial class WorkOrderTool : ClientCmmsDto
{
    public long? Id { get; set; }
    public DateTime? DttUsedFrom { get; set; }
    public DateTime? DttUsedUntil { get; set; }
    public long? IntAssetID { get; set; }
    public long? IntWorkOrderID { get; set; }
}

