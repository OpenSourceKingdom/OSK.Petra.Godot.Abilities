using Microsoft.Extensions.DependencyInjection;
using OSK.Petra.Abilities;

namespace OSK.Petra.Godot.Abilities;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds the ability system and dependencies for Godot
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>The ability system needs an <c>IProbabilityRoller</c> registered, for example with <c>AddProbabilities</c>.</item>
    /// </list>
    /// </remarks>
    /// <param name="services">The services to add the dependencies to</param>
    /// <returns>The services for chaining</returns>
    public static IServiceCollection AddGodotAbilitySystem(this IServiceCollection services)
    {
        services.AddAbilitySystem();

        return services;
    }
}
