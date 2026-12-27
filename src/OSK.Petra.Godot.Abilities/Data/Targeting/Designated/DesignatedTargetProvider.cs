using Godot;
using OSK.Petra.Abilities.Models;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Godot.Abilities.Data.Targeting.Designated;

/// <summary>
/// A target provider that waits for one or more targets to be designated
/// </summary>
/// <param name="targeting">The targeting settings</param>
/// <param name="user">The ability user the targets are picked for</param>
public class DesignatedTargetProvider(DesignatedTargetingResource targeting, IAbilityUser user) : IAbilityTargetProvider
{
    #region Variables

    private IReadOnlyList<IAbilityTarget> _selectedTargets = [];

    #endregion

    #region IAbilityTargetProvider

    /// <summary>
    /// Whether any targets are selected. Targets that have been freed since they were selected don't count, so an execution waits for new ones
    /// </summary>
    public bool IsReady => _selectedTargets.Any(IsNotFreed);

    /// <summary>
    /// Returns the selected targets that haven't been freed and clears the selection, so the next execution waits for new ones
    /// </summary>
    public IEnumerable<IAbilityTarget> GetTargets()
    {
        var targets = _selectedTargets.Where(IsNotFreed).ToList();
        _selectedTargets = [];

        return targets;
    }

    #endregion

    #region Api

    /// <summary>
    /// Selects a single target for the next execution, replacing any earlier selection
    /// </summary>
    /// <param name="target">The selected target</param>
    /// <returns>Whether the target is valid and was selected</returns>
    public bool Select(IAbilityTarget target)
        => Select([target]);

    /// <summary>
    /// Selects the targets for the next execution, replacing any earlier selection
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>Null and duplicate targets, targets that can't be targeted, targets that fail the <see cref="TargetingResource.Validators"/>, and the user unless <see cref="TargetingResource.CanTargetUser"/> is set, are left out.</item>
    /// <item>To select from colliders, such as ones hit by a ray, find their targets with <see cref="TargetingResource.ResolveTarget"/> first.</item>
    /// </list>
    /// </remarks>
    /// <param name="targets">The selected targets</param>
    /// <returns>Whether any of the targets are valid and were selected</returns>
    public bool Select(IEnumerable<IAbilityTarget> targets)
    {
        _selectedTargets = [.. (targets ?? [])
            .Where(target => target is not null && IsNotFreed(target) && target.CanTarget && targeting.IsAllowed(target, user))
            .Distinct()];

        return _selectedTargets.Count > 0;
    }

    /// <summary>
    /// Clears the selected targets
    /// </summary>
    public void ClearSelection()
        => _selectedTargets = [];

    #endregion

    #region Helpers

    // Targets that aren't Godot objects can't be freed
    private static bool IsNotFreed(IAbilityTarget target)
        => target is not GodotObject obj || GodotObject.IsInstanceValid(obj);

    #endregion
}
