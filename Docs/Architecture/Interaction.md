# Архітектура взаємодії

Назад до [головного файлу](../../CLAUDE.md). Пов'язані схеми: [Character.md](Character.md), [Abilities.md](Abilities.md). Загальні правила коду: [UnityGuide.md](../UnityGuide.md).

**Стан:** пропозиція, чекає на погодження Mark. Коду ще немає.

Двері, скриня, меч на землі та NPC для гравця працюють однаково: підійшов, побачив підказку, натиснув E. Будь-який такий об'єкт має компонент `Interactable`, який складається з **умов** (чи можна) та однієї **дії** (що станеться). Сама система не знає ні про двері, ні про діалоги, тому нові механіки під'єднуються до неї без її зміни.

Це той самий підхід, що й у здібностях: там здібність є доставкою та ефектами, тут взаємодія є умовами та дією.

## Правила, які не порушуємо

1. Об'єкт = `Interactable` + умови + одна дія. Двері, скриня й NPC не є нащадками `Interactable`.
2. Дія є тонким містком. Уся логіка живе у своїй механіці: `Door` відчиняється, навіть якщо про взаємодію не знає.
3. `Interactor` не знає, з чим взаємодіє. Перевірок на кшталт «якщо це двері» в ньому немає.
4. Гравець і NPC користуються тим самим `Interactor`. Різниться лише те, хто обирає ціль: фокус гравця чи ШІ.
5. Запит іде прямим викликом `TryBegin`, а результат розходиться подіями. Підказка, звук і підсвітка лише слухають.
6. Систему персонажа (зброю, інвентар, діалог) дія бере з того, хто взаємодіє, а не через singleton чи пошук у сцені.

## З чого складається

```mermaid
classDiagram
    direction TB
    class InteractionPrompt {
        підказка: E, Відчинити
    }
    class PlayerInteractionInput {
        кнопка E
    }
    class InteractionFocus {
        +Current
        обирає одну ціль поруч
        подія Changed
    }
    class NpcBrain {
        ШІ сам обирає ціль
    }
    class Interactor {
        Reach
        +TryBegin(target) Result
        +Release()
        +Cancel()
        +Tick(deltaTime)
        +IsUserLocked
        події Started, Finished, Cancelled
    }
    class Interactable {
        HoldDuration
        LocksUser
        +CurrentUser
        +Check(context) Result
        події Started, Finished
    }
    class InteractionContext {
        User, Target
        +TryGetUserPart(out part) bool
    }
    class InteractionCondition {
        <<abstract>>
        +Reason
        +IsMet(context) bool
    }
    class InteractionAction {
        <<abstract>>
        +Prompt
        +IsRunning
        +CanBegin(context) bool
        +Begin(context)
        +Cancel()
    }
    InteractionPrompt ..> InteractionFocus
    PlayerInteractionInput --> InteractionFocus : яка ціль
    InteractionPrompt ..> Interactor
    PlayerInteractionInput --> Interactor : TryBegin
    NpcBrain --> Interactor : TryBegin
    InteractionFocus --> Interactable : шукає поруч
    Interactor --> Interactable
    Interactor ..> InteractionContext : створює
    Interactable *-- "0..*" InteractionCondition
    Interactable *-- "1" InteractionAction
```

Суцільна стрілка означає «використовує», пунктирна «слухає події або створює», ромб «складається з», порожній трикутник «є різновидом».

| Частина | Де стоїть | За що відповідає |
|---|---|---|
| `Interactor` | на персонажі | Перевіряє досяжність, веде утримання кнопки й тривалу взаємодію |
| `InteractionFocus`, `PlayerInteractionInput` | на гравці | Обирають ціль і читають кнопку. Це частини `PlayerBrain` |
| `Interactable` | на об'єкті | Умови, дія та те, хто зараз користується об'єктом |
| `InteractionPrompt` | інтерфейс | Показує підказку, причину відмови та смужку утримання |

Відмова буває двох видів. Якщо `CanBegin` каже «ні», наприклад скриня вже порожня, об'єкт просто не пропонується. Якщо не виконана умова, гравець бачить причину: «Потрібен ключ».

## Як під'єднуються механіки

