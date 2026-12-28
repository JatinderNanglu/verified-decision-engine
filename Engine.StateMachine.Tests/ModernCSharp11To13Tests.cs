using Engine.StateMachine;

namespace Engine.StateMachine.Tests;

public sealed class ModernCSharp11To13Tests
{
    [Fact]
    public void ClassifyCommand_MachineListPatterns_AddParamsSpan()
    {
        var guard = new GuardHelpers();

        Assert.Equal("DUAL_APPROVAL_REQUIRED", guard.ClassifyCommand("PAY","25000"));
        Assert.Equal("STANDARD_PAYOUT", guard.ClassifyCommand("PAY","500"));
        Assert.Equal("MANUAL_HOLD", guard.ClassifyCommand("HOLD", "VENDOR-99", "AML"));
        Assert.Equal("INVALID_COMMAND", guard.ClassifyCommand("UNKNOWN"));
    }

    [Fact]
    public void PeakFirst_WorksWithRefStructGeneric()
    {
        ReadOnlySpan<byte> payload = "PAY"u8;
        var cursor = new ByteCursor(payload);

        Assert.Equal((byte)'P', GuardHelpers.PeekFirst(ref cursor));
    }
}
