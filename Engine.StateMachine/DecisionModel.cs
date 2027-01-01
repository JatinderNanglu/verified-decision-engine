namespace Engine.StateMachine;

/// <summary>
/// Formal DFA state set Q for vendor payout decisions.
/// Terminal states (F): Disbursed, Rejected, Cancelled, Halted.
/// </summary>
public enum DecisionState
{
    Draft,               // q0: Initial state
    SyntaxVerified,      // Passed Engine.GrammarParser CFG check (Phase 1, Day 18)
    PolicyVerified,      // Passed Z3 SMT compliance check (Phase 2)
    PendingDualApproval, // High-value or flagged payout awaiting HITL signal (Phase 4)
    ScheduledForPayout,  // Passed OR-Tools capacity/routing allocation (Phase 3)
    Disbursed,           // Accepting terminal state
    Rejected,            // Rejecting terminal state
    Cancelled,           // Terminal state (caller aborted)
    Halted               // Terminal safety state (max-step / timeout guardrail tripped)
}

/// <summary>
/// Formal DFA input alphabet Σ.
/// </summary>
public enum DecisionEvent
{
    SyntaxPassed,
    SyntaxFailed,
    PolicyPassed,
    PolicyFailed,
    DualApprovalRequired,
    DualApprovalGranted,
    DualApprovalDenied,
    CapacityAllocated,
    PayoutDisbursed,
    CancelRequested,
    GuardrailTripped
}

/// <summary>
/// Explicit error classification for failed transitions.
/// </summary>
public enum TransitionErrorCode
{
    IllegalTransition,
    TerminalState
}

/// <summary>
/// Explicit typed error for illegal transitions (no silent catch-alls).
/// </summary>
public sealed record TransitionError(
    DecisionState From,
    DecisionEvent Event,
    TransitionErrorCode Code,
    string Reason);

/// <summary>
/// Minimal zero-exception Result type for deterministic transitions.
/// </summary>
public readonly record struct TransitionResult
{
    public bool IsSuccess { get; }
    public DecisionState NextState { get; }
    public TransitionError? Error { get; }

    private TransitionResult(DecisionState nextState)
    {
        IsSuccess = true;
        NextState = nextState;
        Error = null;
    }

    private TransitionResult(TransitionError error)
    {
        IsSuccess = false;
        NextState = error.From;
        Error = error;
    }

    public static TransitionResult Ok(DecisionState nextState) => new(nextState);

    public static TransitionResult Fail(
        DecisionState from,
        DecisionEvent evt,
        TransitionErrorCode code,
        string reason)
        => new(new TransitionError(from, evt, code, reason));
}
