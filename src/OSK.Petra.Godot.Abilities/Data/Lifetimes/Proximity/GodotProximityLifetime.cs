using Godot;
using OSK.Petra.Abilities.Lifetimes;
using OSK.Petra.Abilities.Models;

namespace OSK.Petra.Godot.Abilities.Data.Lifetimes.Proximity;

/// <summary>
/// A proximity lifetime that measures the distance between the initiator's and owner's global positions, in 2D or 3D
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>The initiator and owner must both be <see cref="Node3D"/>s or both be <see cref="Node2D"/>s. Otherwise the distance isn't a number, which ends the effect.</item>
/// <item>The effect also ends when either of them has been freed, such as when the initiator dies while the effect is on someone else.</item>
/// </list>
/// </remarks>
/// <param name="maxDistance">The furthest the owner can be from the initiator before the effect ends</param>
public class GodotProximityLifetime(float maxDistance) : ProximityLifetime(maxDistance)
{
    #region ProximityLifetime Overrides

    /// <inheritdoc/>
    protected override float GetDistance(IAbilityUser initiator, IAbilityParticipant owner)
    {
        // Reading the position of a freed node throws, which would stop the whole ability system from updating
        if (!GodotObject.IsInstanceValid(initiator as GodotObject) || !GodotObject.IsInstanceValid(owner as GodotObject))
        {
            return float.NaN;
        }

        return (initiator, owner) switch
        {
            (Node3D initiator3D, Node3D owner3D) => initiator3D.GlobalPosition.DistanceTo(owner3D.GlobalPosition),
            (Node2D initiator2D, Node2D owner2D) => initiator2D.GlobalPosition.DistanceTo(owner2D.GlobalPosition),
            _ => float.NaN
        };
    }

    #endregion
}
