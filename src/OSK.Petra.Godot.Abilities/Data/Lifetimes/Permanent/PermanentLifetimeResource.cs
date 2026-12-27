using Godot;
using OSK.Petra.Abilities.Lifetimes;
using OSK.Petra.Abilities.Models;
using OSK.Petra.Godot.Abilities.Data.Lifetimes;

namespace OSK.Petra.Godot.Abilities.Data.Lifetimes.Permanent;

/// <summary>
/// Configures a lifetime that never completes, so the effect lasts until it's terminated
/// </summary>
[Tool]
[GlobalClass]
public partial class PermanentLifetimeResource : EffectLifetimeResource
{
    #region EffectLifetimeResource Overrides

    /// <inheritdoc/>
    public override IEffectLifetime ToEffectLifetime()
        => new PermanentLifetime();

    #endregion
}
