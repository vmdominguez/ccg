using System;
using Godot;
using vmd.ccg.Godot.Works;

namespace vmd.ccg.Godot.Match.Walls;

public record WorkData(Work Work, Texture2D Art);

/// <summary>
/// Interface describing a repository that retrieves a card's work metadata and art.
/// </summary>
public interface IWorkDataRepository {

  WorkData Get(Guid id);
}
