using Engine.StateMachine;

namespace Engine.StateMachine.Tests;

public sealed class DecisionEngineTests
{
    [Fact]
    public void HappyPath_TransitionsFromDraftToDisbursed()
    {
        var state = DecisionState.Draft;

        var step1 = DecisionEngine.Transition(state, DecisionEvent.SyntaxPassed);
        Assert.True(step1.IsSuccess);
        Assert.Equal(DecisionState.SyntaxVerified, step1.NextState);

        var step2 = DecisionEngine.Transition(step1.NextState, DecisionEvent.PolicyPassed);
        Assert.True(step2.IsSuccess);
        Assert.Equal(DecisionState.PolicyVerified, step2.NextState);

        var step3 = DecisionEngine.Transition(step2.NextState, DecisionEvent.CapacityAllocated);
        Assert.True(step3.IsSuccess);
        Assert.Equal(DecisionState.ScheduledForPayout, step3.NextState);

        var step4 = DecisionEngine.Transition(step3.NextState, DecisionEvent.PayoutDisbursed);
        Assert.True(step4.IsSuccess);
        Assert.Equal(DecisionState.Disbursed, step4.NextState);
        Assert.True(DecisionEngine.IsTerminal(step4.NextState));
    }

    [Theory]
    [InlineData(DecisionState.Draft, DecisionEvent.PayoutDisbursed)]
    [InlineData(DecisionState.Draft, DecisionEvent.PolicyPassed)]
    [InlineData(DecisionState.SyntaxVerified, DecisionEvent.PayoutDisbursed)]
    [InlineData(DecisionState.PolicyVerified, DecisionEvent.PayoutDisbursed)]
    public void IllegalJump_ReturnsTypedIllegalTransitionError(DecisionState current, DecisionEvent evt)
    {
        var result = DecisionEngine.Transition(current, evt);

        Assert.False(result.IsSuccess);
        Assert.NotNull(result.Error);
        Assert.Equal(TransitionErrorCode.IllegalTransition, result.Error!.Code);
        Assert.Equal(current, result.NextState);
    }

    [Theory]
    [InlineData(DecisionState.Disbursed, DecisionEvent.CancelRequested)]
    [InlineData(DecisionState.Rejected, DecisionEvent.SyntaxPassed)]
    [InlineData(DecisionState.Cancelled, DecisionEvent.PolicyPassed)]
    [InlineData(DecisionState.Halted, DecisionEvent.PayoutDisbursed)]
    public void TerminalState_RejectsEveryEventExplicitly(DecisionState terminal, DecisionEvent evt)
    {
        var result = DecisionEngine.Transition(terminal, evt);

        Assert.False(result.IsSuccess);
        Assert.NotNull(result.Error);
        Assert.Equal(TransitionErrorCode.TerminalState, result.Error!.Code);
        Assert.Equal(terminal, result.NextState);
    }

    [Fact]
    public void AllStateEventPairs_AreTotalAndNeverThrow()
    {
        var allStates = Enum.GetValues<DecisionState>();
        var allEvents = Enum.GetValues<DecisionEvent>();

        foreach (var state in allStates)
        {
            foreach (var evt in allEvents)
            {
                var result = DecisionEngine.Transition(state, evt);

                // Every failed transition must carry an explicit typed error
                if (!result.IsSuccess)
                {
                    Assert.NotNull(result.Error);
                    Assert.Equal(state, result.Error!.From);
                    Assert.Equal(evt, result.Error.Event);
                }
            }
        }
    }
}
