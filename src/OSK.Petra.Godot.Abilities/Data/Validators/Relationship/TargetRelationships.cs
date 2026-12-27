using System;

namespace OSK.Petra.Godot.Abilities.Data.Validators.Relationship;

/// <summary>
/// How a target relates to an ability user. Each target has exactly one relationship, and values can be combined to allow several
/// </summary>
[Flags]
public enum TargetRelationships
{
    /// <summary>
    /// The target has the same owner as the user, including the user itself
    /// </summary>
    SameOwner = 1,

    /// <summary>
    /// The target has another owner on the same team
    /// </summary>
    Teammate = 2,

    /// <summary>
    /// The target has another owner and isn't on the same team. When every owner has its own team, this is everyone with another owner
    /// </summary>
    Enemy = 4
}
