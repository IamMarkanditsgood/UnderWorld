# Working with Unity: architecture and code

Rules for Unity 6000.3. Back to the [main file](../CLAUDE.md). The mark "project decision" means our own choice, not a Unity requirement. It can be changed by updating this file.

## 1. The main principle

Start with the simplest solution that is easy to read and check. SOLID and patterns help when code really changes or repeats. Unity directly advises against adding them for their own sake [1]. Duplication in two places is better than a poor shared abstraction [3].

## 2. OOP

- **Encapsulation.** Only the owner changes its state, through methods: `health.TakeDamage(10)`, not `health.Current -= 10`. Fields are private, and use `[SerializeField] private` for the Inspector.
- **Abstraction.** From the outside you see what an object does, not how.
- **Inheritance.** Only for a true "is a kind of", preferably one level deep. Classes are `sealed` unless inheritance is intended.
- **Polymorphism.** Instead of a `switch` on the type of an enemy or a weapon, when there really are several variants and their number grows.
- **Composition.** The main way to build objects: the player consists of movement, health and attack as separate components, not of an `Entity → Character → Player` chain [5].

## 3. SOLID in Unity

| Principle | Rule here | Sign of a violation |
|---|---|---|
| **S**: single responsibility | Input, movement, health, sound and UI in different classes | The class is described with an "and", `PlayerController` grows endlessly |
| **O**: open for extension | A new weapon means a new class or config, not an edit of the old ones | Every new item adds a `case` to the same `switch` |
| **L**: substitution | A subclass does everything the base type promises | `NotImplementedException` or an empty `override` |
| **I**: narrow interfaces | `IDamageable` and `IInteractable` separately | A class implements methods it does not need |
| **D**: dependency inversion | Game rules know nothing about the scene, disk or network and work through an interface | A game class creates a save itself or searches for objects in the scene |

Add an interface when there is a second implementation, a test needs a substitute, or there is a boundary between layers. Not every class needs an interface.

## 4. Layers

Project decision. Dependencies go only downwards:

| Layer | What it contains | Knows about |
|---|---|---|
| Bootstrap | Creating objects and passing dependencies | all layers |
| UI | Screens and HUD, only display and user input | Gameplay, Core |
| Gameplay | `MonoBehaviour`, physics, animation, input, configs | Core |
| Core | Game rules in plain C#, without a scene | nothing |

Core is tested without running the game. Very simple behaviour, such as a spinning coin, can be a single `MonoBehaviour`.

```csharp
using System;

namespace UnderWorld.Core
{
    public sealed class Health
    {
        public event Action<int> Changed;
        public event Action Died;

        public int Max { get; }
        public int Current { get; private set; }
        public bool IsDead => Current == 0;

        public Health(int max)
        {
            if (max <= 0) throw new ArgumentOutOfRangeException(nameof(max));
            Max = max;
            Current = max;
        }

        public void TakeDamage(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (IsDead || amount == 0) return;

            Current = Math.Max(0, Current - amount);
            Changed?.Invoke(Current);
            if (IsDead) Died?.Invoke();
        }
    }
}
```

Finished system designs: [character](Architecture/Character.md), [abilities](Architecture/Abilities.md), [interaction](Architecture/Interaction.md). Describe a new large system in `Docs/Architecture` before writing its code.

## 5. Dependencies

Choose the first option that fits:

1. **A method parameter**, if the object is needed once.
2. **A constructor** for plain C# classes.
3. **`[SerializeField]`** for components of the same prefab or scene.
4. **`Initialize(...)`** for a `MonoBehaviour` that needs a C# object. It is called by whoever created it, or by Bootstrap.

Dependencies are assembled in one place, the Bootstrap of the scene (Composition Root). We do not add a DI framework (VContainer, Reflex) for now: it is worth coming back to when manual wiring becomes inconvenient. This is a project decision.

- Do not use `GameObject.Find`, `Find...ByType` or `SendMessage` in game code.
- Call `GetComponent` for your own object in `Awake` and store the result.
- `Awake` sets up itself, `Start` talks to others. Do not treat the order of `Awake` between objects as guaranteed.
- Subscribe to events passed through `Initialize` in `Initialize` itself and unsubscribe in `OnDestroy`: `OnEnable` may run earlier.

## 6. Singleton

We do not use it by default. It combines two different things, a single instance and global access, and brings hidden dependencies, extra coupling and difficult tests [4]. It also gets in the way when there are two players [6].

Check first:

- Is this "Manager" needed at all? Often the logic belongs to the object itself.
- Need one instance? Create one in Bootstrap and pass it.
- No state? A static class with pure functions is enough.

