# Designer guide

Back to the [main file](../CLAUDE.md). Everything here is done in Unity, without code.

All settings are in `Assets/_Project/Configs`. Select a file and change its fields in the Inspector. A yellow warning above the fields explains what is filled in incorrectly.

| I want to | Section |
|---|---|
| Add a weapon | [1](#1-new-weapon) |
| Change or add an ability | [2](#2-abilities) |
| Make a series of attacks | [3](#3-combos) |
| Make burning, a shield, a slow | [4](#4-statuses) |
| Change a character | [5](#5-characters) |
| Assign a button | [6](#6-buttons) |
| Find mistakes | [7](#7-checking) |

## 1. New weapon

Example: a halberd.

1. Menu **UnderWorld > New Weapon...** Name: `Halberd`, Display Name: the name shown in the game, Copy From: `Sword`. Press **Create**. The copy is fully separate, the sword does not change.
2. Change the numbers of the attacks `HalberdSlash1`, `2`, `3` in `Configs/Abilities` ([what the fields mean](#2-abilities)).
3. Replace the model in the prefabs `HalberdHeld` (in the hand) and `HalberdPickup` (on the ground) in `Prefabs/Weapons`.
4. If the range changed, adjust the swing: change **Start Scale** and **End Scale** in `Prefabs/Abilities/HalberdSlash...`.
5. Drag `HalberdPickup` into the `Prototype` scene and run the game: E picks it up, the left mouse button attacks, G drops it.

There is no button to assign: the left mouse button uses the **Attack** of the held weapon.

## 2. Abilities

To change one, select its file in `Configs/Abilities`. To add one, duplicate a similar ability (Ctrl+D) or use **Create > UnderWorld > Ability**.

| Field | What it does |
|---|---|
| Activation | Press: works once per press. Hold: works while the button is held |
| Resource, Cost | what it spends and how much |
| Cooldown | seconds before it can be used again |
| Windup, Active, Recovery | swing, action, return to the stance, in seconds |
| Move Speed | walking speed during the action: 1 is full, 0 stops |
| Targets | who it affects |
| Delivery | how it reaches the target |
| Effects | what it does to the target, can be several |
| Active Visual, End Visual | visual effect at the start and at the end of the action |

**Delivery:** Melee (a hit in front of the character: Range, Angle), Projectile, Self.
**Effects:** Damage, Knockback, Apply Status, Teleport (dash).

- The Melee area is visible in the Scene window while the ability file is selected.
- After pressing **+** in Effects, always choose the type from the list again, otherwise the new row may stay linked to the previous one.
- For a new ability to work for the player, add it to the [character](#5-characters) and assign a [button](#6-buttons).

## 3. Combos

**Create > UnderWorld > Combo**. Each row in Steps is one transition:

- **After:** the attack that has just been made.
- **Request:** the ability the button asks for. For a weapon it is always its first attack.
- **Next:** what to perform instead.
- **Window:** how many seconds there are to press the button.

Add the finished combo to **Combos** of a weapon or **Starting Combos** of a character.

## 4. Statuses

**Create > UnderWorld > Status**, save it in `Configs/Statuses`. The file name must be unique.

- **Duration:** seconds, 0 means "until removed".
- **Shield:** how much damage it absorbs.
- **Tick Interval, Damage Per Tick, Heal Per Tick:** periodic damage or healing.
- **Modifiers:** changes to stats. Multiply 0.5 for Move Speed halves the speed.
- **Tags:** Stunned forbids moving and acting.

A status is applied by the **Apply Status** effect of an ability.

## 5. Characters

The files are in `Configs/Characters`:

- `PlayerCharacter`, `TrainingDummyCharacter`: health, mana, stamina, speed, armor, starting abilities and combos.
- `DefaultMovement`: acceleration, turning, gravity.

Do not add weapon abilities here, the weapon gives them itself.

## 6. Buttons

The prefab `Prefabs/Characters/Player`, component **Player Ability Input**, list **Bindings**: an action and an ability.

- No free action? Add one in `Assets/InputSystem_Actions`, map `Player`, and enter it as `Player/ActionName`.
- **Repeats While Held:** repeat while the button is down.

## 7. Checking

The menu **UnderWorld > Check Configs** checks all settings and lists the mistakes in the Console. Run it before handing over your work.

Changes made to these files while the game runs are saved. Timings, cost and cooldown of weapon abilities take effect after the weapon is picked up again, and those of starting abilities after the game is restarted.

## When you need a programmer

- A new kind of action: an area hit, instant healing, a beam.
- An enemy that fights on its own: there is no AI yet.
- Ability animations and sounds.
