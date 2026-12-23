using System.Text.Json;
using System.Text.Json.Nodes;

namespace Specrig;

// What a record names an answer: its error, or how it was answered.
static class Answers
{
    public const string None = "no answer";

    // As Go's codes.String() spells them, so that a refusal reads the same in either record.
    static readonly string[] codes =
    [
        "OK", "Canceled", "Unknown", "InvalidArgument", "DeadlineExceeded", "NotFound", "AlreadyExists", "PermissionDenied",
        "ResourceExhausted", "FailedPrecondition", "Aborted", "OutOfRange", "Unimplemented", "Internal", "Unavailable", "DataLoss",
        "Unauthenticated",
    ];

    public static (string? Error, string? Answered) Grpc(int code, string? reason)
    {
        var name = code < codes.Length ? codes[code] : code.ToString();
        return code == 0 ? (null, name) : (reason is null ? name : $"{name} {reason.ToLowerInvariant()}", null);
    }

    // ASP.NET's own problem types are links to the RFC, which name no refusal.
    public static (string? Error, string? Answered) Http(int status, byte[] body)
    {
        var name = $"HTTP {status}";
        if (status < 400)
        {
            return (null, name);
        }
        try
        {
            if (JsonNode.Parse(body) is JsonObject answer
                && answer["type"] is JsonValue type
                && type.TryGetValue<string>(out var refusal)
                && !Uri.IsWellFormedUriString(refusal, UriKind.Absolute))
            {
                return ($"{name} {refusal}", null);
            }
        }
        catch (JsonException)
        {
        }
        return (name, null);
    }
}
