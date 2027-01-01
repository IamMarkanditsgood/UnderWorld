# Mechanics

The overall idea of the game: [GameDesign.md](GameDesign.md). Who uses the mechanics: [Characters.md](Characters.md).

## List

| Mechanic | Status | Depends on |
|---|---|---|
| Character: movement, camera, controls ([diagram](../Architecture/Character.md)) | Approved | |
| Ability and combo system ([diagram](../Architecture/Abilities.md)) | Approved | Character |
| Sword, bow, fireball, shield, dash ([description](../Architecture/Abilities.md#the-first-five-abilities)) | Approved | Ability system |
| [Weapons: pick up and drop](#weapons-pick-up-and-drop) | Approved | Ability system |
| [Interaction: door and lever](#interaction-door-and-lever) ([design](../Architecture/Interaction.md)) | Approved | Character |

Statuses:

- **Idea**: under discussion, no code yet.
- **Approved**: Mark has agreed, it can be implemented.
- **Implemented**: works in the game, and the description matches the code.

## Controls

| Button | Action |
|---|---|
| WASD | move |
| Mouse | aim |
| Left mouse button | attack with the held weapon |
| Right mouse button | fireball |
| Shift | dash |
| Space (hold) | shield (assumption) |
| Q | bow (assumption) |
| E | interact: door, lever, pick up a weapon |
| G | drop the weapon |

The bindings live in `Assets/InputSystem_Actions.inputactions`. The template already has the actions Move, Look, Attack, Interact, Crouch, Jump, Previous, Next and Sprint. Which of them the game needs: not decided.

## Weapons: pick up and drop

- **Status:** Approved
- **What the player does:** walks up to a sword, picks it up, attacks with it and can drop it.
- **What happens in response:** the sword appears in the hand and gives a series of attacks. Once dropped, it lies at the character's feet and can be picked up again.
- **Rules and limits:** one weapon in the hands. Picking up another one leaves the old one on the ground. Without a weapon its attacks are not available.
- **Balance numbers:** pick-up radius 2 m.
- **Special cases:** dropping the weapon during an attack cancels the attack. If several swords are near, the closest one is taken.
- **Done when:** without a sword the left mouse button does nothing, with a sword it attacks, after G it does nothing again.
- **Where in the code:** `Scripts/Gameplay/Weapons`, the asset `Configs/Weapons/Sword.asset`, the prefabs in `Prefabs/Weapons`.
- **How to add a new weapon:** the menu **UnderWorld > New Weapon...**, then follow the [designer guide](../DesignerGuide.md#1-new-weapon).

## Interaction: door and lever

- **Status:** Approved
- **What the player does:** comes to a door or a lever, sees the prompt and presses E.
- **What happens in response:** the door opens or closes. The lever opens and closes a gate that cannot be opened by hand.
- **Rules and limits:** reaches 2 m and not through a wall. Of several objects, the nearest to the cursor is picked. Dead and stunned characters do not interact.
- **Balance numbers:** reach 2 m (`Interactor` in the character prefab), leaf movement 0.4 s.
- **Done when:** in the `Prototype` scene the door opens with E and the gate only with the lever.
- **Where in code:** `Scripts/Gameplay/Interaction`, `Scripts/Gameplay/World`, prefabs `Prefabs/World`.

## Template

Copy the block below for a new mechanic and add a row to the list. Only the first three points are required.

```markdown
## Mechanic name

- **Status:** Idea
- **What the player does:**
- **What happens in response:**
- **Why the game needs it:**
- **Rules and limits:** (cost, cooldown, when unavailable)
- **Balance numbers:** (name, starting value, unit)
- **Special cases:** (death during the action, pause, two actions at once)
- **What is seen and heard:**
- **Done when:** (what can be checked in the game)
- **Where in the code:** (filled in after implementation)
```
