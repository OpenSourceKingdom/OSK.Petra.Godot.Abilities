using OSK.Petra.Abilities.Models;
using System;
using System.Collections.Generic;

namespace OSK.Petra.Godot.Abilities.Data.Targeting.Self;

/// <summary>
/// A target provider that picks the ability user itself
/// </summary>
public class SelfTargetProvider : IAbilityTargetProvider
{
    #region Variables

    private readonly SelfTargetingResource _targeting;
    private readonly IAbilityUser _user;
    private readonly IAbilityTarget _target;

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a provider for an ability user
    /// </summary>
    /// <param name="targeting">The targeting settings</param>
    /// <param name="user">The ability user to target. Must be an <see cref="IAbilityTarget"/></param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="user"/> isn't an <see cref="IAbilityTarget"/>.</exception>
    public SelfTargetProvider(SelfTargetingResource targeting, IAbilityUser user)
    {
        _targeting = targeting;
        _user = user;
        _target = user as IAbilityTarget ?? throw new ArgumentException("Self targeting needs an ability user that is an IAbilityTarget.", nameof(user));
    }

    #endregion

    #region IAbilityTargetProvider

    /// <inheritdoc/>
    public bool IsReady => true;

    /// <inheritdoc/>
    public IEnumerable<IAbilityTarget> GetTargets()
        => _targeting.PassesValidators(_target, _user) ? [_target] : [];

    #endregion
}