```mermaid
classDiagram
    direction LR
    class InteractionAction {
        <<abstract>>
    }
    class ToggleDoorAction {
        Відчинити, Зачинити
    }
    class OpenChestAction {
        Відкрити
    }
    class PickUpWeaponAction {
        Підібрати
    }
    class OpenContainerAction {
        триває, доки відкрите вікно
    }
    class StartDialogueAction {
        триває, доки йде розмова
    }
    class Door {
        +Open() Close()
        події Opened, Closed
    }
    class Chest {
        +Open()
        вміст
    }
    class CharacterEquipment {
        <<вже є>>
    }
    class CharacterInventory {
        <<майбутнє>>
    }
    class CharacterDialogue {
        <<майбутнє>>
    }
    InteractionAction <|-- ToggleDoorAction
    InteractionAction <|-- OpenChestAction
    InteractionAction <|-- PickUpWeaponAction
    InteractionAction <|-- OpenContainerAction
    InteractionAction <|-- StartDialogueAction
    ToggleDoorAction --> Door
    OpenChestAction --> Chest
    PickUpWeaponAction --> CharacterEquipment : зброя того, хто взяв
    OpenContainerAction --> CharacterInventory : інвентар того, хто відкрив
    StartDialogueAction --> CharacterDialogue : розмова того, хто почав
```

Об'єкт у світі (`Door`, `Chest`) дія отримує посиланням в інспекторі. Систему персонажа вона бере через `TryGetUserPart`. Якщо в персонажа немає, наприклад, інвентаря, дія йому не пропонується.

Вікна інвентаря й діалогу слухають `CharacterInventory` та `CharacterDialogue` гравця. Тому ігровий код не залежить від інтерфейсу, і його можна замінити.

| Об'єкт | Дія | Умови | Утримання | `LocksUser` |
|---|---|---|---|---|
| Двері | `ToggleDoorAction` | | 0 | ні |
| Двері під замком | `ToggleDoorAction` | `HasItemCondition`: ключ | 0 | ні |
| Важіль, що відчиняє ворота | `ToggleDoorAction` з посиланням на ворота | | 0 | ні |
| Скриня, з якої випадають речі | `OpenChestAction` | | 1 с | ні |
| Скриня з вікном інвентаря | `OpenContainerAction` | | 0 | ні, закривається, якщо відійти |
| Меч на землі | `PickUpWeaponAction` | | 0 | ні |
| NPC для розмови | `StartDialogueAction` | за потреби, стан квесту | 0 | так |

Важіль показує користь правила 2: для нього не потрібно жодного нового класу.

## Як проходить взаємодія

```mermaid
sequenceDiagram
    participant P as Гравець
    participant F as InteractionFocus
    participant R as Interactor
    participant O as Interactable
    participant A as InteractionAction
    participant M as Механіка, напр. Door
    F->>O: Check, чи показувати
    Note over F: подія Changed: підказка «E, Відчинити»
    P->>R: TryBegin(ціль)
    R->>O: Check: досяжність, умови, зайнятість
    O-->>R: Result
    R-->>P: так або причина відмови
    opt HoldDuration більший за 0
        Note over R: чекає, доки кнопку тримають
    end
    R->>A: Begin(context)
    A->>M: Open
    Note over R: подія Started
    loop доки IsRunning
        Note over R: вікно або діалог відкриті
    end
    Note over R: подія Finished: персонаж вільний
```

Для ШІ схема та сама, тільки без фокуса: `NpcBrain` одразу викликає `TryBegin` для своєї цілі.

### Стани `Interactor`

```mermaid
stateDiagram-v2
    direction LR
    [*] --> Idle
    Idle --> Holding : TryBegin, треба тримати
    Idle --> Running : TryBegin, тривала дія
    Idle --> Idle : TryBegin, миттєва дія
    Holding --> Running : дотримав, тривала дія
    Holding --> Idle : дотримав миттєву або відпустив
    Running --> Idle : завершено або скасовано
```

- **Одна взаємодія за раз.** Персонаж має одну взаємодію, а тривалий об'єкт одного користувача (`CurrentUser`).
- **Скасовують** приголомшення, смерть, вихід із досяжності та зникнення об'єкта. До `Begin` нічого не втрачається.
- **Після утримання** умови перевіряються ще раз: за цей час скриню міг відкрити хтось інший.
- **`LocksUser`** зупиняє персонажа на час тривалої дії: `Character` не передає ходьбу, а мозок не викликає здібностей. Без нього можна йти, і взаємодія закінчиться, щойно персонаж відійде.
- **NPC під час розмови** стоїть і дивиться на співрозмовника: його мозок бачить `CurrentUser` на власному `Interactable`.

### Як гравець обирає ціль

1. Беруться об'єкти, до яких дістає `Interactor` (`Reach`, 2 м до найближчої точки об'єкта) і які не закриті стіною.
2. З них обирається найближчий до курсора. Якщо поруч лише один об'єкт, курсор на нього наводити не треба.
3. Підказка й кнопка завжди стосуються одного й того самого об'єкта.

## Стик із персонажем

`Interactor` є окремим компонентом персонажа, як `CharacterEquipment`. У кадрі його викликає `Character`: статуси, мозок, **взаємодія**, здібності, рух.

Підбір меча вже працює, тому переноситься на цю систему без зміни для гравця:

