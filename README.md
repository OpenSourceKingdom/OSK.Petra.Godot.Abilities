# OSK.Petra.Godot.Abilities

An implementation for the ability library in Godot. This project provides Godot resources that allow configuring ability and effect domain data structures
from within the Godot editor or via code directly.

The following can be configured using this library:
- `AbilityResource`: an ability's definition (id, name, tags, passive/auto apply) and its base stats: cooldown, execution time, cost, chance and the effects it applies
- `EffectResource`: a base resource for effects with their base stats: stacks, chance, lifetime and schedule. Its targeting and `Validators` decide which of the ability's targets get it, or whether it goes to the user. Inherit from it to define what an effect does when applied and removed
- `AbilityCooldownResource`: a cooldown duration and when it starts
- Lifetimes: `DurationLifetimeResource`, `PermanentLifetimeResource` and `ProximityLifetimeResource`
- Schedulers: `IntervalSchedulerResource`
- Targeting, in 2D and 3D: `Shape2DTargetingResource`/`Shape3DTargetingResource` (every target inside any Godot shape, such as a circle or sphere), `Ray2DTargetingResource`/`Ray3DTargetingResource` (targets along a line, optionally piercing), `DesignatedTargetingResource` (waits for one or more targets to be designated, such as by the player, an AI or a lock-on) and `SelfTargetingResource` (the ability user itself)
- `TargetValidatorResource`: a base resource for a condition that targets must meet, added to the `Validators` of an effect to choose who gets it, or of a targeting resource to limit who the ability can pick. `RelationshipTargetValidatorResource` allows targets by their owner and team; inherit from the base for other conditions

Targeting resources only hold settings and are shared by every user of an ability. Each user gets its own target provider from `TargetingResource.CreateProvider(user)`. 2D and 3D targeting needs the `IAbilityUser` to be a `Node2D` or `Node3D`, which the query is placed around.
A collider counts as a target when it, or its nearest parent node, implements `IAbilityTarget`; override `TargetingResource.ResolveTarget` to change that.

An ability user builds its ability details from these resources with `AbilityResource.ToAbilityDetails(user, targetProvider)`, which also asks each effect for its details with `EffectResource.ToEffectDetails(user)`.
Both return the base stats by default; override them to scale the stats by the user's level or state.

Register the ability system with `services.AddGodotAbilitySystem()`, which uses the `IProbabilityRoller` from the container, or pass a roller with `services.AddGodotAbilitySystem(probabilityRoller)`.
