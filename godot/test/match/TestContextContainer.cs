using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Godot.Match;
using vmd.ccg.Godot.Match.Walls;
using vmd.ccg.Godot.Works;

namespace vmd.ccg.Godot.Test.Match;

public static partial class TestContextContainer {
  public partial class Container<TContext>(TContext context) : Node, IContextContainer<TContext> {
    public TContext Context => context;
  }

  public static Container<MatchContext> From(Core.Match.Match match)
    => new(new MatchContext(match, match.Players.First().Key));
}

public class TestWallSceneWorkArtTextureRepository : IWorkDataRepository {
  private readonly Dictionary<Guid, Color> _colors = [];
  private readonly Dictionary<Guid, Work> _works = [];

  public Vector2I ImageSize { get; set; }

  public void Seed(IReadOnlyDictionary<CardDefinition, Work> map) {
    foreach (var (def, work) in map) {
      _works[def.Id] = work;
    }
  }

  IWorkDataRepository.WorkData IWorkDataRepository.Get(Guid id) {
    ImageTexture colorTexture;
    if (_colors.TryGetValue(id, out var existingColor)) {
      colorTexture = From(existingColor);
    }
    else {
      var index = _colors.Count;
      // derive colors from the card index so snapshots remain deterministic
      var color = new Color(
        64 + index * 97 % 192 / 255f,
        64 + index * 53 % 192 / 255f,
        64 + index * 193 % 192 / 255f,
        0.8f
      );
      _colors[id] = color;

      colorTexture = From(color);
    }

    if (_works.TryGetValue(id, out var existingWork)) {
      return new(existingWork, colorTexture);
    }

    var newWork = new Work();
    _works[id] = newWork;
    return new(newWork, colorTexture);
  }
  public ImageTexture From(Color color) {
    var useMipmaps = false;
    var format = Image.Format.Rgba8;

    using var img = Image.CreateEmpty(ImageSize.X, ImageSize.Y, useMipmaps, format);
    img.Fill(color);

    return ImageTexture.CreateFromImage(img);
  }
}
