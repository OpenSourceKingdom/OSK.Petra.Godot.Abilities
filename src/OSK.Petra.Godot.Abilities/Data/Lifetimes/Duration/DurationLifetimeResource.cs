using Godot;
using OSK.Petra.Abilities.Lifetimes;
using OSK.Petra.Abilities.Models;
using OSK.Petra.Godot.Abilities.Data.Lifetimes;
using OSK.Petra.Godot.Primitives.Data;

namespace OSK.Petra.Godot.Abilities.Data.Lifetimes.Duration;

/// <summary>
/// Configures a lifetime that completes once the effect has been active for a set duration
/// </summary>
[Tool]
[GlobalClass]
public partial class DurationLifetimeResource : EffectLifetimeResource
{
    #region Variables

    /// <summary>
    /// How long the effect lasts
    /// </summary>
    [Export]
    public TimeSpanResource Duration { get; set; }

    #endregion

    #region EffectLifetimeResource Overrides

    /// <inheritdoc/>
    public override IEffectLifetime ToEffectLifetime()
        => new DurationLifetime(Duration?.Value ?? default);

    #endregion
}
