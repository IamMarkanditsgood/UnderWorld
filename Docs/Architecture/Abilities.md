# Ability architecture

Back to the [main file](../../CLAUDE.md). The character is described separately: [Character.md](Character.md). General code rules: [UnityGuide.md](../UnityGuide.md).

Every ability, from a sword slash to a fireball, is built from two parts: a **delivery** (how it reaches the target) and **effects** (what it does to the target). The player and NPCs use the same `CharacterAbilities` component. The only difference is who calls it: a button, AI or a game event.

How to change this design is described in [Design changes](#design-changes).

## Rules we do not break

1. Ability = delivery + effects. A sword, a bow and magic differ in data and modules, not in separate class branches.
2. An `AbilityDefinition` is shared by everyone and never changes during play. Cooldowns, mana and status durations belong to each character.
3. A request is a direct `TryActivate` call, and the result spreads through events. Animation, sound and UI only listen.
4. `Combatant` holds the character's state. Abilities change it through methods, not directly.
5. Abilities do not move the character or play animations themselves, they ask its components.
6. A new way of acting means a new subclass, not a change to the existing ones.

## What an ability is made of

The Gameplay layer.

```mermaid
classDiagram
    direction TB
    class PlayerAbilityInput {
        a button calls an ability
    }
    class NpcAbilityBrain {
        AI chooses an ability and a target
    }
    class AbilityTrigger {
        a game event, e.g. took a hit
    }
    class CharacterAbilities {
        +Grant(definition)
        +Revoke(definition)
        +TryActivate(definition, aim) Result
        +Release(definition)
        +Cancel()
        events Started, Hit, Finished, Cancelled
    }
    class AbilitySet {
        <<Core>>
    }
    class AbilityPresenter {
        animation, sound, VFX
    }
    class AbilityDefinition {
        <<ScriptableObject>>
        Category, Tags, Icon
        Cost, Cooldown
        Windup, Active, Recovery
        Activation: Press, Hold, Channel
        MoveSpeed
    }
    class AbilityDelivery {
        <<abstract>>
        +Execute(context)
    }
    class AbilityEffect {
        <<abstract>>
        +Apply(context, target)
    }
    class StatusDefinition {
        buff, debuff, shield
    }
    PlayerAbilityInput --> CharacterAbilities : TryActivate
    NpcAbilityBrain --> CharacterAbilities : TryActivate
    AbilityTrigger --> CharacterAbilities : TryActivate
    CharacterAbilities --> AbilitySet
    AbilityPresenter ..> CharacterAbilities : listens to events
    CharacterAbilities --> "0..*" AbilityDefinition
    AbilityDefinition *-- "1" AbilityDelivery
    AbilityDefinition *-- "1..*" AbilityEffect
    AbilityDelivery <|-- SelfDelivery
    AbilityDelivery <|-- MeleeDelivery
    AbilityDelivery <|-- ProjectileDelivery
    AbilityDelivery <|-- HitscanDelivery
    AbilityDelivery <|-- AreaDelivery
    AbilityEffect <|-- DamageEffect
    AbilityEffect <|-- HealEffect
    AbilityEffect <|-- TeleportEffect
    AbilityEffect <|-- KnockbackEffect
    AbilityEffect <|-- ApplyStatusEffect
    ApplyStatusEffect --> StatusDefinition
```

A solid arrow means "uses", a dashed one "listens to events", a diamond "consists of", an empty triangle "is a kind of".

**Planned but not written yet:** `HitscanDelivery`, `AreaDelivery`, `HealEffect`, `AbilityTrigger`, `NpcAbilityBrain` and the `Channel` mode. The first five abilities do not need them, so each is added together with the first mechanic that uses it.

An ability also has a target filter: an enemy, an ally or the character itself. So healing does not hit an enemy, and your own fireball does not hurt an ally, if it is set up that way.

A weapon (`WeaponDefinition`) gives its abilities and combos while the character holds it. Its main attack (`Attack`) is called by `PlayerWeaponInput`, so a new weapon does not need a new button. If both the character and the weapon give the same ability, it disappears only when both have taken it back. Details: [Weapons](../Game/Mechanics.md#weapons-pick-up-and-drop).

## What the character stores

The Core layer: plain C# without a scene, so the rules are covered by tests.

```mermaid
classDiagram
    direction TB
    class AbilitySet {
        +TryActivate(ability) Result
        +Tick(deltaTime)
    }
    class Ability {
        +Phase
        +CooldownLeft
        +CanActivate(owner) Result
    }
    class Combatant {
        +Team
        +HasTag(tag)
        +TakeDamage(damage)
        +Heal(amount)
        +AddStatus(status)
        +RemoveStatus(id)
        events Damaged, Died
    }
    class CombatantBody {
        <<Gameplay>>
        a collider in the scene
    }
    class Health {
        Current, Max
    }
    class Resources {
        mana, stamina
        +CanPay(cost)
        +TryPay(cost)
        +Restore()
    }
    class Stats {
        +Get(stat)
        MoveSpeed, Power
        Armor, DamageTaken
    }
    class StatusCollection {
        active statuses
    }
    class Status {
        TimeLeft, Stacks, ShieldLeft
    }
    class StatusSpec {
        immutable rules of a status
        Tags, Modifiers, Shield
    }
    AbilitySet *-- "0..*" Ability
    AbilitySet --> Combatant : check and pay the cost
    CombatantBody --> Combatant
    Combatant *-- Health
    Combatant *-- Resources
    Combatant *-- Stats
    Combatant *-- StatusCollection
    StatusCollection *-- "0..*" Status
    Status --> StatusSpec
    StatusCollection ..> Stats : applies modifiers
```

- **Damage.** `TakeDamage` first subtracts armor, then multiplies by `DamageTaken`, then a shield from a status absorbs the damage, and only the rest reaches `Health`. Periodic damage from statuses ignores armor.
- **Buffs and debuffs.** They are one class, `Status`. They differ in numbers and tags: `Stunned` forbids abilities, `Burning` marks burning, and periodic damage and healing are set by the numbers of the status: `DamagePerTick`, `HealPerTick`, `TickInterval`. There is no separate effect for that.
- **Shield block.** The status lowers the `DamageTaken` stat, the multiplier of received damage.
- **Targets without abilities.** A crate or a door can have a `Combatant` without `CharacterAbilities`, which makes it breakable. `CombatantBody` updates its statuses.

## How an activation goes

```mermaid
sequenceDiagram
    participant I as Button or AI
    participant C as CharacterAbilities
    participant S as AbilitySet and Ability
    participant D as ProjectileDelivery
    participant E as Effects
    participant T as Combatant of the target
    I->>C: TryActivate
    C->>S: TryActivate
    Note over S: checks cooldown, mana,<br/>prohibitions and being busy
    S-->>C: Result
    C-->>I: success or the reason of refusal
    Note over C: Started event: animation, sound
    Note over S: windup is over: pay mana,<br/>start the cooldown
    S-->>C: Active phase
    C->>D: Execute
    Note over D: the projectile flies and hits
    D->>E: Apply
    E->>T: TakeDamage
    E->>T: AddStatus
    D-->>C: Hit event
    S-->>C: the phases are over
    Note over C: Finished event: the character is free
```

For AI or a trap the sequence is the same, only the first participant changes. `AbilityTrigger` provides reactive abilities, such as "took a hit, raised a shield", and calls `TryActivate` directly, outside the brain.

### Phases

```mermaid
stateDiagram-v2
    direction LR
    [*] --> Idle
    Idle --> Windup : TryActivate
    Windup --> Active : windup is over
    Active --> Recovery
    Recovery --> Idle : finished
    Windup --> Idle : interrupted, nothing spent
```

- **The cost** is checked at the start and paid on entering Active. If there is no longer enough mana, the ability is cancelled.
- **The cooldown** is a separate timer that starts with Active.
- **Hold and Channel** keep Active until the button is released: a shield block, a beam, sustained healing.
- **An instant ability** has zero phase durations.
- **At one time** a character performs one ability with phases. Instant ones do not interrupt it. A request made during another action is remembered for a moment (currently 0.25 seconds) and performed as soon as the character is free.
- **On the move** the character can hit, shoot and cast. `MoveSpeed` of an ability: 1 does not slow down, 0 stops. It applies from the windup to the end of Recovery as a temporary modifier in `Stats`.
- **Stun and death** forbid new abilities and cancel the current one.

## Combos and attack series

Each attack of a series is an ordinary ability with its own damage and animation. `ComboDefinition` only describes the transitions.

```mermaid
classDiagram
    direction LR
    class ComboTracker {
        <<Core>>
        +Resolve(request) Ability
        remembers the step and the time
    }
    class CharacterAbilities {
        TryActivate first asks
        whether a combo is going on
    }
    class ComboDefinition {
        <<ScriptableObject>>
        Steps, one or more
        After, Request, Next, Window
    }
    CharacterAbilities --> ComboTracker
    CharacterAbilities --> ComboDefinition
```

| Step field | Meaning |
|---|---|
| `After` | after which attack |
| `Request` | which request came |
| `Next` | what to perform |
| `Window` | how much time there is for it |

```mermaid
flowchart LR
    s1["Attack 1"] -->|sword again| s2["Attack 2"] -->|sword again| s3["Attack 3"]
    s2 -.->|fireball| f["Fire strike<br/>an example for the future"]
```

A series with one sword and a combo of different abilities work the same way, so a new combo is added as an asset, without code. The window opens in the Recovery of the previous attack, and the next attack cuts this return to the stance short. If the window has passed, the series starts from the first attack. NPCs use the same combos.

## The first five abilities

| Ability | Activation | Delivery | Effects | Note |
|---|---|---|---|---|
| Sword fighting | Press | Melee | Damage | A series of 3 attacks through `ComboDefinition` |
| Bow shot | Press | Projectile | Damage | Drawing the bow is the Windup phase |
| Fireball | Press | Projectile | Damage + "burning" status | Spends mana |
| Shield | Hold | Self | "Blocking" status | Works while the button is held. Looks like a translucent dome around the character and protects from all sides |
| Dash | Press | Self | Teleport | Instant movement over a short distance |

The teleport goes in the direction of movement, or towards the aim if the character stands still. It does not pass through walls: the character appears at the last free spot before the obstacle. It does pass through enemies.

## Other examples of the same design

| Ability | Activation | Delivery | Effects |
|---|---|---|---|
| Self-heal | Press | Self | Heal |
| Magic shield | Press | Self | "Shield" status that absorbs damage |
| Speed buff | Press | Self | Status: higher speed |
| Poison cloud | Press | Area | "Poison" status |
| Spear thrust | Press | Melee, a narrow and long area | Damage |
| Shotgun blast | Press | Hitscan | Damage + knockback |

This illustrates what the design allows and is not a list of approved abilities.

## How to add a new ability

Step by step for a designer: [DesignerGuide.md](../DesignerGuide.md).

1. **From existing parts:** create an `AbilityDefinition` asset, choose the delivery and effects, set the numbers. No code is needed.
2. **With new behaviour:** write one subclass of `AbilityDelivery` or `AbilityEffect`. The rest of the system does not change.
3. **Give it to a character:** add the ability or combo to the starting lists of its `CharacterDefinition`, give it with a weapon or call `Grant` during play.
4. **Assign the call:** a button for the player or a condition for AI, such as "heal when health is below 30%".

How abilities use movement, aiming and animation is described in [Working with abilities](Character.md#working-with-abilities).

## Assumptions

- The game is single-player. The design does not provide for multiplayer.
- The sword series of 3 attacks, the shield on a held button and the teleport rules are assumptions that Mark can change.
- The prototype buttons are described in [Controls](../Game/Mechanics.md#controls).
- The inventory, loadouts and AI behaviour are separate mechanics. They connect through `Grant` and `TryActivate`.
- The delivery and effects are stored inside the asset through `SerializeReference`, with a small custom type menu in the Inspector.

## Design changes

- Check this file before working on abilities. The code and the design must match.
- Put a small clarification (a new field, a method name) into this file in the same pull request as the code.
- Agree a change to the boundaries between parts or to "Rules we do not break" with Mark first.
- Record every agreed change as a row in the log.

| Date | What changed | Why |
|---|---|---|
| 2027-01-01 | First version of the design | The agreed base of the prototype |
| 2027-01-01 | Status rules moved to `StatusSpec`, the `DamageTaken` multiplier added | This is how the combat core is built, a shield block lowers received damage |
| 2027-01-01 | Planned parts marked, `KnockbackEffect` added, request buffering and teleport direction clarified | This is how the ability code works |
| 2027-01-01 | Sword attacks come from a picked-up sword, not from the character's starting list | Mark asked for picking up and dropping the sword |
| 2027-01-01 | The attack button calls `Attack` of the held weapon, ability grants are counted | A new weapon is added without code and does not take away the character's abilities |
