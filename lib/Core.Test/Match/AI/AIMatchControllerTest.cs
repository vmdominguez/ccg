using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match.AI;
using vmd.ccg.Core.Match.Commands;

namespace vmd.ccg.Core.Test.Match.AI;

public class AIMatchControllerTest {
  [Fact]
  public void GivenNoActivePlayer_WhenGettingCommand_ThrowsInvalidOperationException() {
    var match = TestUtils.CreateNewMatchFixture();

    Assert.Throws<InvalidOperationException>(() => AIMatchController.GetCommand(match));
  }

  [Fact]
  public void GivenActivePlayerWithoutCards_WhenGettingCommand_ReturnsEndTurnCommand() {
    var match = TestUtils.CreateMatchStartedFixture();

    var command = AIMatchController.GetCommand(match);

    Assert.Equal(new EndTurnCommand(99), command);
  }

  [Fact]
  public void GivenActivePlayerWithPlayableWorkCard_WhenGettingCommand_ReturnsPlayCardCommand() {
    var match = TestUtils.CreateNewMatchFixture();
    match.ExecuteCommand(new StartMatchCommand());

    var command = AIMatchController.GetCommand(match);

    var playCard = Assert.IsType<PlayCardCommand>(command);
    Assert.Equal(0, playCard.PlayerId);
    Assert.Equal(0, playCard.CardIndex);
    Assert.IsType<PlayWorkCardArgs>(playCard.Args);
  }
}
