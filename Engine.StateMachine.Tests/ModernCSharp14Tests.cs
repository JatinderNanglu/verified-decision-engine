using System.Text.Json;
using Engine.StateMachine;

namespace Engine.StateMachine.Tests;

public class ModernCSharp14Tests
{
    [Fact]
    public void FieldKeyword_NormalizesAndValidates()
    {
        var payout = new VendorPayoutV2 { VendorId = "  acme-01  ", Amount = 15_000m };
        Assert.Equal("ACME-01", payout.VendorId);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new VendorPayoutV2 { VendorId = "ACME-01", Amount = 0m });
    }

    [Fact]
    public void ExtensionMembers_And_NullConditionalAssignment_Work()
    {
        VendorPayoutV2? payout = new() { VendorId = "V1", Amount = 12_500m };
        payout?.AuditNote = "Verified threshold";

        Assert.True(payout!.RequiresDualApproval);
        Assert.Equal(10_000m, VendorPayoutV2.HighValueThreshold);
        Assert.Equal("Verified threshold", payout.AuditNote);

        VendorPayoutV2? nullPayout = null;
        nullPayout?.AuditNote = "Should not throw";
        Assert.Null(nullPayout);
    }

    [Fact]
    public void ImplicitSpanConversion_And_StrictJsonContext_Work()
    {
        string[] tags = ["STD", "RISK_HIGH", "RISK_AML"];
        Assert.Equal(2, SpanConversionCheck.CountHighValueTags(tags));

        var json = """{"vendorId":"v9","amount":5000,"unexpectedField":123}""";
        Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize(json, EngineJsonContext.Default.VendorPayoutV2));
    }
}