| Зараз | Стане |
|---|---|
| `CharacterEquipment` сам шукає найближчий меч | Шукає `InteractionFocus`, а `CharacterEquipment` лише бере вказаний: `TryPickUp(pickup)` |
| `PlayerWeaponInput` читає E та G | E читає `PlayerInteractionInput`, у `PlayerWeaponInput` лишається G |
| Дія вводу `PickUp` на E | Одна дія `Interact` на E для всього. Вона вже є в шаблоні, але з неї треба прибрати вбудований `Hold`: час утримання задає сам об'єкт |
| Радіус підбору в `CharacterEquipment` | `Reach` в `Interactor` |

Викидання на G взаємодією не є: цілі у світі немає. Якщо в руках уже є зброя, стара, як і зараз, лишається на землі.

## Як додати нове

**Готовий тип об'єкта, без коду:**

1. Поставити готовий префаб, наприклад дверей, або додати `Interactable` на свою модель із колайдером.
2. Обрати дію зі списку в інспекторі й вказати посилання, наприклад на `Door`.
3. За потреби додати умови зі списку, час утримання та змінити текст підказки.

**Нова механіка, з кодом:**

1. Написати саму механіку, яка нічого не знає про взаємодію, наприклад `Campfire` з методом `Light()`.
2. Написати один клас-нащадок `InteractionAction`, який її викликає. Він сам з'явиться у списку дій.
3. Решта системи не змінюється. Нова перевірка так само є одним нащадком `InteractionCondition`.

Приблизний розмір дії:

```csharp
[Serializable]
public sealed class ToggleDoorAction : InteractionAction
{
    [SerializeField] private Door _door;
    [SerializeField] private string _openPrompt = "Відчинити";
    [SerializeField] private string _closePrompt = "Зачинити";

    public override string Prompt => _door.IsOpen ? _closePrompt : _openPrompt;

    public override void Begin(InteractionContext context) => _door.Toggle();
}
```

Незаповнена дія або посилання дають зрозумілу помилку з назвою об'єкта одразу після запуску сцени.

## Порядок розробки

Кожен крок має окрему гілку й pull request за правилами з [GitWorkflow.md](../GitWorkflow.md). Перед початком у `dev` має бути підбір меча.

1. **Основа і двері:** `Interactor`, `Interactable`, фокус, підказка, двері та важіль у сцені прототипу.
2. **Меч:** перенести підбір на нову систему.
3. **Скриня:** відкривається й викидає вміст на землю. Інвентар для цього не потрібен.
4. **Інвентар і діалоги:** окремі механіки зі своїми схемами. Тут до них додаються лише `OpenContainerAction`, `HasItemCondition` і `StartDialogueAction`.

## Припущення

Mark може змінити будь-яке з них.

- Кнопка взаємодії E, одна для всього. В об'єкта одна дія за раз, меню з кількох варіантів немає.
- Ціль обирається за курсором серед тих, що поруч. Зараз меч береться найближчий до персонажа.
- Гра не ставиться на паузу під час скрині чи розмови. Отримана шкода взаємодію не перериває.
- Перша скриня викидає речі на землю, бо інвентаря ще немає.
- Ключ лише перевіряється, а не витрачається.
- Підказка спершу є простим текстом над об'єктом. Вибір між uGUI та UI Toolkit ще відкритий.
- Збереження стану дверей і скринь з'явиться разом із системою збережень.

## Технічні рішення

- Дія та умови зберігаються в `Interactable` через `SerializeReference`, з тим самим меню вибору типу, що й у здібностях. `AbilityPartDrawer` для цього треба зробити спільним. Кожен об'єкт має власну копію дії, тому вона може зберігати стан, на відміну від ефектів здібностей.
- Об'єкти взаємодії шукаються на окремому шарі фізики, колайдер може бути тригером.
- `InteractionContext` знає лише об'єкт того, хто взаємодіє, а не клас `Character`. Нова система персонажа не змінює контекст.
- Код лежить у `Scripts/Gameplay/Interaction`. Конкретна дія лежить поруч зі своєю механікою, наприклад `PickUpWeaponAction` у `Gameplay/Weapons`.
- Автоматичні речі, як-от пастка на підлозі чи двері, що відчиняються самі, викликають механіку напряму (`Door.Open`) і цієї системи не потребують.

## Зміни схеми

- Перед роботою із взаємодією звіряйся з цим файлом. Код і схема мають збігатися.
- Дрібне уточнення внось у файл у тому самому pull request, що й код.
- Зміну меж між частинами або розділу «Правила, які не порушуємо» спершу погоджує Mark.
- Кожну погоджену зміну записуй рядком у журнал.

| Дата | Що змінилося | Чому |
|---|---|---|
| 2027-01-01 | Перша версія схеми, на погодженні | Mark попросив модульну основу для дверей, скринь, інвентаря та діалогів |
