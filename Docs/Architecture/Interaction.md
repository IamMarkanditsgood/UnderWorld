# Interaction architecture

Back to the [main file](../../CLAUDE.md). Related: [Character.md](Character.md), [Abilities.md](Abilities.md). General code rules: [UnityGuide.md](../UnityGuide.md).

A door, a lever, a chest, a sword on the ground and an NPC all work the same for the player: come closer, see the prompt, press E. The character commands the object through the `IInteractable` interface. The object decides what the command means and reports the result with an event. An observer hears the event and gives commands to animations, effects, other objects or NPCs.

## Rules we do not break

1. The character knows only `IInteractable`. It has no checks like "if this is a door".
2. What objects share lives in the abstract class `Interactable`. Their own logic lives in subclasses: `Door`, `Lever`, later `Chest` or `NpcTalk`.
3. An object changes only its own state and reports it with an event. It does not know who reacts.
4. Animations, effects and links between objects live in observers.
5. The player and NPCs use the same `Interactor`. Only the choice of the target differs.

## Parts

```mermaid
classDiagram
    direction TB
    class PlayerInteractionInput {
        E button
    }
    class InteractionFocus {
        +Current
        nearest to the cursor
    }
    class NpcBrain {
        AI picks the target itself
    }
    class Interactor {
        Reach
        +TryInteract(target) bool
    }
    class IInteractable {
        <<interface>>
        +Prompt
        +CanInteract(user) bool
        +Interact(user)
        event Happened
    }
    class Interactable {
        <<abstract>>
        #OnInteract(user)
        #Raise(kind, user)
    }
    class Door {
        +Open()
        +Close()
    }
    class Lever {
        +IsOn
    }
    class InteractionObserver {
        when an event, do a command
    }
    class Reactions {
        animation, effect,
        another object, NPC
    }
    PlayerInteractionInput --> InteractionFocus : which target
    PlayerInteractionInput --> Interactor : TryInteract
    NpcBrain --> Interactor : TryInteract
    Interactor --> IInteractable : Interact
    IInteractable <|.. Interactable
    Interactable <|-- Door
    Interactable <|-- Lever
    InteractionObserver ..> Interactable : listens to Happened
    InteractionObserver --> Reactions : commands
```

A solid arrow means "uses", a dashed one "listens to events or implements", a hollow triangle "is a kind of".

| Part | Where it is | Responsibility |
|---|---|---|
| `Interactor` | on a character | Is the character alive and not stunned, is the target within reach, is there no wall between them |
| `InteractionFocus`, `PlayerInteractionInput` | on the player | Pick the target and read the button. Parts of `PlayerBrain` |
| `InteractionPrompt` | in the scene | Shows the prompt above the target |
| `Interactable` and subclasses | on an object | State and logic of the object, the `Happened` event |
| `InteractionObserver` | on an object or separately | Turns an event into commands, set up in the Inspector |

`NpcBrain` is planned and not written yet.

## From the button to the animation

```mermaid
sequenceDiagram
    participant P as Player or AI
    participant I as Interactor
    participant L as Lever
    participant O as InteractionObserver
    participant G as Door, the gate
    participant V as Gate animation
    P->>I: TryInteract(target)
    Note over I: alive, within reach, no wall
    I->>L: Interact(user)
    Note over L: changes its state
    L-->>O: event Happened: Activated
    O->>G: Open
    G-->>O: event Happened: Activated
    O->>V: Activate
```

The diagram shows one observer for simplicity. The scene has two: one links the lever to the gate, the other moves the leaf inside the gate itself. So the leaf moves the same way no matter who opened the gate.

`InteractionEvent` holds the kind of the event, the object and the user. There are only three kinds on purpose, so that new objects do not add new ones:

| Kind | When |
|---|---|
| `Used` | a character has just interacted |
| `Activated` | the object switched on: a door opened, a conversation started |
| `Deactivated` | the object switched off: a door closed, a conversation ended |

Code that needs to know who interacted, such as an NPC turning to the player, subscribes to `Happened` directly.

## How the player's target is picked

1. Take the objects the `Interactor` can reach: 2 m to the nearest point, not through a wall.
2. Pick the one nearest to the cursor. With a single object nearby there is no need to point at it.
3. The prompt and the button always mean the same object.

## How to add something new

**A ready object, no code:** put `Prefabs/World/Door` or `Lever` in the scene and change the prompt text.

**Link objects, no code:** add an `InteractionObserver`, set the lever as `Source`, and in `Reactions` choose when and what to do, e.g. `Activated` and `Door.Open`. Sound, particles and animation are connected the same way.

**A new kind of object, with code:** one subclass of `Interactable`. The rest of the system does not change.

```csharp
public sealed class Chest : Interactable
{
    private bool _isOpen;

    public override string Prompt => "Open";

    public override bool CanInteract(GameObject user) => !_isOpen && base.CanInteract(user);

    protected override void OnInteract(GameObject user)
    {
        _isOpen = true;
        Raise(InteractionEventKind.Activated, user);
    }
}
```

| Future object | What `OnInteract` does |
|---|---|
| Chest | Opens and drops its content on the ground. Opens the inventory once there is one |
| Sword on the ground | Gives itself to the `CharacterEquipment` of whoever took it |
| NPC | Starts a dialogue. The character stands still meanwhile, but the game is not paused |
| Locked door | `CanInteract` checks for the key |

An object takes the systems of a character (weapon, inventory, dialogue) from `user`, not from a singleton or a scene search.

## Development order

1. **Base, door and lever:** done.
2. **Sword:** move picking up to this system. Until then it has its own input action on the same E button, and when both a door and a sword are near, the door wins.
3. **Chest.**
4. **Inventory and dialogues:** separate mechanics with their own documents.

## Assumptions

- One button, E, for everything. There is no menu with several options.
- The prompt is a simple text above the object. The choice between uGUI and UI Toolkit is still open.
- Doors and gates slide sideways, so that they do not push the character. This is a prototype animation (`TwoPoseMotion`).
- Holding the button, a reason for refusal ("Needs a key") and long interactions appear together with the first object that needs them.

## Changing this design

- Check this file before working on interaction. Code and design must match.
- Put a small refinement here in the same pull request as the code.
- Mark approves changes to the borders between parts or to "Rules we do not break" first.
- Log every approved change.

| Date | What changed | Why |
|---|---|---|
| 2027-01-01 | First version | Mark asked for a modular base for doors, chests, inventory and dialogues |
| 2027-01-01 | Shortened: `IInteractable`, logic in subclasses of the abstract `Interactable`, an event and `InteractionObserver` instead of separate actions and conditions | Mark approved the design and asked to make it simpler |
