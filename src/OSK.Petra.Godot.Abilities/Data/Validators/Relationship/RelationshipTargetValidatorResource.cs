using Godot;
using OSK.Petra.Abilities.Models;
using OSK.Petra.Godot.Abilities.Data.Targeting;

namespace OSK.Petra.Godot.Abilities.Data.Validators.Relationship;

/// <summary>
/// Allows targets by how they relate to the ability user, such as only enemies or only teammates
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>The relationship comes from <see cref="IAbilityParticipant.OwnerId"/> and <see cref="IAbilityParticipant.TeamId"/>.</item>
/// <item>The user itself counts as <see cref="TargetRelationships.SameOwner"/>. On a targeting resource, it also needs <see cref="TargetingResource.CanTargetUser"/> to be picked.</item>
/// </list>
/// </remarks>
[Tool]
[GlobalClass]
public partial class RelationshipTargetValidatorResource : TargetValidatorResource
{
    #region Variables

    /// <summary>
    /// The relationships a target can have with the user. With none set, no target is valid
    /// </summary>
    [Export]
    public TargetRelationships AllowedRelationships { get; set; } = TargetRelationships.Enemy;

    #endregion

    #region TargetValidatorResource Overrides

    /// <inheritdoc/>
    public override bool IsValid(IAbilityUser user, IAbilityTarget target)
        => (AllowedRelationships & GetRelationship(user, target)) != 0;

    #endregion

    #region Helpers

    private static TargetRelationships GetRelationship(IAbilityUser user, IAbilityTarget target)
    {
        if (user.OwnerId == target.OwnerId)
        {
            return TargetRelationships.SameOwner;
        }

        return user.TeamId == target.TeamId
            ? TargetRelationships.Teammate
            : TargetRelationships.Enemy;
    }

    #endregion
}
