using Godot;

namespace OSK.Petra.Godot.Abilities.Data.Targeting;

/// <summary>
/// A base resource for targeting that finds its targets with a physics query from the ability user's position
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Queries run when an execution picks its targets, so update the ability system from <c>_PhysicsProcess</c> for the most accurate results.</item>
/// </list>
/// </remarks>
[Tool]
[GlobalClass]
public abstract partial class PhysicsTargetingResource : TargetingResource
{
    #region Variables

    /// <summary>
    /// The physics layers the query checks
    /// </summary>
    [Export(PropertyHint.Layers3DPhysics)]
    public uint CollisionMask { get; set; } = 1;

    /// <summary>
    /// Whether the query hits areas, such as hitboxes
    /// </summary>
    [Export]
    public bool CollideWithAreas { get; set; } = true;

    /// <summary>
    /// Whether the query hits physics bodies
    /// </summary>
    [Export]
    public bool CollideWithBodies { get; set; } = true;

    /// <summary>
    /// The most colliders the query returns. Colliders that aren't targets, or that belong to the same target, still count towards it
    /// </summary>
    [Export(PropertyHint.Range, "1,256,1,or_greater")]
    public int MaxResults { get; set; } = 32;

    #endregion
}
