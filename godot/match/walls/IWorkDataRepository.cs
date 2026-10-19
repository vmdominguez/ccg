using System;
using Godot;
using vmd.ccg.Godot.Works;

namespace vmd.ccg.Godot.Match.Walls;

/// <summary>
/// Interface describing a repository that retrieves a card's work metadata and art.
/// </summary>
public interface IWorkDataRepository {
  public record WorkData(Work Work, Texture2D Art);

  WorkData Get(Guid id);
}
