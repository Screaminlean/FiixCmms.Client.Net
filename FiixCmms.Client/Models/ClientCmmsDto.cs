using System.Text.Json.Serialization;

namespace FiixCmms.Client.Models;

/// <summary>
/// Base class for all CMMS DTOs. Provides support for extra fields
/// returned by the API that may not be explicitly defined in the DTO.
/// </summary>
public abstract partial class ClientCmmsDto
{
    /// <summary>
    /// The CMMS class name for this DTO, required by the Fiix API on mutating requests.
    /// Set automatically by <see cref="FiixCmmsClient.PrepareAdd{T}"/> and <see cref="FiixCmmsClient.PrepareChange{T}"/>.
    /// </summary>
    public string? ClassName { get; set; }

    /// <summary>
    /// Captures any extra fields returned by the API that are not explicitly modelled
    /// as C# properties (e.g. display-value fields like <c>dv_intCategoryID</c>).
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, object>? ExtraFields { get; set; }
}
