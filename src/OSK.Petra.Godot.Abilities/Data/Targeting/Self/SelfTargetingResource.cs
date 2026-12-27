using Godot;
using Godot.Collections;
using OSK.Petra.Abilities.Models;

namespace OSK.Petra.Godot.Abilities.Data.Targeting.Self;

/// <summary>
/// Configures targeting where the ability user targets itself, such as a heal or a buff. Works in 2D and 3D
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>The ability user must also implement <see cref="IAbilityTarget"/>.</item>
/// <item><see cref="TargetingResource.CanTargetUser"/> doesn't apply, so it's hidden in the editor.</item>
/// </list>
/// </remarks>
[Tool]
[GlobalClass]
public partial class SelfTargetingResource : TargetingResource
{
    #region TargetingResource Overrides

    /// <inheritdoc/>
    public override IAbilityTargetProvider CreateProvider(IAbilityUser user)
        => new SelfTargetProvider(this, user);

    /// <inheritdoc/>
    public override void _ValidateProperty(Dictionary property)
    {
        if (property["name"].AsStringName() == PropertyName.CanTargetUser)
        {
            property["usage"] = (int)PropertyUsageFlags.NoEditor;
        }
    }

    #endregion
}
