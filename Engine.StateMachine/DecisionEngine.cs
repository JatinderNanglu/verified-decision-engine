namespace Engine.StateMachine;

public static class DecisionEngine
{
    public static bool IsTerminal(DecisionState state) => state switch
    {
        DecisionState.Disbursed or
        DecisionState.Rejected or
        DecisionState.Cancelled or
        DecisionState.Halted => true,

        DecisionState.Draft or
        DecisionState.SyntaxVerified or
        DecisionState.PolicyVerified or
        DecisionState.PendingDualApproval or
        DecisionState.ScheduledForPayout => false,

        _ => throw new ArgumentOutOfRangeException(nameof(state), state, "Unmapped DecisionState.")
    };

    public static TransitionResult Transition(DecisionState current, DecisionEvent @event)
    {
        // Terminal states (F ⊆ Q) reject every event explicitly
        if (IsTerminal(current))
        {
            return TransitionResult.Fail(
                current,
                @event,
                TransitionErrorCode.TerminalState,
                $"State '{current}' is terminal; event '{@event}' is forbidden.");
        }

        // Total transition function δ(q, σ) — zero silent catch-alls
        return (current, @event) switch
        {
            // Global safety/cancel exits from any non-terminal state
            (var state, DecisionEvent.GuardrailTripped) =>
                TransitionResult.Ok(DecisionState.Halted),
            (var state, DecisionEvent.CancelRequested) =>
                TransitionResult.Ok(DecisionState.Cancelled),

            // Draft
            (DecisionState.Draft, DecisionEvent.SyntaxPassed) =>
                TransitionResult.Ok(DecisionState.SyntaxVerified),
            (DecisionState.Draft, DecisionEvent.SyntaxFailed) =>
                TransitionResult.Ok(DecisionState.Rejected),

            // SyntaxVerified
            (DecisionState.SyntaxVerified, DecisionEvent.PolicyPassed) =>
                TransitionResult.Ok(DecisionState.PolicyVerified),
            (DecisionState.SyntaxVerified, DecisionEvent.PolicyFailed) =>
                TransitionResult.Ok(DecisionState.Rejected),

            // PolicyVerified
            (DecisionState.PolicyVerified, DecisionEvent.DualApprovalRequired) =>
                TransitionResult.Ok(DecisionState.PendingDualApproval),
            (DecisionState.PolicyVerified, DecisionEvent.CapacityAllocated) =>
                TransitionResult.Ok(DecisionState.ScheduledForPayout),

            // PendingDualApproval
            (DecisionState.PendingDualApproval, DecisionEvent.DualApprovalGranted) =>
                TransitionResult.Ok(DecisionState.ScheduledForPayout),
            (DecisionState.PendingDualApproval, DecisionEvent.DualApprovalDenied) =>
                TransitionResult.Ok(DecisionState.Rejected),

            // ScheduledForPayout
            (DecisionState.ScheduledForPayout, DecisionEvent.PayoutDisbursed) =>
                TransitionResult.Ok(DecisionState.Disbursed),

            // Explicit illegal transition (fail closed with typed error)
            var (state, evt) => TransitionResult.Fail(
                state,
                evt,
                TransitionErrorCode.IllegalTransition,
                $"Illegal transition: ({state}, {evt}).")
        };
    }
}
