using System.Linq;
using vmd.ccg.Core.Match;

namespace vmd.ccg.Godot.Match;

public static class CoreMatchExtensions {
  public static string GetDisplayName(this Team team, EntityMap? entityMap)
    => team.Players.Count == 1 && entityMap is not null ? entityMap.Players[team.Players.Values.Single().Id].Name : team.Name;
}
