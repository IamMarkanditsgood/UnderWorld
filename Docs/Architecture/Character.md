# Архітектура персонажа

Назад до [головного файлу](../../CLAUDE.md). Здібності описані окремо: [Abilities.md](Abilities.md). Загальні правила коду: [UnityGuide.md](../UnityGuide.md).

Гравець і NPC є тим самим персонажем `Character` з однакових частин: стан, здібності, рух і вигляд. Різниться лише **мозок**, тобто хто вирішує, що робити: кнопки гравця чи ШІ.

Як міняти цю схему, написано в розділі [Зміни схеми](#зміни-схеми).

## Правила, які не порушуємо

1. `Character` лише з'єднує частини й передає команди. Правил бою, руху чи анімації в ньому немає.
2. Позицію персонажа змінює тільки `CharacterMotor`: ходьба, телепорт і відштовхування йдуть через нього.
3. Анімаціями керує тільки `CharacterAnimator`.
4. Мозок не рухає персонажа сам, а дає команди: «іди туди», «дивись сюди», «застосуй здібність».
5. Порядок роботи частин у кадрі задає `Character`, а не черга скриптів Unity.
6. Нова можливість персонажа є окремим компонентом, а не новим кодом у `Character`.

## З чого складається персонаж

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
        колайдер у сцені
        приймає влучання
    }
    class CharacterSockets {
        точки на моделі
        рука, зброя, тіло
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
        звук та ефекти здібностей
    }
    class CharacterAnimator {
        єдиний керує анімаціями
    }
    ICharacterBrain --> Character : команди
    Character *-- CombatantBody
    Character *-- CharacterSockets
    Character *-- CharacterAbilities
    Character *-- Combatant
    Character *-- CharacterMotor
    ICharacterMover <|.. CharacterMotor
    CharacterAbilities --> Combatant
    AbilityPresenter ..> CharacterAbilities : слухає події
    AbilityPresenter --> CharacterAnimator : анімація здібності
    CharacterAnimator ..> CharacterMotor : читає швидкість
