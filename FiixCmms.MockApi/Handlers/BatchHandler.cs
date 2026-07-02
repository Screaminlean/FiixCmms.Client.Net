using System.Text.Json;
using System.Text.Json.Nodes;

namespace FiixCmms.MockApi.Handlers;

/// <summary>
/// Handles BatchRequest by fanning out each sub-request to the appropriate handler
/// and returning the full sub-response for each operation — matching the real Fiix API.
/// </summary>
public static class BatchHandler
{
    private static readonly JsonSerializerOptions WriteOptions = new() { WriteIndented = true };

    public static string Handle(JsonElement body)
    {
        var responses = new JsonArray();

        if (!body.TryGetProperty("requests", out var requestsEl) ||
            requestsEl.ValueKind != JsonValueKind.Array)
        {
            return JsonSerializer.Serialize(new
            {
                error = new { code = -1, message = "BatchRequest missing 'requests' array" }
            }, WriteOptions);
        }

        foreach (var req in requestsEl.EnumerateArray())
        {
            string subResponseJson = DispatchSubRequest(req);

            // Pass through the full sub-response so the client receives objects,
            // totalObjects, error, etc. — matching the real Fiix API behaviour.
            try
            {
                var subNode = JsonNode.Parse(subResponseJson);
                responses.Add(subNode);
            }
            catch
            {
                // Malformed sub-response — return a minimal error envelope
                responses.Add(new JsonObject
                {
                    ["error"] = new JsonObject
                    {
                        ["code"] = -1,
                        ["message"] = "Internal mock error: malformed sub-response"
                    }
                });
            }
        }

        var batchResponse = new JsonObject { ["responses"] = responses };
        return batchResponse.ToJsonString(WriteOptions);
    }

    private static string DispatchSubRequest(JsonElement req)
    {
        if (req.TryGetProperty("name", out _))
        {
            return req.TryGetProperty("parameters", out _) || req.TryGetProperty("action", out _)
                ? RpcHandler.HandleParameterized(req)
                : RpcHandler.Handle(req);
        }

        if (req.TryGetProperty("object", out var objEl))
        {
            var hasId = objEl.ValueKind == JsonValueKind.Object &&
                        objEl.TryGetProperty("id", out var nestedId) &&
                        nestedId.ValueKind != JsonValueKind.Null;
            return hasId ? CrudHandler.Change(req) : CrudHandler.Add(req);
        }

        if (req.TryGetProperty("id", out var idEl) &&
            idEl.ValueKind != JsonValueKind.Null &&
            !req.TryGetProperty("filters", out _))
        {
            return CrudHandler.FindById(req);
        }

        return CrudHandler.Find(req);
    }
}

