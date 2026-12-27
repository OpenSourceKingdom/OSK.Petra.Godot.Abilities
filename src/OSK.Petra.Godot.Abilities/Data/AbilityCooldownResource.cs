using Godot;
using OSK.Petra.Abilities.Models;
using OSK.Petra.Godot.Primitives.Data;

namespace OSK.Petra.Godot.Abilities.Data;

/// <summary>
/// Allows configuring an ability cooldown from the editor
/// </summary>
[Tool]
[GlobalClass]
public partial class AbilityCooldownResource : Resource
{
    #region Variables

    /// <summary>
    /// The length of the cooldown
    /// </summary>
    [Export]
    public TimeSpanResource Duration { get; set; }

    /// <summary>
    /// When the cooldown starts
    /// </summary>
    [Export]
    public CooldownStartPhase CooldownStartPhase { get; set; }

    #endregion

    #region Api

    /// <summary>
    /// Creates the cooldown used by the ability system
    /// </summary>
    /// <returns>The cooldown</returns>
    public AbilityCooldown ToAbilityCooldown()
        => new()
        {
            Duration = Duration?.Value ?? default,
            CooldownStartPhase = CooldownStartPhase
        };

    #endregion
}
