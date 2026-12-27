using Godot;
using OSK.Petra.Abilities.Models;
using OSK.Petra.Godot.Abilities.Data.Lifetimes;

namespace OSK.Petra.Godot.Abilities.Data.Lifetimes.Proximity;

/// <summary>
/// Configures a lifetime that completes once the effect's owner moves further than a set distance from the user that applied it
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Distances are measured by <see cref="GodotProximityLifetime"/>, so the user and owner must both be <see cref="Node3D"/>s or both be <see cref="Node2D"/>s.</item>
/// </list>
/// </remarks>
[Tool]
[GlobalClass]
public partial class ProximityLifetimeResource : EffectLifetimeResource
{
    #region Variables

    /// <summary>
    /// The furthest the owner can be from the user before the effect ends
    /// </summary>
    [Export(PropertyHint.Range, "0,1000,0.01,or_greater")]
    public float MaxDistance { get; set; }

    #endregion

    #region EffectLifetimeResource Overrides

    /// <inheritdoc/>
    public override IEffectLifetime ToEffectLifetime()
        => new GodotProximityLifetime(MaxDistance);

    #endregion
}
