using Godot;
using OSK.Petra.Abilities.Models;
using OSK.Petra.Godot.Abilities.Data.Validators;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Godot.Abilities.Data.Targeting;

/// <summary>
/// A base resource for configuring how an ability picks its targets from the editor
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>The resource only holds settings and is shared by every user of an ability. Each user gets its own provider from <see cref="CreateProvider"/>, since providers can hold state for one user's executions.</item>
/// </list>
/// </remarks>
[Tool]
[GlobalClass]
public abstract partial class TargetingResource : Resource
{
    #region Variables

    /// <summary>
    /// Whether the ability user can be one of its own targets
    /// </summary>
    [Export]
    public bool CanTargetUser { get; set; }

    /// <summary>
    /// Optional conditions that a target must meet to be picked for any of the ability's effects. It must meet all of them.
    /// To choose who gets a single effect, use <see cref="EffectResource.Validators"/>
    /// </summary>
    [Export]
    public TargetValidatorResource[] Validators { get; set; } = [];

    #endregion

    #region Api

    /// <summary>
    /// Creates a target provider for one ability user
    /// </summary>
    /// <param name="user">The user, which targets are picked for</param>
    /// <returns>The target provider</returns>
    public abstract IAbilityTargetProvider CreateProvider(IAbilityUser user);

    /// <summary>
    /// Finds the ability target a collider or selected object belongs to
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>By default, returns the object itself or its nearest parent node that implements <see cref="IAbilityTarget"/>. Override it to find targets another way, such as from a child component.</item>
    /// </list>
    /// </remarks>
    /// <param name="obj">The collider or selected object</param>
    /// <returns>The target, or null when the object isn't part of one</returns>
    public virtual IAbilityTarget ResolveTarget(GodotObject obj)
    {
        if (obj is IAbilityTarget target)
        {
            return target;
        }

        for (var node = (obj as Node)?.GetParent(); node is not null; node = node.GetParent())
        {
            if (node is IAbilityTarget parentTarget)
            {
                return parentTarget;
            }
        }

        return null;
    }

    #endregion

    #region Helpers

    /// <summary>
    /// Resolves the targets for a set of objects, skipping duplicates, objects that aren't targets, and targets that <see cref="IsAllowed"/> rules out
    /// </summary>
    protected internal IEnumerable<IAbilityTarget> ResolveTargets(IEnumerable<GodotObject> objects, IAbilityUser user)
        => objects
            .Select(ResolveTarget)
            .Where(target => target is not null && IsAllowed(target, user))
            .Distinct();

    /// <summary>
    /// Whether the target can be picked by the user. It must pass the <see cref="Validators"/>, and can't be the user itself unless <see cref="CanTargetUser"/> is set
    /// </summary>
    protected internal bool IsAllowed(IAbilityTarget target, IAbilityUser user)
        => (CanTargetUser || !ReferenceEquals(target, user)) && PassesValidators(target, user);

    /// <summary>
    /// Whether the target meets every condition in <see cref="Validators"/>. Empty entries are ignored
    /// </summary>
    protected internal bool PassesValidators(IAbilityTarget target, IAbilityUser user)
        => (Validators ?? []).All(validator => validator is null || validator.IsValid(user, target));

    #endregion
}
