using System;
using Godot;

namespace vmd.ccg.Godot.Match.Walls;

/// <summary>
/// Interface describing a repository that retrieves a card's work art.
/// </summary>
public interface IWorkArtTextureRepository {
  Texture2D Get(Guid id);
}
