using Godot;
using OSK.Petra.Abilities.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Godot.Abilities.Data.Targeting.Shape;

/// <summary>
/// A target provider that picks every target inside a 2D shape around the ability user
/// </summary>
public class Shape2DTargetProvider : IAbilityTargetProvider
{
    #region Variables

    private readonly Shape2DTargetingResource _targeting;
    private readonly IAbilityUser _user;
    private readonly Node2D _origin;

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a provider for an ability user
    /// </summary>
    /// <param name="targeting">The targeting settings</param>
    /// <param name="user">The ability user the targets are picked for. Must be a <see cref="Node2D"/>, which the shape is placed around</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="user"/> isn't a <see cref="Node2D"/>.</exception>
    public Shape2DTargetProvider(Shape2DTargetingResource targeting, IAbilityUser user)
    {
        _targeting = targeting;
        _user = user;
        _origin = user as Node2D ?? throw new ArgumentException("2D targeting needs an ability user that is a Node2D.", nameof(user));
    }

    #endregion

    #region IAbilityTargetProvider

    /// <inheritdoc/>
    public bool IsReady => true;

    /// <inheritdoc/>
    public IEnumerable<IAbilityTarget> GetTargets()
    {
        var query = new PhysicsShapeQueryParameters2D
        {
            Shape = _targeting.Shape ?? throw new InvalidOperationException("The targeting has no shape."),
            Transform = _origin.GlobalTransform * new Transform2D(0f, _targeting.Offset),
            CollisionMask = _targeting.CollisionMask,
            CollideWithAreas = _targeting.CollideWithAreas,
            CollideWithBodies = _targeting.CollideWithBodies
        };

        var hits = _origin.GetWorld2D().DirectSpaceState.IntersectShape(query, _targeting.MaxResults);

        return _targeting.ResolveTargets(hits.Select(hit => hit["collider"].AsGodotObject()), _user).ToList();
    }

    #endregion
}
