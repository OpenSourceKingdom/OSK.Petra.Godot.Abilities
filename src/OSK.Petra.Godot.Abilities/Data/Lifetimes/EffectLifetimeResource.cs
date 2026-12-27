using Godot;
using OSK.Petra.Abilities.Models;

namespace OSK.Petra.Godot.Abilities.Data.Lifetimes;

/// <summary>
/// A base resource for configuring how long an applied effect lasts from the editor
/// </summary>
[Tool]
[GlobalClass]
public abstract partial class EffectLifetimeResource : Resource
{
    #region Api

    /// <summary>
    /// Creates the lifetime used by the ability system
    /// </summary>
    /// <returns>The effect lifetime</returns>
    public abstract IEffectLifetime ToEffectLifetime();

    #endregion
}
