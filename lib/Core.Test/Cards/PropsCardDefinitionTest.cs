using FluentAssertions;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match.Actions;
using vmd.ccg.Core.Match.Events;

namespace vmd.ccg.Core.Test.Cards;

public class PropsCardDefinitionTest {
  internal class TestResolutionContext(Core.Match.Match match, List<IAction> actions) : IResolutionContext {
    public Core.Match.Match Match => match;

    public void PublishEvent(IEvent evt) {
      throw new NotImplementedException();
    }

    void IResolutionContext.EnqueueAction(IAction action) {
      actions.Add(action);
    }
  }

  [Fact]
  public void Play_EnqueuesActions() {
    var propsCard = new PropsCardDefinition(Guid.NewGuid(), 0, 1);

    List<IAction> enqueuedActions = [];
    var match = TestUtils.CreateNewMatchFixture();
    var team = match.Teams[0];
    team.Score = 55;
    var player = team.Players.Values.First();
    propsCard.Play(new TestResolutionContext(match, enqueuedActions), player);

    enqueuedActions.Should().HaveCount(1);
    var action = enqueuedActions[0];
    action.Should().BeOfType<SetScoresAction>();
    var setScoresAction = action as SetScoresAction;
    setScoresAction?.Scores.Should().HaveCount(1);
    var pair = setScoresAction?.Scores.First();
    pair?.Key.Should().Be(team);
    pair?.Value.Should().Be(56);
  }
}
