using Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Godot.Cards.Data;
using vmd.ccg.Godot.Works;

namespace vmd.ccg.Godot;

/// <summary>
/// Responsible for mapping between core type instances and Godot <see cref="Resource"/>s to represent their data.
/// </summary>
public interface IResourceRepository {
  public CardData CreateCardData(CardInstance instance);
  public WorkData GetWorkData(WorkCardDefinition definition);
  public Texture2D GetWorkArt(WorkCardDefinition definition);
}