A singleton is allowed only if all of this is true:

- it is a technical application-level service, not a player, score, inventory or level;
- a second instance would make no sense even in multiplayer;
- passing it explicitly is really inconvenient here, and the reason is recorded in section 14;
- a duplicate is destroyed, and the static state is reset (section 9).

A Service Locator has the same problem of hidden dependencies, so the same conditions apply.

## 7. Patterns: which one when

| Problem | Pattern |
|---|---|
| An action must notify several listeners (UI, sound, effects) | Observer: a plain C# event |
| The same, but between scenes or set up in the Inspector | An event channel on a `ScriptableObject` |
| Behaviour depends on a state (calm, chase, attack) | State |
| Interchangeable algorithms (kinds of movement, aiming) | Strategy |
| Frequent creation and destruction (bullets, effects) | Object Pool: the built-in `UnityEngine.Pool.ObjectPool<T>` |
| Creating different variants of one type | Factory |
| Undo, replay, a queue of actions | Command |
| Separating UI from game rules | MVP, and also MVVM for UI Toolkit |
| Many objects with shared data | Flyweight: a shared `ScriptableObject` |
| An expensive calculation that rarely changes | Dirty Flag |

Event channels are not for everything: if the sender and the listener are next to each other, a direct call is clearer. Every subscription has a matching unsubscription: `OnEnable` and `OnDisable`, or `Initialize` and `OnDestroy`.

## 8. Data

- Balance, stats and item descriptions are stored in a `ScriptableObject` with read-only access.
- **Do not change a `ScriptableObject` during play.** One asset is shared by everyone, and in the editor the changes stay after leaving Play Mode [8]. Current health lives in `Health`, the maximum in `HealthConfig`.
- Saving the game: separate simple classes with a version number, written through an interface. A `ScriptableObject` is not a save system.

```csharp
using UnityEngine;

namespace UnderWorld.Gameplay
{
    [CreateAssetMenu(menuName = "UnderWorld/Health Config")]
    public sealed class HealthConfig : ScriptableObject
    {
        [SerializeField, Min(1)] private int _maxHealth = 100;

        public int MaxHealth => _maxHealth;
    }
}
```

## 9. Unity specifics

- **Null checks.** For Unity objects write `if (obj == null)`. Do not use `?.`, `??` or `ReferenceEquals` on them: they do not see that the object is destroyed.
- **Update.** Do not keep empty `Update` methods. Physics goes into `FixedUpdate`, the camera into `LateUpdate`. Handle what changes rarely through events.
- **Physics.** Move bodies through `Rigidbody`, not `transform`. In Unity 6 the property is called `linearVelocity`.
- **Memory.** In code that runs every frame: no LINQ, string concatenation or new collections. Use the `NonAlloc` variants or existing lists.
- **Optimisation.** Profiler first, changes second. The rules above do not need measurements, more complex optimisations do.
- **Async.** Use `Awaitable` for waiting in the game. One instance can be awaited only once, because they come from a pool [9]. Pass `destroyCancellationToken` and handle `OperationCanceledException`. `async void` only for Unity methods and event handlers. Never block the main thread with `Task.Result` or `Task.Wait`.
- **Threads.** Most of the Unity API works only on the main thread.
- **Static fields.** By default Unity clears them on entering Play Mode. If that is turned off for speed, they persist between runs [10]. So reset mutable static state explicitly:

```csharp
[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
private static void ResetStatics() => s_instance = null;
```

- **Input.** Only the Input System. Reading input is separate from movement: movement receives a direction, not a key.
- **UI.** uGUI or UI Toolkit is not chosen yet (section 14). Do not mix them without a reason.
- **Errors.** A missing reference in the Inspector must give a clear error at once and not be silently skipped. An empty `catch` is forbidden.

## 10. Project structure

Project decision. Create a folder together with the first file in it.

```text
Assets/
  _Project/
    Scripts/
      Core/        UnderWorld.Core.asmdef (No Engine References)
      Gameplay/    UnderWorld.Gameplay.asmdef
      UI/          UnderWorld.UI.asmdef
      Bootstrap/   UnderWorld.Bootstrap.asmdef
      Editor/      UnderWorld.Editor.asmdef (Editor platform only)
    Tests/
      EditMode/
      PlayMode/
    Configs/  Prefabs/  Scenes/  Art/  Audio/
  Settings/        URP settings from the template
```

- Inside a layer, group by feature: `Gameplay/Combat`, `Gameplay/Movement`, not `Interfaces`, `Enums`.
- Keep third-party assets outside `_Project` and do not edit their code.
- No spaces in file and folder names.

