using System.Linq;
using vmd.ccg.Core.Match;

namespace vmd.ccg.Godot.Match;

public static class CoreMatchExtensions {
  public static string GetDisplayName(this Team team) => team.Players.Count == 1 ? team.Players.Values.Single().Name : team.Name;
}
