namespace vmd.ccg;

using System;
using Godot;
using vmd.ccg.Core;
using vmd.ccg.Core.Match;

/// <summary>
/// <see cref="Resource"/> implementation of <see cref="ICardInstance"/>.
/// </summary>
[GlobalClass]
public partial class CardInstance : Resource, ICardInstance {
  private readonly Guid id = Guid.NewGuid();

  public Guid Id => id;

  [Export]
  public CardDefinition Definition { get; set; }

  ICardDefinition ICardInstance.Definition => Definition;

  [Export]
  public int CurrentCost { get; set; }
}
