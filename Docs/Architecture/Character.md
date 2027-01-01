# Character architecture

Back to the [main file](../../CLAUDE.md). Abilities are described separately: [Abilities.md](Abilities.md). General code rules: [UnityGuide.md](../UnityGuide.md).

The player and NPCs are the same `Character` built from the same parts: state, abilities, movement and looks. The only difference is the **brain**, which decides what to do: the player's buttons or AI.

How to change this design is described in [Design changes](#design-changes).

## Rules we do not break

1. `Character` only connects the parts and passes commands. It holds no rules of combat, movement or animation.
2. Only `CharacterMotor` changes the character's position: walking, teleports and knockback go through it.
3. Only `CharacterAnimator` controls animations.
4. The brain does not move the character itself, it gives commands: "go there", "look here", "use the ability".
5. `Character` sets the order in which the parts run in a frame, not Unity's script order.
6. A new capability of a character is a separate component, not new code in `Character`.

## What a character is made of

```mermaid
classDiagram
    direction TB
    class ICharacterBrain {
        <<interface>>
        +Think(character, deltaTime)
    }
    class Character {
        +Move(direction)
        +LookAt(aim)
        +Abilities
        +Motor
        +Combatant
        +Died
    }
    class CombatantBody {
        a collider in the scene
        receives hits
    }
    class CharacterSockets {
        points on the model
        hand, weapon, body
    }
    class CharacterAbilities {
        +Grant() Revoke()
        +TryActivate()
        +Release() Cancel()
    }
    class Combatant {
        <<Core>>
        Health, Resources
        Stats, StatusCollection
        Team
    }
    class ICharacterMover {
        <<interface>>
        +MoveDirection
        +TryTeleport(offset) bool
        +AddImpulse(velocity)
    }
    class CharacterMotor {
        +Move(direction)
        +Stop()
        +Face(direction)
        Velocity, IsGrounded
    }
    class AbilityPresenter {
        sound and effects of abilities
    }
    class CharacterAnimator {
        the only one to control animations
    }
    ICharacterBrain --> Character : commands
    Character *-- CombatantBody
    Character *-- CharacterSockets
    Character *-- CharacterAbilities
    Character *-- Combatant
    Character *-- CharacterMotor
    ICharacterMover <|.. CharacterMotor
    CharacterAbilities --> Combatant
    AbilityPresenter ..> CharacterAbilities : listens to events
    AbilityPresenter --> CharacterAnimator : ability animation
    CharacterAnimator ..> CharacterMotor : reads the speed
```

A solid arrow means "uses", a dashed one "listens, reads or implements", a diamond "consists of".

`CharacterEquipment` holds the weapon in the hands: it puts the model into `CharacterSockets` and gives abilities through `Grant`.

The character interacts with doors, levers and other objects through `Interactor`: [Interaction.md](Interaction.md).

A future part that we do not build now: armor.

## Who controls a character

```mermaid
classDiagram
    direction TB
    class ICharacterBrain {
        <<interface>>
        +Think(character, deltaTime)
    }
    class PlayerBrain {
        turns button presses into commands
    }
    class NpcBrain {
        calm, chase, attack, flee
    }
    class PlayerInputReader {
        reads the Input System
    }
    class PlayerCamera {
        movement direction in the world
        point under the cursor
    }
    class PlayerAbilityInput {
        a button to an ability
    }
    class PlayerInteractionInput {
        button to a nearby object
    }
    class NpcPerception {
        who it sees, the nearest target
    }
    class NpcNavigation {
        a path around obstacles
    }
    class NpcAbilityBrain {
        chooses an ability
    }
    ICharacterBrain <|.. PlayerBrain
    ICharacterBrain <|.. NpcBrain
    PlayerBrain *-- PlayerInputReader
    PlayerBrain *-- PlayerCamera
    PlayerBrain *-- PlayerAbilityInput
    PlayerBrain *-- PlayerInteractionInput
    NpcBrain *-- NpcPerception
    NpcBrain *-- NpcNavigation
    NpcBrain *-- NpcAbilityBrain
```

- **The camera** looks from above at an angle, as in Diablo or Path of Exile. Only `PlayerCamera` depends on it: it turns WASD into a direction in the world and gives the aim point under the cursor. WASD directions are relative to the screen, and the camera does not rotate. The aim point lies at the height of the character's hand, so projectiles fly horizontally.
- **Player controls:** WASD only moves the body, the mouse sets the look direction, the aim and some abilities. So the character can walk backwards or sideways.
- **The path of an NPC** is calculated by Unity's standard navigation, but the NPC walks it through the same `CharacterMotor`. So slows, stuns and teleports affect NPCs without separate code.
- A new kind of control, such as a cutscene or a tamed beast, means a new brain without changes to the character.

## One frame

```mermaid
sequenceDiagram
    participant B as Brain
    participant C as Character
    participant S as Combatant
    participant A as CharacterAbilities
    participant M as CharacterMotor
    participant V as CharacterAnimator
    C->>S: 1. Tick, statuses
    C->>B: 2. Think
    B->>C: 3. Move, LookAt
    opt the character uses an ability
        B->>A: 4. TryActivate(ability, aim)
    end
    C->>A: 5. Tick, ability phases
    opt the ability moves the character
        A-->>M: 6. TryTeleport
    end
    C->>S: 7. Stats.Get(MoveSpeed)
    C->>M: 8. Tick, one movement step at this speed
    V-->>M: 9. reads Velocity
```

Statuses are updated first, so a stun already applies in this frame.

## States

Three independent layers work at the same time instead of one big state machine. So the character can hit, shoot and cast on the move, and a new ability does not need a state such as "running and swinging a sword".

```mermaid
stateDiagram-v2
    state "Life" as Life {
        state "Active" as Alive
        state "Stunned" as Stun
        state "Dead" as Dead
        [*] --> Alive
        Alive --> Stun : has the Stunned tag
        Stun --> Alive : the tag is removed
        Alive --> Dead : Died
        Stun --> Dead : Died
    }
    state "Movement" as Movement {
        state "Standing" as Stand
        state "Moving" as Walk
        state "In the air" as Air
        [*] --> Stand
        Stand --> Walk
        Walk --> Stand
        Walk --> Air
        Air --> Walk
        Stand --> Air
        Air --> Stand
    }
    state "Action" as Action {
        state "Free" as Free
        state "Using an ability" as Busy
        [*] --> Free
        Free --> Busy : TryActivate
        Busy --> Free : finished or cancelled
    }
```

- **Life** is not stored separately: `Stunned` is a tag in `Combatant`, and death arrives as the `Died` event.
- **Stun and death** interrupt the ability and stop walking. Falling continues.
- **After death** the character cancels its ability, stops moving, switches the brain off and reports it with the `Died` event. The game decides what comes next: loot, disappearing or respawning.
- **On the move** the action animation plays on the upper body while the legs keep walking.

## How a character is created

```mermaid
flowchart TB
    spawn["Bootstrap or a spawn point"] -->|"Create(definition, position)"| factory["CharacterFactory"]
    factory -->|reads| definition["CharacterDefinition, ScriptableObject<br/>DisplayName, Prefab, Combat<br/>StartingAbilities, StartingCombos"]
    definition -->|reference| base["Character.prefab<br/>shared parts"]
    factory -->|result| instance["Character in the scene<br/>its own health, statuses, cooldowns"]
    base --> player["Player.prefab<br/>+ PlayerBrain"]
    base --> npc["Npc.prefab<br/>+ NpcBrain"]
```

`CharacterFactory` creates the object from the prefab, creates a `Combatant` from the base numbers, calls `Initialize` of the parts and gives the abilities through `Grant`.

Team, health, mana, speed and armor are in `CharacterDefinition.Combat` (the `CombatantSettings` class). The feel of movement (acceleration, turning, gravity, fading of a push) is in a separate `MovementConfig` asset. The looks and the set of parts are in the prefab. The assets are shared by identical characters and do not change during play.

A character without a brain is also valid: it just stands there, like a training dummy.

## Working with abilities

| What | Who does it | How |
|---|---|---|
| Speed | `Character` | Reads `MoveSpeed` from `Stats` every frame and passes it to `CharacterMotor`. Buffs, debuffs and the slow from an ability are already included |
| Dash (teleport) | `TeleportEffect` | Calls `TryTeleport`. The motor finds the last free spot before a wall, passes through enemies but does not stop inside them |
| Knockback | An ability effect | Calls `AddImpulse`. The impulse fades by itself, and walls stop it |
| Aim | The brain | Passes a point in the world. The projectile flies from the hand to this point |
| Turning | `Character` | Always looks at the aim set by the brain: for the player it is the point under the mouse. The movement direction does not affect turning. Stunned and dead characters do not turn |
| Stun | `Character` | Does not pass movement commands while the `Stunned` tag is present. The ability system itself blocks abilities |
| Weapon | `CharacterEquipment` | Puts the model into `CharacterSockets` and gives abilities through `Grant` |

Abilities know about movement only through the narrow `ICharacterMover` interface. A crate or a door does not have it, so effects do not move them.

## How to add something new

1. **A new enemy from existing parts:** create a `CharacterDefinition`, set its numbers and abilities, make a prefab variant with the model. No code is needed.
2. **New AI behaviour:** add a state to `NpcBrain` or write a new brain.
3. **A new capability of a character,** such as picking up items: a separate component on the prefab.
4. **A new stat:** add it to `Stats`, and buffs and debuffs work with it right away.

## Development order

Every step has its own branch and pull request, following [GitWorkflow.md](../GitWorkflow.md).

1. **State:** `Combatant`, `Health`, `Stats`, statuses and their tests.
2. **The player character:** movement, camera, `PlayerBrain`, creation from a `CharacterDefinition`.
3. **Abilities:** the first five, on a training dummy.
4. **NPCs:** an `NpcBrain` that notices the player, walks up and attacks with the same abilities.

The first version is built from simple geometric shapes, without models or textures.

## Assumptions

- Movement uses `CharacterController`. Forces do not affect it, so we calculate knockback ourselves.
- NPC navigation uses `NavMeshAgent`, which only calculates the path, while `CharacterMotor` changes the position.
- Basic movement includes walking, running, turning and falling. Jumping and crouching: not decided.
- `CharacterAnimator` is planned and will appear together with the models.
- Animations do not move the character (root motion is off).
- The inventory, equipment, interaction with items, dialogues and saving are separate mechanics.

## Design changes

- Check this file before working on the character. The code and the design must match.
- Put a small clarification (a new field, a method name) into this file in the same pull request as the code.
- Agree a change to the boundaries between parts or to "Rules we do not break" with Mark first.
- Record every agreed change as a row in the log.

| Date | What changed | Why |
|---|---|---|
| 2027-01-01 | First version of the design | The agreed base of the prototype |
| 2027-01-01 | Camera from above at an angle, aim under the cursor, movement on WASD | Mark's decision |
| 2027-01-01 | `TryTeleport` and `AddImpulse` moved to `ICharacterMover` | Abilities do not depend on a particular movement class |
| 2027-01-01 | `BaseStats` became `Combat` of type `CombatantSettings`, `MovementConfig` added, `Character` passes the speed to movement | This is how the character code works |
| 2027-01-01 | Added `Interactor` and `PlayerInteractionInput` | Interaction with doors and levers |
