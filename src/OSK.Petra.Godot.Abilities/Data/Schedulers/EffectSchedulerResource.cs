using Godot;
using OSK.Petra.Abilities.Models;

namespace OSK.Petra.Godot.Abilities.Data.Schedulers;

/// <summary>
/// A base resource for configuring when an applied effect runs during its lifetime from the editor
/// </summary>
[Tool]
[GlobalClass]
public abstract partial class EffectSchedulerResource : Resource
{
    #region Api

    /// <summary>
    /// Creates the scheduler used by the ability system
    /// </summary>
    /// <returns>The effect scheduler</returns>
    public abstract IEffectScheduler ToEffectScheduler();

    #endregion
}
