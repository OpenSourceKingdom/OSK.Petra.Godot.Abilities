using Godot;
using OSK.Petra.Abilities.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Godot.Abilities.Data.Targeting.Shape;

/// <summary>
/// A target provider that picks every target inside a 3D shape around the ability user
/// </summary>
public class Shape3DTargetProvider : IAbilityTargetProvider
{
    #region Variables

    private readonly Shape3DTargetingResource _targeting;
    private readonly IAbilityUser _user;
    private readonly Node3D _origin;

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a provider for an ability user
    /// </summary>
    /// <param name="targeting">The targeting settings</param>
    /// <param name="user">The ability user the targets are picked for. Must be a <see cref="Node3D"/>, which the shape is placed around</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="user"/> isn't a <see cref="Node3D"/>.</exception>
    public Shape3DTargetProvider(Shape3DTargetingResource targeting, IAbilityUser user)
    {
        _targeting = targeting;
        _user = user;
        _origin = user as Node3D ?? throw new ArgumentException("3D targeting needs an ability user that is a Node3D.", nameof(user));
    }

    #endregion

    #region IAbilityTargetProvider

    /// <inheritdoc/>
    public bool IsReady => true;

    /// <inheritdoc/>
    public IEnumerable<IAbilityTarget> GetTargets()
    {
        var query = new PhysicsShapeQueryParameters3D
        {
            Shape = _targeting.Shape ?? throw new InvalidOperationException("The targeting has no shape."),
            Transform = _origin.GlobalTransform * new Transform3D(Basis.Identity, _targeting.Offset),
            CollisionMask = _targeting.CollisionMask,
            CollideWithAreas = _targeting.CollideWithAreas,
            CollideWithBodies = _targeting.CollideWithBodies
        };

        var hits = _origin.GetWorld3D().DirectSpaceState.IntersectShape(query, _targeting.MaxResults);

        return _targeting.ResolveTargets(hits.Select(hit => hit["collider"].AsGodotObject()), _user).ToList();
    }

    #endregion
}
