using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using vmd.ccg.Core.Cards;
using vmd.ccg.Core.Match;
using vmd.ccg.Godot.Match;
using vmd.ccg.Godot.Match.Walls;
using vmd.ccg.Godot.Works;

namespace vmd.ccg.Godot.Test.Match;

public static partial class TestContextContainer {
  public partial class Container<TContext>(TContext context) : Node, IContextContainer<TContext> {
    public TContext Context => context;
  }

  public static Container<MatchContext> From(Core.Match.Match match)
    => new(new MatchContext(match, match.Players.First().Key, TeamColors(match)));

  public static Dictionary<Team, Color> TeamColors(Core.Match.Match match)
    => match.Teams.Index().ToDictionary(
          pair => pair.Item,
          pair => Color.FromHsv(pair.Index * 0.618034f % 1f, 0.6f, 0.9f, 0.8f)
        );
}

public class TestWallSceneWorkArtTextureRepository : IWorkDataRepository {
  private readonly Dictionary<Guid, Color> _colors = [];
  private readonly Dictionary<Guid, Work> _works = [];
  private readonly Dictionary<Guid, Vector2I> _imageSizes = [];

  public Vector2I ImageSize { get; set; }

  public void Seed(IReadOnlyDictionary<CardDefinition, Work> map) {
    foreach (var (def, work) in map) {
      _works[def.Id] = work;
    }
  }
  public void SeedImageSize(CardDefinition definition, Vector2I imageSize) => _imageSizes[definition.Id] = imageSize;

  IWorkDataRepository.WorkData IWorkDataRepository.Get(Guid id) {
    var imageSize = _imageSizes.GetValueOrDefault(id, ImageSize);
    ImageTexture colorTexture;
    if (_colors.TryGetValue(id, out var existingColor)) {
      colorTexture = From(existingColor, imageSize);
    }
    else {
      var index = _colors.Count;
      // derive colors from the card index so snapshots remain deterministic
      var color = Color.FromHsv(index * 0.618034f % 1f, 0.6f, 0.9f, 0.8f);
      _colors[id] = color;

      colorTexture = From(color, imageSize);
    }

    if (_works.TryGetValue(id, out var existingWork)) {
      return new(existingWork, colorTexture);
    }

    var newWork = new Work();
    _works[id] = newWork;
    return new(newWork, colorTexture);
  }
  public ImageTexture From(Color color) => From(color, ImageSize);

  public static ImageTexture From(Color color, Vector2I imageSize) {
    var useMipmaps = false;
    var format = Image.Format.Rgba8;

    using var img = Image.CreateEmpty(imageSize.X, imageSize.Y, useMipmaps, format);
    img.Fill(color);

    return ImageTexture.CreateFromImage(img);
  }
}