## 11. Code style

Project decision based on the Unity guide [7]. The difference: private fields use `_` instead of `m_`, both are acceptable.

| Element | Style |
|---|---|
| Classes, methods, properties, constants, enums | `PascalCase` |
| Private fields | `_camelCase` |
| Private static mutable fields | `s_camelCase` |
| Parameters, local variables | `camelCase` |
| Interfaces | `IDamageable` |
| Booleans | `isGrounded`, `HasKey`, `CanAttack` |
| Events | `DoorOpened` (after), `DoorOpening` (before) |
| Async methods | the `Async` suffix |

- The namespace matches the layer and the feature: `UnderWorld.Gameplay.Combat`.
- Unity 6.3 supports C# 9, so `namespace X;` without braces does not compile.
- One main type per file, and the file name matches the type.
- Write access modifiers explicitly. Use a constant or a config instead of "magic" numbers.
- A comment explains the reason and does not retell the code.
- When you rename a serialized field, add `[FormerlySerializedAs("oldName")]`, otherwise the values in prefabs disappear.

## 12. Scenes, prefabs, Git

Branches, commits and pull requests are described in [GitWorkflow.md](GitWorkflow.md).

- Make a repeated object a prefab and edit it there, not in the scene.
- Move and rename assets in the editor. Outside it, move them together with their `.meta`, otherwise references break.
- A script created outside the editor gets its `.meta` after Unity is opened. Commit it.
- Edit the YAML of scenes and prefabs by hand only in small spots, and check it in the editor.
- Do not commit `Library`, `Temp`, `Logs` or `UserSettings`.
- Add a new package when it meets an existing need. Commit `manifest.json` and `packages-lock.json` together.

## 13. Checking

Cover Core rules with EditMode tests: the normal case, limits, invalid data. PlayMode tests are needed where interaction with Unity matters. Start a bug fix, when possible, with a test that reproduces it.

Running without the interface, when the editor is installed and the project is closed in it. Do not add `-quit`: it is not supported during tests.

```bash
<path-to-Unity> -batchmode -projectPath . -runTests -testPlatform EditMode -testResults Logs/editmode.xml -logFile Logs/tests.log
```

Before finishing a task:

- [ ] The code compiles, and there are no new errors or warnings in the Console.
- [ ] The tests pass.
- [ ] The behaviour is checked in Play Mode.
- [ ] Every responsibility has its place, dependencies are explicit.
- [ ] Subscriptions have unsubscriptions, async actions are cancelled.
- [ ] Per-frame code does not allocate memory.
- [ ] Balance numbers are moved to a config.
- [ ] `.meta` files are added, and there are no extra files in the commit.
- [ ] The game documents and the diagrams in `Docs/Architecture` match what was done.

Say plainly what could not be checked.

## 14. Decisions

| Question | State |
|---|---|
| Dependencies | Manually through Bootstrap, without a DI framework |
| Singleton | No exceptions |
| UI: uGUI or UI Toolkit | Open, decide before the first screen |
| Multiplayer | No, the game is single-player |

## Sources

1. Unity: [patterns and SOLID, general advice](https://unity.com/blog/games/level-up-your-code-with-game-programming-patterns)
2. Unity: [SOLID and 11 patterns](https://unity.com/blog/game-programming-patterns-update-ebook), the basis of sections 3 and 7
3. Microsoft: [architectural principles](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/architectural-principles)
4. Game Programming Patterns: [Singleton](https://gameprogrammingpatterns.com/singleton.html)
5. Game Programming Patterns: [Component](https://gameprogrammingpatterns.com/component.html)
6. [Singleton alternatives in Unity](https://medium.com/@swiftroll3d/singleton-alternatives-in-unity-c-05d608ed7fa2)
7. Unity: [C# naming and style](https://unity.com/how-to/naming-and-code-style-tips-c-scripting-unity)
8. Unity: [data in ScriptableObject](https://unity.com/how-to/separate-game-data-logic-scriptable-objects) and [event channels](https://unity.com/how-to/scriptableobjects-event-channels-game-code)
9. Unity 6.3: [Awaitable](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/optimization/async-await-support/async-awaitable-introduction.md)
10. Unity 6.3: [entering Play Mode without a domain reload](https://docs.unity.com/en-us/engine/6000.3/manual/programming-environment/code-reload-serialization/code-reloading-editor/domain-reloading.md)
11. Unity 6.3: [programming best practices](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/get-started/programming-best-practices), the basis of section 9
12. Unity: [organising the project](https://unity.com/how-to/organizing-your-project), the basis of sections 10 and 12
