namespace Engine.StateMachine;

file static class RiskThresholds
{
    public const decimal EscalationLimit = 10_000m;
}

public interface ITokenCursor
{
    bool HasNext { get; }
    byte Peek();
}

public ref struct ByteCursor(ReadOnlySpan<byte> buffer) : ITokenCursor
{
    private readonly ReadOnlySpan<byte> _buffer = buffer;
    private int _pos = 0;

    public readonly bool HasNext => _pos < _buffer.Length;
    public readonly byte Peek() => _buffer[_pos];
    public void Advance() => _pos++;
}

public sealed class GuardHelpers
{
    private readonly Lock _auditLock = new();
    private int _checkedCount;

    public string ClassifyCommand(params ReadOnlySpan<string> tokens)
    {
        using (_auditLock.EnterScope())
        {
            _checkedCount++;
        }

        return tokens switch
        {
            ["PAY", var amt] when decimal.TryParse(amt, out var v) && v > RiskThresholds.EscalationLimit
                => "DUAL_APPROVAL_REQUIRED",
            ["PAY", _] => "STANDARD_PAYOUT",
            ["HOLD", ..] => "MANUAL_HOLD",
            _ => "INVALID_COMMAND"
        };
    }

    public static byte? PeekFirst<T>(ref T cursor)
        where T : struct, ITokenCursor, allows ref struct
        => cursor.HasNext ? cursor.Peek() : null;
}
