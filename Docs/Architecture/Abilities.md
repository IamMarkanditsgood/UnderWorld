# Архітектура здібностей

Назад до [головного файлу](../../CLAUDE.md). Персонаж описаний окремо: [Character.md](Character.md). Загальні правила коду: [UnityGuide.md](../UnityGuide.md).

Кожна здібність, від удару мечем до вогняної кулі, збирається з двох частин: **доставки** (як вона досягає цілі) та **ефектів** (що робить із ціллю). Гравець і NPC користуються тим самим компонентом `CharacterAbilities`. Різниться лише те, хто його викликає: кнопка, ШІ чи подія гри.

Як міняти цю схему, написано в розділі [Зміни схеми](#зміни-схеми).

## Правила, які не порушуємо

1. Здібність = доставка + ефекти. Меч, лук і магія відрізняються даними та модулями, а не окремими гілками класів.
2. `AbilityDefinition` спільний для всіх і під час гри не змінюється. Перезарядка, мана й тривалість статусів у кожного персонажа свої.
3. Запит іде прямим викликом `TryActivate`, а результат розходиться подіями. Анімація, звук та інтерфейс лише слухають.
4. Стан персонажа тримає `Combatant`. Здібності його змінюють через методи, а не напряму.
5. Здібності не рухають персонажа й не програють анімації самі, а звертаються до його компонентів.
6. Новий спосіб дії означає новий клас-нащадок, а не зміну наявних.

## З чого складається здібність

Шар Gameplay.

```mermaid
classDiagram
    direction TB
    class PlayerAbilityInput {
        кнопка викликає здібність
    }
    class NpcAbilityBrain {
        ШІ обирає здібність і ціль
    }
    class AbilityTrigger {
        подія гри, напр. отримав удар
    }
    class CharacterAbilities {
        +Grant(definition)
        +Revoke(definition)
        +TryActivate(definition, aim) Result
        +Release(definition)
        +Cancel()
        події Started, Hit, Finished, Cancelled
    }
    class AbilitySet {
        <<Core>>
    }
    class AbilityPresenter {
        анімація, звук, VFX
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
        баф, дебаф, щит
    }
    PlayerAbilityInput --> CharacterAbilities : TryActivate
    NpcAbilityBrain --> CharacterAbilities : TryActivate
    AbilityTrigger --> CharacterAbilities : TryActivate
    CharacterAbilities --> AbilitySet
    AbilityPresenter ..> CharacterAbilities : слухає події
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

Суцільна стрілка означає «використовує», пунктирна «слухає події», ромб «складається з», порожній трикутник «є різновидом».

**Заплановано, але ще не написано:** `HitscanDelivery`, `AreaDelivery`, `HealEffect`, `AbilityTrigger`, `NpcAbilityBrain` і режим `Channel`. Першим п'яти здібностям вони не потрібні, додаємо їх разом із першою механікою, що їх використовує.

Доставка також має фільтр цілей: ворог, союзник або сам персонаж. Тому лікування не влучить у ворога, а власна вогняна куля не зачепить союзника, якщо так налаштовано.

Зброя (`WeaponDefinition`) дає свої здібності й комбо, поки персонаж її тримає. Основний удар зброї (`Attack`) викликає `PlayerWeaponInput`, тому нова зброя не потребує нової кнопки. Якщо ту саму здібність дають і персонаж, і зброя, вона зникає лише тоді, коли її забрали обидва. Деталі: [Зброя](../Game/Mechanics.md#зброя-підбір-і-викидання).

## Що зберігає персонаж

Шар Core: чистий C# без сцени, тому правила перевіряються тестами.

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
        події Damaged, Died
    }
    class CombatantBody {
        <<Gameplay>>
        колайдер у сцені
    }
    class Health {
        Current, Max
    }
    class Resources {
        мана, витривалість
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
        активні статуси
    }
    class Status {
        TimeLeft, Stacks, ShieldLeft
    }
    class StatusSpec {
        незмінні правила статусу
        Tags, Modifiers, Shield
    }
    AbilitySet *-- "0..*" Ability
    AbilitySet --> Combatant : перевірити й списати вартість
    CombatantBody --> Combatant
    Combatant *-- Health
    Combatant *-- Resources
    Combatant *-- Stats
    Combatant *-- StatusCollection
    StatusCollection *-- "0..*" Status
    Status --> StatusSpec
    StatusCollection ..> Stats : накладає модифікатори
```

- **Шкода.** `TakeDamage` спершу віднімає броню, потім множить на `DamageTaken`, потім шкоду вбирає щит зі статусу, і лише решта йде у `Health`. Періодична шкода від статусів броню ігнорує.
- **Бафи й дебафи.** Це один клас `Status`. Відрізняються вони числами та тегами: `Stunned` забороняє здібності, `Burning` позначає горіння, а періодичну шкоду й лікування задають числа статусу: `DamagePerTick`, `HealPerTick`, `TickInterval`. Окремого ефекту для цього немає.
- **Блок щитом.** Статус зменшує характеристику `DamageTaken`, тобто множник отриманої шкоди.
- **Цілі без здібностей.** Ящик або двері можуть мати `Combatant` без `CharacterAbilities`, тоді їх можна зламати. Їхні статуси оновлює `CombatantBody`.

## Як проходить активація

```mermaid
sequenceDiagram
    participant I as Кнопка або ШІ
    participant C as CharacterAbilities
    participant S as AbilitySet і Ability
    participant D as ProjectileDelivery
    participant E as Ефекти
    participant T as Combatant цілі
    I->>C: TryActivate
    C->>S: TryActivate
    Note over S: перевіряє перезарядку, ману,<br/>заборони та зайнятість
    S-->>C: Result
    C-->>I: так або причина відмови
    Note over C: подія Started: анімація, звук
    Note over S: замах минув: списати ману,<br/>почати перезарядку
    S-->>C: фаза Active
    C->>D: Execute
    Note over D: куля летить і влучає
    D->>E: Apply
    E->>T: TakeDamage
    E->>T: AddStatus
    D-->>C: подія Hit
    S-->>C: фази минули
    Note over C: подія Finished: персонаж вільний
```

Для ШІ або пастки схема та сама, змінюється лише перший учасник. `AbilityTrigger` дає реактивні здібності, наприклад «отримав удар, увімкнув щит», і викликає `TryActivate` напряму, поза мозком.

### Фази

```mermaid
stateDiagram-v2
    direction LR
    [*] --> Idle
    Idle --> Windup : TryActivate
    Windup --> Active : замах минув
    Active --> Recovery
    Recovery --> Idle : завершено
    Windup --> Idle : перервали, без втрат
```

- **Вартість** перевіряється на старті, а списується на вході в Active. Якщо мани вже не вистачає, здібність скасовується.
- **Перезарядка** іде окремим таймером від початку Active.
- **Hold і Channel** тримають Active, доки кнопку не відпустять: блок щитом, промінь, лікування з підтримкою.
- **Миттєва здібність** має нульові тривалості фаз.
- **Одночасно** персонаж виконує одну здібність із фазами. Миттєві її не переривають. Запит під час іншої дії запам'ятовується на мить (зараз 0,25 секунди) і виконується, щойно персонаж звільниться.
- **На ходу** можна бити, стріляти й чаклувати. `MoveSpeed` здібності: 1 не сповільнює, 0 зупиняє. Діє від замаху до кінця Recovery як тимчасовий модифікатор у `Stats`.
- **Приголомшення і смерть** забороняють нові здібності та скасовують поточну.

## Комбо та серії ударів

Кожен удар серії є звичайною здібністю зі своєю шкодою й анімацією. `ComboDefinition` лише описує переходи.

```mermaid
classDiagram
    direction LR
    class ComboTracker {
        <<Core>>
        +Resolve(request) Ability
        пам'ятає крок і час
    }
    class CharacterAbilities {
        TryActivate спершу питає,
        чи триває комбо
    }
    class ComboDefinition {
        <<ScriptableObject>>
        Steps, один або більше
        After, Request, Next, Window
    }
    CharacterAbilities --> ComboTracker
    CharacterAbilities --> ComboDefinition
```

| Поле кроку | Що означає |
|---|---|
| `After` | після якого удару |
| `Request` | який запит прийшов |
| `Next` | що виконати |
| `Window` | скільки часу на це є |

```mermaid
flowchart LR
    s1["Удар 1"] -->|знову меч| s2["Удар 2"] -->|знову меч| s3["Удар 3"]
    s2 -.->|вогняний шар| f["Вогняний удар<br/>приклад на майбутнє"]
```

Серія одним мечем і комбо з різних здібностей працюють однаково, тому нове комбо додається ассетом, без коду. Вікно відкривається в Recovery попереднього удару, і наступний удар обриває це повернення в стійку. Якщо вікно минуло, серія починається з першого удару. NPC користується тими самими комбо.

## Перші п'ять здібностей

| Здібність | Запуск | Доставка | Ефекти | Особливість |
|---|---|---|---|---|
| Бій мечем | Press | Melee | Шкода | Серія з 3 ударів через `ComboDefinition` |
| Стрільба з лука | Press | Projectile | Шкода | Натягування тятиви є фазою Windup |
| Вогняний шар | Press | Projectile | Шкода + статус «горіння» | Витрачає ману |
| Щит | Hold | Self | Статус «блок» | Діє, доки тримаєш кнопку. Виглядає як напівпрозорий купол навколо персонажа й захищає з усіх боків |
| Прискорення | Press | Self | Телепорт | Миттєве переміщення на коротку відстань |

Телепорт іде в напрямку руху, а якщо персонаж стоїть, то в бік прицілу. Крізь стіни він не проходить: персонаж з'являється в останній вільній точці перед перешкодою. Крізь ворогів проходить.

## Інші приклади за тією ж схемою

| Здібність | Запуск | Доставка | Ефекти |
|---|---|---|---|
| Лікування себе | Press | Self | Лікування |
| Магічний щит | Press | Self | Статус «щит», що вбирає шкоду |
| Баф швидкості | Press | Self | Статус: швидкість більша |
| Отруйна хмара | Press | Area | Статус «отрута» |
| Удар списом | Press | Melee, вузька й довга зона | Шкода |
| Постріл із рушниці | Press | Hitscan | Шкода + відштовхування |

Це ілюстрація можливостей схеми, а не список затверджених здібностей.

## Як додати нову здібність

Покроково для дизайнера: [DesignerGuide.md](../DesignerGuide.md).

1. **З наявних частин:** створити ассет `AbilityDefinition`, обрати доставку й ефекти, виставити числа. Код не потрібен.
2. **З новою поведінкою:** написати один клас-нащадок `AbilityDelivery` або `AbilityEffect`. Решта системи не змінюється.
3. **Дати персонажу:** додати здібність чи комбо у стартові списки його `CharacterDefinition`, видати зброєю або викликати `Grant` під час гри.
4. **Призначити виклик:** кнопку для гравця або умову для ШІ, наприклад «лікуватися, коли здоров'я нижче 30%».

Як здібності звертаються до руху, прицілу й анімації, описано в розділі [Стик зі здібностями](Character.md#стик-зі-здібностями).

## Припущення

- Гра одиночна. Мультиплеєр у схему не закладено.
- Серія меча з 3 ударів, щит на утриманні кнопки та правила телепорту є припущеннями, які Mark може змінити.
- Кнопки прототипу описані в розділі [Керування](../Game/Mechanics.md#керування).
- Інвентар, набої та поведінка ШІ є окремими механіками. Вони під'єднуються через `Grant` і `TryActivate`.
- Доставка й ефекти зберігаються всередині ассета через `SerializeReference`, з невеликим власним меню вибору типу в інспекторі.

## Зміни схеми

- Перед роботою зі здібностями звіряйся з цим файлом. Код і схема мають збігатися.
- Дрібне уточнення (нове поле, назва методу) внось у файл у тому самому pull request, що й код.
- Зміну меж між частинами або розділу «Правила, які не порушуємо» спершу погоджує Mark.
- Кожну погоджену зміну записуй рядком у журнал.

| Дата | Що змінилося | Чому |
|---|---|---|
| 2027-01-01 | Перша версія схеми | Погоджена основа прототипу |
| 2027-01-01 | Правила статусу винесені в `StatusSpec`, додано множник `DamageTaken` | Так зроблено в ядрі бою, блок щитом зменшує отриману шкоду |
| 2027-01-01 | Позначено заплановані частини, додано `KnockbackEffect`, уточнено запам'ятовування натискань і напрямок телепорту | Так зроблено в коді здібностей |
| 2027-01-01 | Удари мечем дає підібраний меч, а не стартовий список персонажа | Mark попросив підбір і викидання меча |
| 2027-01-01 | Кнопка атаки викликає `Attack` зброї в руках, видачі здібностей рахуються | Нова зброя додається без коду й не забирає здібностей персонажа |
