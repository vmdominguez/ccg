using System;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using vmd.ccg.Godot.Match;

namespace vmd.ccg.Godot;

// This was causing https://github.com/godotengine/godot/issues/78513
// [Tool]
public partial class MainMenu : Control {
  public float MinZoom = 1.0f;
  public float MaxZoom = 1.15f;
  public float MinDuration = 0.1f;
  public float MaxDuration = 0.4f;
  public float MinInterval = 1.0f;
  public float MaxInterval = 5.0f;
  public float AmbientZoom = 0.015f;
  public float AmbientDuration = 2.0f;

  private TextureRect Background => GetNode<TextureRect>("Background");
  private VBoxContainer MenuItems => GetNode<VBoxContainer>("MarginContainer/MenuItems");
  private readonly RandomNumberGenerator _rng = new();

  public override void _Ready() {
    _rng.Randomize();

    _ = BackgroundEffect();
  }

  public override void _ExitTree() {
    _rng.Dispose();
    CancelBackgroundEffect();
  }

  public void StartNewMatch() {
    var match = NewMatch.Create();
    GetTree().ChangeSceneToNode(match);
  }

  private CancellationTokenSource? _backgroundEffectCancellation;
  private Tween? _jumpTween;
  private Tween? _ambientTween;

  private void CancelBackgroundEffect() {
    var cancellation = _backgroundEffectCancellation;
    _backgroundEffectCancellation = null;

    cancellation?.Cancel();
    _jumpTween?.Kill();
    _ambientTween?.Kill();
    _jumpTween = null;
    _ambientTween = null;
  }

  private float _currentZoom = 1.0f;
  private int _lastDirection = 1;
  private async Task BackgroundEffect() {
    CancelBackgroundEffect();

    var cancellation = new CancellationTokenSource();
    _backgroundEffectCancellation = cancellation;

    Tween? jump = null;
    Tween? ambient = null;

    try {
      // tween zoom and rotation of the background image
      while (IsInsideTree() && !cancellation.IsCancellationRequested) {
        // pick a new zoom level
        float targetZoom = _rng.RandfRange(MinZoom, MaxZoom);
        _lastDirection = targetZoom >= _currentZoom ? 1 : -1;

        /* Animate to that zoom level. */

        jump = CreateTween();
        _jumpTween = jump;

        jump.TweenProperty(
          Background,
          "scale",
          Vector2.One * targetZoom,
          _rng.RandfRange(MinDuration, MaxDuration)
        )
        .SetTrans(Tween.TransitionType.Expo)
        .SetEase(Tween.EaseType.Out);

        await ToSignal(jump, Tween.SignalName.Finished);
        if (!IsInsideTree() || cancellation.IsCancellationRequested) {
          break;
        }
        if (ReferenceEquals(_jumpTween, jump)) {
          _jumpTween = null;
        }
        _currentZoom = targetZoom;


        /* Wait a random amount of time while "drifting". */

        float interval = _rng.RandfRange(MinInterval, MaxInterval);

        float driftTarget = Math.Max(1, _currentZoom + (AmbientZoom * _lastDirection));

        ambient = CreateTween();
        _ambientTween = ambient;

        ambient.TweenProperty(
            Background,
            "scale",
            Vector2.One * driftTarget,
            interval
        ).SetTrans(Tween.TransitionType.Linear);

        // Wait until the next jump.
        await ToSignal(ambient, Tween.SignalName.Finished);
        if (!IsInsideTree() || cancellation.IsCancellationRequested) {
          break;
        }
        if (ReferenceEquals(_ambientTween, ambient)) {
          _ambientTween = null;
        }

        _currentZoom = driftTarget;
      }
    }
    catch (ObjectDisposedException) {
      // The node or tween was disposed while awaiting completion.
    }
    finally {
      if (ReferenceEquals(_backgroundEffectCancellation, cancellation)) {
        _backgroundEffectCancellation = null;
      }

      if (ReferenceEquals(_jumpTween, jump)) {
        _jumpTween = null;
        jump?.Kill();
      }
      if (ReferenceEquals(_ambientTween, ambient)) {
        _ambientTween = null;
        ambient?.Kill();
      }
      cancellation.Dispose();
    }
  }
}
