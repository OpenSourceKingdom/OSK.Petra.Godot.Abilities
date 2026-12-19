using Godot;
using OSK.Petra.Abilities.Lifetimes;
using OSK.Petra.Abilities.Models;

namespace OSK.Petra.Godot.Abilities.Data.Lifetimes;

/// <summary>
/// Configures a lifetime that completes once the effect's owner moves further than a set distance from the user that applied it
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Requires an <c>IParticipantDistanceCalculator</c> registered in the service container.</item>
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
    public override IEffectLifetime GetLifetime()
        => new ProximityLifetime(MaxDistance);

    #endregion
}
