using Godot;
using OSK.Petra.Abilities.Models;
using OSK.Petra.Godot.Abilities.Data.Lifetimes;
using OSK.Petra.Godot.Abilities.Data.Schedulers;
using OSK.Petra.Godot.Primitives.Data;
using OSK.Petra.Godot.Primitives.Data.Nullables;
using System;

namespace OSK.Petra.Godot.Abilities.Data;

/// <summary>
/// A base resource that allows configuring an effect definition from the editor. Inherit from it to define what the effect does when applied
/// </summary>
[Tool]
[GlobalClass]
public abstract partial class EffectResource : Resource, IEffect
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
    private EffectStackIncrementBehavior _stackIncrementBehavior;

    [Export]
    private EffectStackReductionBehavior _stackReductionBehavior;

    [Export]
    private bool _requiresTarget;

    /// <summary>
    /// The base most stacks the effect can have on one owner. Unset, or anything below 1, means the effect doesn't stack
    /// </summary>
    [ExportGroup("Base Stats")]
    [Export]
    public NullableInt MaxStacks { get; set; }

    /// <summary>
    /// The base chance, from 0 to 1, that the effect applies. Unset always applies
    /// </summary>
    [Export]
    public NullableFloat Chance { get; set; }

    /// <summary>
    /// Whether the chance is rolled for each target or once per execution
    /// </summary>
    [Export]
    public EffectChanceScope ChanceScope { get; set; }

    /// <summary>
    /// The base for how long the effect lasts once applied. Unset makes the effect instant
    /// </summary>
    [Export]
    public EffectLifetimeResource Lifetime { get; set; }

    /// <summary>
    /// The base for when the effect runs during its lifetime. Unset runs it once, when it's applied
    /// </summary>
    [Export]
    public EffectSchedulerResource Scheduler { get; set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Editor constructor
    /// </summary>
    public EffectResource()
    {
    }

    /// <summary>
    /// Allows configuring a Godot effect via code
    /// </summary>
    /// <param name="id">The id for the effect</param>
    /// <param name="name">A name or title</param>
    /// <param name="description">Insightful text for the purpose of the effect</param>
    /// <param name="tags">Labels for grouping effects</param>
    /// <param name="stackIncrementBehavior">What happens when the effect is applied to an owner that already has it</param>
    /// <param name="stackReductionBehavior">What happens when the effect's lifetime completes while it has more than one stack</param>
    /// <param name="requiresTarget">Whether the effect must be applied to a target</param>
    protected EffectResource(Guid id, string name, string description, string[] tags,
        EffectStackIncrementBehavior stackIncrementBehavior, EffectStackReductionBehavior stackReductionBehavior, bool requiresTarget)
    {
        _id = new GuidIdentifier(id);
        _name = name;
        _description = description;
        _tags = tags ?? [];
        _stackIncrementBehavior = stackIncrementBehavior;
        _stackReductionBehavior = stackReductionBehavior;
        _requiresTarget = requiresTarget;
    }

    #endregion

    #region IEffect

    /// <inheritdoc/>
    public Guid Id => _id;

    /// <inheritdoc/>
    public string Name => _name;

    /// <inheritdoc/>
    public string Description => _description;

    /// <inheritdoc/>
    public string[] Tags => _tags ?? [];

    /// <inheritdoc/>
    public EffectStackIncrementBehavior StackIncrementBehavior => _stackIncrementBehavior;

    /// <inheritdoc/>
    public EffectStackReductionBehavior StackReductionBehavior => _stackReductionBehavior;

    /// <inheritdoc/>
    public bool RequiresTarget => _requiresTarget;

    /// <inheritdoc/>
    public abstract void Apply(IEffectContext context);

    /// <inheritdoc/>
    public abstract void Remove(IEffectContext context);

    #endregion

    #region Api

    /// <summary>
    /// Gets the effect's details for the user whose ability applies it
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>Returns the base stats by default. Override it to scale them by the user's level or state.</item>
    /// </list>
    /// </remarks>
    /// <param name="user">The user that has the ability applying this effect</param>
    /// <returns>The effect details</returns>
    public virtual EffectDetails GetDetails(IAbilityUser user)
        => new()
        {
            Effect = this,
            MaxStacks = (int?)MaxStacks,
            Chance = (float?)Chance,
            ChanceScope = ChanceScope,
            Lifetime = Lifetime?.GetLifetime(),
            Scheduler = Scheduler?.GetScheduler()
        };

    #endregion
}
