namespace FiixCmms.Client.Models;

/// <summary>
/// Represents a record in the 'MoveBack' table.
/// </summary>
public partial class MoveBack : ClientCmmsDto
{
    public long? Id { get; set; }
    public DateTime? DttDateCanceled { get; set; }
    public DateTime? DttDateConfirmed { get; set; }
    public DateTime? DttDateCreated { get; set; }
    public DateTime? DttDateRequested { get; set; }
    public DateTime? DttMoveBackDate { get; set; }
    public long? IntConfirmedByID { get; set; }
    public long? IntFromSiteID { get; set; }
    public long? IntMoveStatusID { get; set; }
    public long? IntMovedBackByUserID { get; set; }
    public long? IntRejectedByID { get; set; }
    public long? IntRequestedByID { get; set; }
    public long? IntSiteID { get; set; }
    public string? StrNotes { get; set; }
}

