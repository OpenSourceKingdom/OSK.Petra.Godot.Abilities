using Godot;
using Godot.Collections;
using OSK.Petra.Abilities.Models;

namespace OSK.Petra.Godot.Abilities.Data.Targeting.Ray;

/// <summary>
/// Configures 2D targeting that picks targets along a line from the ability user, such as a bolt or a piercing beam
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>The line stops at the first collider that isn't a target, so include walls in the <see cref="PhysicsTargetingResource.CollisionMask"/> to block it.</item>
/// <item><see cref="PhysicsTargetingResource.MaxResults"/> caps how many colliders it hits. Set it to 1 to hit only the first.</item>
/// <item>Targets that can't be picked, because of the <see cref="TargetingResource.Validators"/> or <see cref="TargetingResource.CanTargetUser"/>, are passed through and don't count as hits.</item>
/// </list>
/// </remarks>
[Tool]
[GlobalClass]
public partial class Ray2DTargetingResource : PhysicsTargetingResource
{
    #region Variables

    /// <summary>
    /// How far the line reaches
    /// </summary>
    [Export(PropertyHint.Range, "0,10000,0.01,or_greater")]
    public float Length { get; set; } = 100f;

    /// <summary>
    /// The direction of the line in the user's local space. Defaults to right, which is forward for a 2D node
    /// </summary>
    [Export]
    public Vector2 Direction { get; set; } = Vector2.Right;

    /// <summary>
    /// Where the line starts relative to the user, in the user's local space
    /// </summary>
    [Export]
    public Vector2 Offset { get; set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Editor constructor. Hits only the first target by default
    /// </summary>
    public Ray2DTargetingResource()
    {
        MaxResults = 1;
    }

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
        => new Ray2DTargetProvider(this, user);

    #endregion
}
