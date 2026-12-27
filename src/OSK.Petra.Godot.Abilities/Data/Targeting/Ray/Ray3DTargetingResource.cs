using Godot;
using OSK.Petra.Abilities.Models;

namespace OSK.Petra.Godot.Abilities.Data.Targeting.Ray;

/// <summary>
/// Configures 3D targeting that picks targets along a line from the ability user, such as a bolt or a piercing beam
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
public partial class Ray3DTargetingResource : PhysicsTargetingResource
{
    #region Variables

    /// <summary>
    /// How far the line reaches
    /// </summary>
    [Export(PropertyHint.Range, "0,1000,0.01,or_greater")]
    public float Length { get; set; } = 10f;

    /// <summary>
    /// The direction of the line in the user's local space. Defaults to forward
    /// </summary>
    [Export]
    public Vector3 Direction { get; set; } = Vector3.Forward;

    /// <summary>
    /// Where the line starts relative to the user, in the user's local space
    /// </summary>
    [Export]
    public Vector3 Offset { get; set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Editor constructor. Hits only the first target by default
    /// </summary>
    public Ray3DTargetingResource()
    {
        MaxResults = 1;
    }

    #endregion

    #region TargetingResource Overrides

    /// <inheritdoc/>
    public override IAbilityTargetProvider CreateProvider(IAbilityUser user)
        => new Ray3DTargetProvider(this, user);

    #endregion
}
