using Godot;
using OSK.Petra.Abilities.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Godot.Abilities.Data.Targeting.Ray;

/// <summary>
/// A target provider that picks targets along a 2D line from the ability user
/// </summary>
public class Ray2DTargetProvider : IAbilityTargetProvider
{
    #region Variables

    private readonly Ray2DTargetingResource _targeting;
    private readonly IAbilityUser _user;
    private readonly Node2D _origin;

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a provider for an ability user
    /// </summary>
    /// <param name="targeting">The targeting settings</param>
    /// <param name="user">The ability user the targets are picked for. Must be a <see cref="Node2D"/>, which the line starts from</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="user"/> isn't a <see cref="Node2D"/>.</exception>
    public Ray2DTargetProvider(Ray2DTargetingResource targeting, IAbilityUser user)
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
        var transform = _origin.GlobalTransform;
        var from = transform * _targeting.Offset;
        var to = from + transform.BasisXform(_targeting.Direction.Normalized()) * _targeting.Length;
        var spaceState = _origin.GetWorld2D().DirectSpaceState;

        // A ray only reports its first hit, so piercing casts again with every earlier hit excluded
        var excluded = new global::Godot.Collections.Array<Rid>();
        var colliders = new List<GodotObject>();
        while (colliders.Count < _targeting.MaxResults)
        {
            var query = PhysicsRayQueryParameters2D.Create(from, to, _targeting.CollisionMask, excluded);
            query.CollideWithAreas = _targeting.CollideWithAreas;
            query.CollideWithBodies = _targeting.CollideWithBodies;

            var hit = spaceState.IntersectRay(query);
            if (hit.Count == 0)
            {
                break;
            }

            var collider = hit["collider"].AsGodotObject();
            var target = _targeting.ResolveTarget(collider);
            if (target is null)
            {
                break;
            }

            excluded.Add(hit["rid"].AsRid());
            if (_targeting.IsAllowed(target, _user))
            {
                colliders.Add(collider);
            }
        }

        return _targeting.ResolveTargets(colliders, _user).ToList();
    }

    #endregion
}
