using Godot;
using OSK.Petra.Abilities.Models;
using OSK.Petra.Godot.Abilities.Data.Targeting;

namespace OSK.Petra.Godot.Abilities.Data.Validators;

/// <summary>
/// A base resource for a condition that targets must meet, such as being on another team
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Inherit from it to define the condition, then add it to <see cref="EffectResource.Validators"/> to choose who gets an effect, or to <see cref="TargetingResource.Validators"/> to limit who the ability can pick at all.</item>
/// <item>The resource is shared by every user of an ability, so it shouldn't hold state for one user.</item>
/// </list>
/// </remarks>
[Tool]
[GlobalClass]
public abstract partial class TargetValidatorResource : Resource
{
    #region Api

    /// <summary>
    /// Checks whether the target meets the condition for the user
    /// </summary>
    /// <param name="user">The user executing the ability</param>
    /// <param name="target">The possible target, which can be the user itself</param>
    /// <returns>Whether the target meets the condition</returns>
    public abstract bool IsValid(IAbilityUser user, IAbilityTarget target);

    #endregion
}
