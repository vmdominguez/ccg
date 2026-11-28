using System.Linq;
using vmd.ccg.Core.Match;

namespace vmd.ccg.Godot.Match;

public static class CoreMatchExtensions {
  public static string GetDisplayName(this Team team, EntityMap? entityMap) {
    if (entityMap is null) {
      return $"Team {team.Id}";
    }

    return team.Players.Count == 1 ? entityMap.Players[team.Players.Values.Single().Id].Name : entityMap.Teams[team.Id].Name;
  }
}
