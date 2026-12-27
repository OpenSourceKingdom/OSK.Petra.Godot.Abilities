using Godot;
using OSK.Petra.Abilities.Models;

namespace OSK.Petra.Godot.Abilities.Data.Targeting.Shape;

/// <summary>
/// Configures 3D targeting that picks every target inside a shape around the ability user, such as a sphere, box or capsule
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>The shape follows the user's position and rotation, moved by <see cref="Offset"/> in the user's local space.</item>
/// </list>
/// </remarks>
[Tool]
[GlobalClass]
public partial class Shape3DTargetingResource : PhysicsTargetingResource
{
    #region Variables

    /// <summary>
    /// The area targets are picked from, such as a <see cref="SphereShape3D"/>. Required
    /// </summary>
    [Export]
    public Shape3D Shape { get; set; }

    /// <summary>
    /// Where the shape sits relative to the user, in the user's local space. For example, (0, 0, -2) places it in front
    /// </summary>
    [Export]
    public Vector3 Offset { get; set; }

    #endregion

    #region TargetingResource Overrides

    /// <inheritdoc/>
    public override IAbilityTargetProvider CreateProvider(IAbilityUser user)
        => new Shape3DTargetProvider(this, user);

    #endregion
}
