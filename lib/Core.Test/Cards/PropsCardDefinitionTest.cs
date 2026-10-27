using FluentAssertions;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match.Actions;

namespace vmd.ccg.Core.Test.Cards;

public class PropsCardDefinitionTest {
  [Fact]
  public void Play_EnqueuesActions() {
    var propsCard = new PropsCardDefinition(Guid.NewGuid(), 0, 1);

    var match = TestUtils.CreateNewMatchFixture();
    var team = match.Teams[0];
    team.Score = 55;
    var player = team.Players.Values.First();
    var context = new TestResolutionContext(match);
    propsCard.Play(context, player);

    context.EnqueuedActions.Should().HaveCount(1);
    var action = context.EnqueuedActions[0];
    action.Should().BeOfType<SetScoresAction>();
    var setScoresAction = action as SetScoresAction;
    setScoresAction?.Scores.Should().HaveCount(1);
    var pair = setScoresAction?.Scores.First();
    pair?.Key.Should().Be(team);
    pair?.Value.Should().Be(56);
  }
}
