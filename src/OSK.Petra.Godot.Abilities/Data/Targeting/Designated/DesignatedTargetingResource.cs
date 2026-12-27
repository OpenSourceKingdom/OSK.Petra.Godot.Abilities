using Godot;
using OSK.Petra.Abilities.Models;

namespace OSK.Petra.Godot.Abilities.Data.Targeting.Designated;

/// <summary>
/// Configures targeting where one or more targets are designated for the ability, such as by the player, an AI or a lock-on. Works in 2D and 3D
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>The execution waits, raising <c>AbilityAwaitingTargetsEvent</c>, until targets are selected with <see cref="DesignatedTargetProvider.Select(System.Collections.Generic.IEnumerable{IAbilityTarget})"/> or its single target overload.</item>
/// </list>
/// </remarks>
[Tool]
[GlobalClass]
public partial class DesignatedTargetingResource : TargetingResource
{
    #region TargetingResource Overrides

    /// <inheritdoc/>
    public override IAbilityTargetProvider CreateProvider(IAbilityUser user)
        => new DesignatedTargetProvider(this, user);

    #endregion
}
