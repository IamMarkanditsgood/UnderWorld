# UnderWorld: main file

This is the entry point. Start here, then open the document you need for the task.

@Docs/Game/GameDesign.md

## Language

**Everything is in English except the conversation with Mark, which is in Ukrainian.** English covers in-game text, code, comments, Inspector and menu text, logs, asset and file names, documents and diagrams, commits, branches, and pull requests.

## What to read

| Task | Read before you start |
|---|---|
| Any work with code, scenes, prefabs or packages | `Docs/UnityGuide.md` |
| A game mechanic, balance, controls | `Docs/Game/Mechanics.md` and `Docs/UnityGuide.md` |
| The player, enemies, NPCs, dialogues | `Docs/Game/Characters.md` and `Docs/Game/Mechanics.md` |
| Character code: movement, camera, input, AI, animation, creation | `Docs/Architecture/Character.md` |
| Combat code: abilities, combos, statuses, damage, health | `Docs/Architecture/Abilities.md` |
| Interaction with the world: doors, chests, pickups, starting a conversation | `Docs/Architecture/Interaction.md` |
| Adding weapons, abilities and statuses without code | `Docs/DesignerGuide.md` |
| Branches, commits, plugins, pull requests | `Docs/GitWorkflow.md` |
| Genre, idea, style, game loop | `Docs/Game/GameDesign.md` (already included above) |

## Project

- Unity 6000.3.31f1 (Unity 6.3 LTS), URP 17.3, Input System 1.20.2, Test Framework 1.6. Exact versions: `ProjectSettings/ProjectVersion.txt` and `Packages/manifest.json`.
- Input actions are in `Assets/InputSystem_Actions.inputactions`. The old `UnityEngine.Input` is disabled in this project.
- The repository is public: do not add keys, passwords or paid assets.

## Workflow

1. Read the documents from the table and the existing code next to the change.
2. If the task needs a game decision that is marked "not decided", ask Mark. Do not invent game content. Decide technical details yourself and mark them as assumptions.
3. Create a separate branch from a fresh `dev`, following `Docs/GitWorkflow.md`.
4. Make the smallest change that fully solves the task, following `Docs/UnityGuide.md`.
5. Check the result against the checklist at the end of `Docs/UnityGuide.md`. If the Unity editor is not available, say plainly what was not checked.
6. If a mechanic, a character or an architecture decision changed, update its document in the same pull request.

## Main rules

- One responsibility per class. Composition over deep inheritance.
- Dependencies are passed explicitly. Singletons only under the conditions in `Docs/UnityGuide.md`.
- Game rules live in plain C# classes, and `MonoBehaviour` connects them to Unity.
- Balance numbers live in a `ScriptableObject`, not in code.
- A pattern or an abstraction appears when it solves an existing problem.
- Code matches the diagrams in `Docs/Architecture`. If they differ, update the diagram in the same pull request, but agree any change to its core rules with Mark first.
- All development goes through `dev`. Do not touch `main` until Mark directly asks for it. Every mechanic has its own branch and a pull request into `dev`. Every plugin is added in a separate commit.
- An asset and its `.meta` are always committed together.
