namespace Engine.StateMachine;

public sealed class PayoutRequest
{
    public required string VendorId { get; init; }
    public required decimal Amount { get; init; }
    public required string Currency { get; init; }
}

public sealed class IntakeSummary(PayoutRequest request, IEnumerable<string> baseFlags)
{
    public string VendorId { get; } = request.VendorId;
    public IReadOnlyList<string> Flags { get; } = [.. baseFlags, request.Amount > 10_000m ? "DUAL_APPRIVAL" : "STANDARD"];
}
