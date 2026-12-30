namespace Engine.StateMachine;

// Approach 1: C# 14 Closed-by-Convention Abstract Record Hierarchy (Zero Boxing, Heap Allocated)
public abstract record DecisionOutcomeRecord
{
    private DecisionOutcomeRecord() { } // Prevents external subclassing

    public sealed record Approved(decimal Amount, string ApproverId) : DecisionOutcomeRecord;
    public sealed record Rejected(string RuleCode, string Reason) : DecisionOutcomeRecord;
    public sealed record Escalated(string QueueName) : DecisionOutcomeRecord;
}

// Approach 2: Struct variants stored via interface (Illustrates BOXING trade-off)
public interface IDecisionOutcome { }
public readonly record struct ApprovedStruct(decimal Amount, string ApproverId) : IDecisionOutcome;
public readonly record struct RejectedStruct(string RuleCode, string Reason) : IDecisionOutcome;
public readonly record struct EscalatedStruct(string QueueName) : IDecisionOutcome;

// Approach 3: Zero-alloc Tagged Discriminated Union (C# 14/15 value-type safe pattern)
public enum OutcomeKind : byte { Approved = 1, Rejected = 2, Escalated = 3 }

public readonly record struct DecisionOutcomeValue(
    OutcomeKind Kind,
    decimal Amount = 0m,
    string? CodeOrId = null,
    string? Detail = null)
{
    public static DecisionOutcomeValue Approve(decimal amount, string approverId) =>
        new(OutcomeKind.Approved, amount, approverId);

    public static DecisionOutcomeValue Reject(string ruleCode, string reason) =>
        new(OutcomeKind.Rejected, CodeOrId: ruleCode, Detail: reason);

    public static DecisionOutcomeValue Escalate(string queueName) =>
        new(OutcomeKind.Escalated, CodeOrId: queueName);
}

public static class UnionComparison
{
    public static string DescribeRecord(DecisionOutcomeRecord outcome) => outcome switch
    {
        DecisionOutcomeRecord.Approved a => $"APPROVED:{a.Amount}:{a.ApproverId}",
        DecisionOutcomeRecord.Rejected r => $"REJECTED:{r.RuleCode}",
        DecisionOutcomeRecord.Escalated e => $"ESCALATED:{e.QueueName}",
        _ => throw new InvalidOperationException("Unreachable in closed hierarchy")
    };

    public static string DescribeValue(DecisionOutcomeValue outcome) => outcome.Kind switch
    {
        OutcomeKind.Approved => $"APPROVED:{outcome.Amount}:{outcome.CodeOrId}",
        OutcomeKind.Rejected => $"REJECTED:{outcome.CodeOrId}",
        OutcomeKind.Escalated => $"ESCALATED:{outcome.CodeOrId}",
        _ => throw new InvalidOperationException($"Unknown outcome kind: {outcome.Kind}")
    };
}
