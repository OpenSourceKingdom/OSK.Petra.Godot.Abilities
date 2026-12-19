using Godot;
using OSK.Petra.Abilities.Lifetimes;
using OSK.Petra.Abilities.Models;

namespace OSK.Petra.Godot.Abilities.Data.Lifetimes;

/// <summary>
/// Configures a lifetime that never completes, so the effect lasts until it's terminated
/// </summary>
[Tool]
[GlobalClass]
public partial class PermanentLifetimeResource : EffectLifetimeResource
{
    #region EffectLifetimeResource Overrides

    /// <inheritdoc/>
    public override IEffectLifetime GetLifetime()
        => new PermanentLifetime();

    #endregion
}
