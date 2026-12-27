using Godot;
using Godot.Collections;
using OSK.Petra.Abilities.Models;

namespace OSK.Petra.Godot.Abilities.Data.Targeting.Shape;

/// <summary>
/// Configures 2D targeting that picks every target inside a shape around the ability user, such as a circle, rectangle or capsule
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>The shape follows the user's position and rotation, moved by <see cref="Offset"/> in the user's local space.</item>
/// </list>
/// </remarks>
[Tool]
[GlobalClass]
public partial class Shape2DTargetingResource : PhysicsTargetingResource
{
    #region Variables

    /// <summary>
    /// The area targets are picked from, such as a <see cref="CircleShape2D"/>. Required
    /// </summary>
    [Export]
    public Shape2D Shape { get; set; }

    /// <summary>
    /// Where the shape sits relative to the user, in the user's local space. For example, (2, 0) places it in front
    /// </summary>
    [Export]
    public Vector2 Offset { get; set; }

    #endregion

    #region Resource Overrides

    /// <inheritdoc/>
    public override void _ValidateProperty(Dictionary property)
    {
        if ((string)property["name"] == nameof(CollisionMask))
        {
            property["hint"] = (int)PropertyHint.Layers2DPhysics;
        }
    }

    #endregion

    #region TargetingResource Overrides

    /// <inheritdoc/>
    public override IAbilityTargetProvider CreateProvider(IAbilityUser user)
        => new Shape2DTargetProvider(this, user);

    #endregion
}
