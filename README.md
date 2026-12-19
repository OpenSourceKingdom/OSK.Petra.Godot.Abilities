# OSK.Petra.Godot.Abilities

An implementation for the ability library in Godot. This project provides Godot resources that allow configuring ability and effect domain data structures
from within the Godot editor or via code directly.

The following can be configured using this library:
- `AbilityResource`: an ability's definition (id, name, tags, passive/auto apply) and its base stats: cooldown, execution time, cost, chance and the effects it applies
- `EffectResource`: a base resource for effects with their base stats: stacks, chance, lifetime and schedule. Inherit from it to define what an effect does when applied and removed
- `AbilityCooldownResource`: a cooldown duration and when it starts
- Lifetimes: `DurationLifetimeResource`, `PermanentLifetimeResource` and `ProximityLifetimeResource`
- Schedulers: `IntervalSchedulerResource`

An ability user builds its ability details from these resources with `AbilityResource.GetDetails(user, targetProvider)`, which also asks each effect for its details with `EffectResource.GetDetails(user)`.
Both return the base stats by default; override them to scale the stats by the user's level or state.

Register the ability system with `services.AddGodotAbilitySystem()`.
