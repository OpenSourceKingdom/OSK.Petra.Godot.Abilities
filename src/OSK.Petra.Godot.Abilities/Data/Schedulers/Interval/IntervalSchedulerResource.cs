using Godot;
using OSK.Petra.Abilities.Models;
using OSK.Petra.Abilities.Schedulers;
using OSK.Petra.Godot.Abilities.Data.Schedulers;
using OSK.Petra.Godot.Primitives.Data;

namespace OSK.Petra.Godot.Abilities.Data.Schedulers.Interval;

/// <summary>
/// Configures a scheduler that runs the effect once every interval
/// </summary>
[Tool]
[GlobalClass]
public partial class IntervalSchedulerResource : EffectSchedulerResource
{
    #region Variables

    /// <summary>
    /// The time between runs. Must be greater than zero
    /// </summary>
    [Export]
    public TimeSpanResource Interval { get; set; }

    /// <summary>
    /// Whether the effect also runs when it's applied, before the first interval has passed
    /// </summary>
    [Export]
    public bool ExecuteImmediately { get; set; } = true;

    #endregion

    #region EffectSchedulerResource Overrides

    /// <inheritdoc/>
    public override IEffectScheduler ToEffectScheduler()
        => new IntervalScheduler(Interval?.Value ?? default, ExecuteImmediately);

    #endregion
}
