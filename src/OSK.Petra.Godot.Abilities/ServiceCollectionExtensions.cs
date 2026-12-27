using Microsoft.Extensions.DependencyInjection;
using OSK.Petra.Abilities;
using OSK.Petra.Probabilities.Ports;
using System;

namespace OSK.Petra.Godot.Abilities;

/// <summary>
/// Registers the ability system for Godot projects
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds the ability system and dependencies for Godot
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>The ability system needs an <see cref="IProbabilityRoller"/>, which you can register with <c>AddProbabilities</c>, or pass to the overload that takes one.</item>
    /// </list>
    /// </remarks>
    /// <param name="services">The services to add the dependencies to</param>
    /// <returns>The services for chaining</returns>
    public static IServiceCollection AddGodotAbilitySystem(this IServiceCollection services)
    {
        services.AddAbilitySystem();

        return services;
    }

    /// <summary>
    /// Adds the ability system and dependencies for Godot, using the given roller for chance rolls instead of one from the container
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>If an ability system is already registered, it's kept and the roller isn't used.</item>
    /// </list>
    /// </remarks>
    /// <param name="services">The services to add the dependencies to</param>
    /// <param name="probabilityRoller">The roller the system uses for ability and effect chance rolls</param>
    /// <returns>The services for chaining</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="probabilityRoller"/> is null</exception>
    public static IServiceCollection AddGodotAbilitySystem(this IServiceCollection services, IProbabilityRoller probabilityRoller)
    {
        services.AddAbilitySystem(probabilityRoller);

        return services;
    }
}
