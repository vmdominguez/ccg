using System.Linq;
using Godot;
using vmd.ccg.Godot.Cards;
using vmd.ccg.Godot.Match;

namespace vmd.ccg.Godot.Test.Match;

[Tool]
public partial class TestHandScene : Node2D, IContextContainer<ICardArtTextureRepository> {
  private readonly TestCardRepository _repo = new();
  ICardArtTextureRepository IContextContainer<ICardArtTextureRepository>.Context => _repo;

  private Hand Hand => GetNode<Hand>("HandLayer/MarginContainer/Hand");

  private int cardCount = 0;

  public async void AddCard() {
    var cardIndex = cardCount;
    cardCount += 1;
    await Hand.AddCards([TestCardRepository.GetNextTestCardInstance(cardIndex)]);
  }

  private Button DecrementPlayerAPButton => GetNode<Button>("UI/VBoxContainer/HBoxContainer/DecrementAPButton");
  private Button IncrementPlayerAPButton => GetNode<Button>("UI/VBoxContainer/HBoxContainer/IncrementAPButton");
  private Label PlayerAPLabel => GetNode<Label>("UI/VBoxContainer/HBoxContainer/APLabel");

  public int PlayerAP {
    get;
    set {
      field = value;

      if (IsInstanceValid(PlayerAPLabel)) {
        PlayerAPLabel.Text = value.ToString();
      }

      if (IsInstanceValid(DecrementPlayerAPButton)) {
        DecrementPlayerAPButton.Disabled = value == 0;
      }

      if (IsInstanceValid(Hand)) {
        Hand.PlayerAP = value;
      }
    }
  }

  private void OnDecrementAPButtonPressed() => PlayerAP -= 1;
  private void OnIncrementAPButtonPressed() => PlayerAP += 1;

  public override void _Ready() {
    if (Engine.IsEditorHint()) {
      Hand.SetCards(Enumerable.Range(0, 4).Select(i => TestCardRepository.GetNextTestCardInstance(i)));
    }
  }
}
