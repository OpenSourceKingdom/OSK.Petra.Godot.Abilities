using Godot;
using OSK.Petra.Abilities.Models;
using OSK.Petra.Godot.Primitives.Data;
using OSK.Petra.Godot.Primitives.Data.Nullables;
using OSK.Petra.Godot.Provisions;
using OSK.Petra.Godot.Provisions.Data;
using System;
using System.Linq;

namespace OSK.Petra.Godot.Abilities.Data;

/// <summary>
/// A resource that allows configuring an ability definition from the editor
/// </summary>
[Tool]
[GlobalClass]
public partial class AbilityResource : Resource, IAbility
{
    #region Variables

    [Export]
    private GuidIdentifier _id;

    [Export]
    private string _name;

    [Export(PropertyHint.MultilineText)]
    private string _description;

    [Export]
    private string[] _tags = [];

    [Export]
    private bool _allowAutoApply;

    [Export]
    private bool _isPassive;

    /// <summary>
    /// The base cooldown. Unset means no cooldown
    /// </summary>
    [ExportGroup("Base Stats")]
    [Export]
    public AbilityCooldownResource Cooldown { get; set; }

    /// <summary>
    /// The base time an execution takes before its targets are picked and its effects applied, like a cast time. Unset completes straight away
    /// </summary>
    [Export]
    public NullableTimeSpan ExecutionTime { get; set; }

    /// <summary>
    /// The base cost of each execution
    /// </summary>
    [Export]
    public ProvisionResource[] RequiredProvisions { get; set; } = [];

    /// <summary>
    /// The base chance, from 0 to 1, that a completed execution applies its effects. Unset always applies
    /// </summary>
    [Export]
    public NullableFloat Chance { get; set; }

    /// <summary>
    /// Whether an execution in progress is cancelled when an effect starts blocking the ability
    /// </summary>
    [Export]
    public bool IsInterruptible { get; set; } = true;

    /// <summary>
    /// The effects the ability applies
    /// </summary>
    [Export]
    public EffectResource[] Effects { get; set; } = [];

    #endregion

    #region Constructors

    /// <summary>
    /// Editor constructor
    /// </summary>
    public AbilityResource()
    {
    }

    /// <summary>
    /// Allows configuring a Godot ability via code
    /// </summary>
    /// <param name="id">The id for the ability</param>
    /// <param name="name">A name or title</param>
    /// <param name="description">Insightful text for the purpose of the ability</param>
    /// <param name="tags">Labels for grouping abilities</param>
    /// <param name="allowAutoApply">Whether the ability executes itself whenever it's able to</param>
    /// <param name="isPassive">Whether the ability can't be executed manually</param>
    protected AbilityResource(Guid id, string name, string description, string[] tags, bool allowAutoApply, bool isPassive)
    {
        _id = new GuidIdentifier(id);
        _name = name;
        _description = description;
        _tags = tags ?? [];
        _allowAutoApply = allowAutoApply;
        _isPassive = isPassive;
    }

    #endregion

    #region IAbility

    /// <inheritdoc/>
    public Guid Id => _id;

    /// <inheritdoc/>
    public string Name => _name;

    /// <inheritdoc/>
    public string Description => _description;

    /// <inheritdoc/>
    public string[] Tags => _tags;

    /// <inheritdoc/>
    public bool AllowAutoApply => _allowAutoApply;

    /// <inheritdoc/>
    public bool IsPassive => _isPassive;

    #endregion

    #region Api

    /// <summary>
    /// Gets the ability's details for a user that has it, such as from <see cref="IAbilityUser.GetAbilityDetails"/>
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>Returns the base stats by default, with each effect's details from <see cref="EffectResource.GetDetails"/>. Override it to scale them by the user's level or state.</item>
    /// <item>The target provider is passed in rather than configured, since providers hold state for one user's executions.</item>
    /// </list>
    /// </remarks>
    /// <param name="user">The user that has the ability</param>
    /// <param name="targetProvider">The provider that picks the ability's targets. Required when any effect requires a target</param>
    /// <returns>The ability details</returns>
    public virtual AbilityDetails GetDetails(IAbilityUser user, IAbilityTargetProvider targetProvider = null)
        => new()
        {
            Ability = this,
            Cooldown = Cooldown?.GetCooldown(),
            ExecutionTime = (TimeSpan?)ExecutionTime,
            TargetProvider = targetProvider,
            RequiredProvisions = [.. (RequiredProvisions ?? []).ToProvisions()],
            Chance = (float?)Chance,
            IsInterruptible = IsInterruptible,
            Effects = [.. (Effects ?? []).Select(effect => effect.GetDetails(user))]
        };

    #endregion
}