```

Суцільна стрілка означає «використовує», пунктирна «слухає, читає або реалізує», ромб «складається з».

Зброю в руках тримає `CharacterEquipment`: ставить модель у `CharacterSockets` і дає здібності через `Grant`.

The character interacts with doors, levers and other objects through `Interactor`: [Interaction.md](Interaction.md).

Майбутня частина, якої зараз не робимо: броня.

## Хто керує персонажем

```mermaid
classDiagram
    direction TB
    class ICharacterBrain {
        <<interface>>
        +Think(character, deltaTime)
    }
    class PlayerBrain {
        перетворює натискання на команди
    }
    class NpcBrain {
        спокій, погоня, атака, втеча
    }
    class PlayerInputReader {
        читає Input System
    }
    class PlayerCamera {
        напрямок руху у світі
        точка під курсором
    }
    class PlayerAbilityInput {
        кнопка до здібності
    }
    class PlayerInteractionInput {
        button to a nearby object
    }
    class NpcPerception {
        кого бачить, найближча ціль
    }
    class NpcNavigation {
        шлях в обхід перешкод
    }
    class NpcAbilityBrain {
        обирає здібність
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

- **Камера** дивиться зверху під кутом, як у Diablo чи Path of Exile. Від неї залежить лише `PlayerCamera`: вона переводить WASD у напрямок у світі й дає точку прицілу під курсором. Напрямки WASD рахуються відносно екрана, камера не обертається. Точка прицілу лежить на висоті руки персонажа, тому снаряди летять горизонтально.
- **Керування гравця:** WASD лише переміщує тіло, миша визначає напрямок погляду, приціл і деякі здібності. Тому персонаж може йти спиною чи боком.
- **Шлях NPC** рахує стандартна навігація Unity, але йде він через той самий `CharacterMotor`. Тому сповільнення, приголомшення й телепорт діють на NPC без окремого коду.
- Новий тип керування, наприклад катсцена чи приручений звір, означає новий мозок без змін у персонажі.

## Один кадр

```mermaid
sequenceDiagram
    participant B as Мозок
    participant C as Character
    participant S as Combatant
    participant A as CharacterAbilities
    participant M as CharacterMotor
    participant V as CharacterAnimator
    C->>S: 1. Tick, статуси
    C->>B: 2. Think
    B->>C: 3. Move, LookAt
    opt персонаж застосовує здібність
        B->>A: 4. TryActivate(здібність, приціл)
    end
    C->>A: 5. Tick, фази здібності
    opt здібність переміщує
        A-->>M: 6. TryTeleport
    end
    C->>S: 7. Stats.Get(MoveSpeed)
    C->>M: 8. Tick, один крок руху з цією швидкістю
    V-->>M: 9. читає Velocity
```

Статуси оновлюються першими, тому приголомшення діє вже в цьому кадрі.

## Стани

Три незалежні шари працюють одночасно, замість однієї великої машини станів. Тому бити, стріляти й чаклувати можна на ходу, а нова здібність не потребує стану на зразок «біжить і б'є мечем».

```mermaid
stateDiagram-v2
    state "Життя" as Life {
        state "Активний" as Alive
        state "Приголомшений" as Stun
        state "Мертвий" as Dead
        [*] --> Alive
        Alive --> Stun : є тег Stunned
        Stun --> Alive : тег знято
        Alive --> Dead : Died
        Stun --> Dead : Died
    }
    state "Рух" as Movement {
        state "Стоїть" as Stand
        state "Рухається" as Walk
        state "У повітрі" as Air
        [*] --> Stand
        Stand --> Walk
        Walk --> Stand
        Walk --> Air
        Air --> Walk
        Stand --> Air
        Air --> Stand
    }
    state "Дія" as Action {
        state "Вільний" as Free
        state "Виконує здібність" as Busy
        [*] --> Free
        Free --> Busy : TryActivate
        Busy --> Free : завершено або скасовано
    }
```

- **Життя** не зберігається окремо: `Stunned` є тегом у `Combatant`, а смерть приходить подією `Died`.
- **Приголомшення і смерть** обривають здібність і зупиняють ходьбу. Падіння при цьому триває.
- **Після смерті** персонаж скасовує здібність, зупиняє рух, вимикає мозок і повідомляє подією `Died`. Що далі, вирішує гра: лут, зникнення чи відродження.
- **На ходу** анімація дії грає на верхній частині тіла, а ноги продовжують іти.

## Як створюється персонаж

```mermaid
flowchart TB
    spawn["Bootstrap або точка появи"] -->|"Create(definition, position)"| factory["CharacterFactory"]
    factory -->|читає| definition["CharacterDefinition, ScriptableObject<br/>DisplayName, Prefab, Combat<br/>StartingAbilities, StartingCombos"]
    definition -->|посилання| base["Character.prefab<br/>спільні частини"]
    factory -->|результат| instance["Character у сцені<br/>власне здоров'я, статуси, перезарядка"]
    base --> player["Player.prefab<br/>+ PlayerBrain"]
    base --> npc["Npc.prefab<br/>+ NpcBrain"]
```

`CharacterFactory` створює об'єкт із префаба, створює `Combatant` із базових чисел, викликає `Initialize` частин і видає здібності через `Grant`.

Команда, здоров'я, мана, швидкість і броня лежать у `CharacterDefinition.Combat` (клас `CombatantSettings`). Відчуття руху (розгін, поворот, гравітація, згасання поштовху) лежить в окремому ассеті `MovementConfig`. Вигляд і склад частин у префабі. Ассети спільні для однакових персонажів і під час гри не змінюються.

Персонаж без мозку теж припустимий: він просто стоїть, як тренувальний манекен.

## Стик зі здібностями

| Що | Хто робить | Як |
|---|---|---|
| Швидкість | `Character` | Щокадру читає `MoveSpeed` зі `Stats` і передає в `CharacterMotor`. Бафи, дебафи та сповільнення від здібності вже враховані там |
| Прискорення (телепорт) | `TeleportEffect` | Викликає `TryTeleport`. Рух знаходить останню вільну точку перед стіною, крізь ворогів проходить, але не зупиняється всередині них |
| Відштовхування | Ефект здібності | Викликає `AddImpulse`. Імпульс гасне сам, стіни його зупиняють |
| Приціл | Мозок | Передає точку у світі. Снаряд летить із руки в цю точку |
| Поворот | `Character` | Завжди дивиться на приціл, який задає мозок: у гравця це точка під мишкою. Напрямок руху на поворот не впливає. Приголомшений і мертвий не повертаються |
| Приголомшення | `Character` | Не передає команди руху, доки є тег `Stunned`. Здібності блокує сама система здібностей |
| Зброя | `CharacterEquipment` | Ставить модель у `CharacterSockets` і дає здібності через `Grant` |

Здібності знають про рух лише через вузький інтерфейс `ICharacterMover`. Ящик чи двері його не мають, тому ефекти їх не рухають.

## Як додати нове

1. **Новий ворог із наявних частин:** створити `CharacterDefinition`, виставити числа та здібності, зробити варіант префаба з моделлю. Код не потрібен.
2. **Нова поведінка ШІ:** додати стан у `NpcBrain` або написати новий мозок.
3. **Нова можливість персонажа,** наприклад підбирати предмети: окремий компонент на префабі.
4. **Нова характеристика:** додати її в `Stats`, тоді бафи й дебафи працюють із нею одразу.

## Порядок розробки

Кожен крок має окрему гілку й pull request за правилами з [GitWorkflow.md](../GitWorkflow.md).

1. **Стан:** `Combatant`, `Health`, `Stats`, статуси й тести до них.
2. **Персонаж гравця:** рух, камера, `PlayerBrain`, створення з `CharacterDefinition`.
3. **Здібності:** п'ять перших, на манекені.
4. **NPC:** `NpcBrain`, який помічає гравця, йде до нього та б'є тими самими здібностями.

Перша версія збирається з простих геометричних фігур, без моделей і текстур.

## Припущення

- Рух на `CharacterController`. Сили на нього не діють, тому відштовхування рахуємо самі.
- Навігація NPC через `NavMeshAgent`, який лише рахує шлях, а позицію змінює `CharacterMotor`.
- Базовий рух має ходьбу, біг, поворот і падіння. Стрибок і присідання: не визначено.
- `CharacterAnimator` заплановано, він з'явиться разом із моделями.
- Анімації не рухають персонажа (root motion вимкнено).
- Інвентар, спорядження, взаємодія з предметами, діалоги та збереження є окремими механіками.

## Зміни схеми

- Перед роботою з персонажем звіряйся з цим файлом. Код і схема мають збігатися.
- Дрібне уточнення (нове поле, назва методу) внось у файл у тому самому pull request, що й код.
- Зміну меж між частинами або розділу «Правила, які не порушуємо» спершу погоджує Mark.
- Кожну погоджену зміну записуй рядком у журнал.

| Дата | Що змінилося | Чому |
|---|---|---|
| 2027-01-01 | Перша версія схеми | Погоджена основа прототипу |
| 2027-01-01 | Камера зверху під кутом, приціл під курсором, рух на WASD | Рішення Mark |
| 2027-01-01 | `TryTeleport` і `AddImpulse` винесені в `ICharacterMover` | Здібності не залежать від конкретного класу руху |
| 2027-01-01 | `BaseStats` став `Combat` типу `CombatantSettings`, додано `MovementConfig`, швидкість у рух передає `Character` | Так зроблено в коді персонажа |
| 2027-01-01 | Added `Interactor` and `PlayerInteractionInput` | Interaction with doors and levers |
