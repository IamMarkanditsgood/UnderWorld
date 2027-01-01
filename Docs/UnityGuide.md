# Робота з Unity: архітектура та код

Правила для Unity 6000.3. Назад до [головного файлу](../CLAUDE.md). Позначка «рішення проєкту» означає наш вибір, а не вимогу Unity. Його можна змінити, оновивши цей файл.

## 1. Головний принцип

Спершу найпростіше рішення, яке легко прочитати й перевірити. SOLID і патерни допомагають, коли код реально змінюється або повторюється. Unity прямо радить не вставляти їх заради них самих [1]. Дублювання у двох місцях краще за невдалу спільну абстракцію [3].

## 2. ООП

- **Інкапсуляція.** Стан змінює лише його власник через методи: `health.TakeDamage(10)`, а не `health.Current -= 10`. Поля приватні, для інспектора `[SerializeField] private`.
- **Абстракція.** Назовні видно, що об'єкт робить, а не як.
- **Успадкування.** Лише для справжнього «є різновидом», бажано один рівень. Класи `sealed`, якщо успадкування не задумане.
- **Поліморфізм.** Замість `switch` за типом ворога чи зброї, коли варіантів справді кілька і вони ростуть.
- **Композиція.** Основний спосіб збирати об'єкти: гравець складається з руху, здоров'я та атаки як окремих компонентів, а не з ланцюжка `Entity → Character → Player` [5].

## 3. SOLID у Unity

| Принцип | Правило тут | Ознака порушення |
|---|---|---|
| **S**: одна відповідальність | Ввід, рух, здоров'я, звук та UI в різних класах | Клас описується через «і», `PlayerController` росте без кінця |
| **O**: відкритість до розширення | Нова зброя означає новий клас або конфіг, а не правку старих | Кожен новий предмет додає `case` у той самий `switch` |
| **L**: підстановка | Нащадок виконує все, що обіцяє базовий тип | `NotImplementedException` або порожній `override` |
| **I**: вузькі інтерфейси | `IDamageable`, `IInteractable` окремо | Клас реалізує методи, які йому не потрібні |
| **D**: інверсія залежностей | Правила гри не знають про сцену, диск чи мережу, а працюють через інтерфейс | Ігровий клас сам створює збереження або шукає об'єкти у сцені |

Інтерфейс додаємо, коли є друга реалізація, потрібна підміна в тесті або межа між шарами. Інтерфейс для кожного класу не потрібен.

## 4. Шари

Рішення проєкту. Залежності йдуть лише вниз:

| Шар | Що містить | Знає про |
|---|---|---|
| Bootstrap | Створення об'єктів і передача залежностей | усі шари |
| UI | Екрани та HUD, лише показ і ввід користувача | Gameplay, Core |
| Gameplay | `MonoBehaviour`, фізика, анімація, ввід, конфіги | Core |
| Core | Правила гри на чистому C#, без сцени | нічого |

Core тестується без запуску гри. Дуже просту поведінку, наприклад обертання монетки, достатньо написати одним `MonoBehaviour`.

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

Готові схеми систем: [персонаж](Architecture/Character.md), [здібності](Architecture/Abilities.md), [взаємодія](Architecture/Interaction.md) (на погодженні). Нову велику систему описуємо в `Docs/Architecture` до початку коду.

## 5. Залежності

Обирай перший варіант, що підходить:

1. **Параметр методу**, якщо об'єкт потрібен один раз.
2. **Конструктор** для звичайних C#-класів.
3. **`[SerializeField]`** для компонентів того самого префаба чи сцени.
4. **`Initialize(...)`** для `MonoBehaviour`, якому потрібен C#-об'єкт. Викликає той, хто його створив, або Bootstrap.

Залежності збираються в одному місці, у Bootstrap сцени (Composition Root). DI-фреймворк (VContainer, Reflex) поки не підключаємо: до нього варто повернутися, коли ручне з'єднання стане незручним. Це рішення проєкту.

- Не використовуй `GameObject.Find`, `Find...ByType` і `SendMessage` в ігровому коді.
- `GetComponent` для власного об'єкта викликай в `Awake` і зберігай результат.
- `Awake` налаштовує себе, `Start` звертається до інших. Порядок `Awake` між об'єктами не вважай гарантованим.
- На передані через `Initialize` події підписуйся в самому `Initialize`, а відписуйся в `OnDestroy`: `OnEnable` може спрацювати раніше.

## 6. Singleton

За замовчуванням не використовуємо. Він поєднує дві різні речі, єдиний екземпляр і глобальний доступ, а разом із ними дає приховані залежності, зайву зв'язність і складні тести [4]. Крім того, він заважає, коли гравців стає двоє [6].

Спершу перевір:

- Чи потрібен цей «Manager» узагалі? Часто логіка належить самому об'єкту.
- Потрібен один екземпляр? Створи один у Bootstrap і передай його.
- Немає стану? Достатньо статичного класу з чистими функціями.

Singleton дозволений, лише якщо виконано все:

- це технічний сервіс рівня застосунку, а не гравець, рахунок, інвентар чи рівень;
- другий екземпляр не матиме сенсу навіть у мультиплеєрі;
- явна передача тут справді незручна, і причина записана в розділі 14;
- дублікат знищується, а статичний стан скидається (розділ 9).

Service Locator має ту саму проблему прихованих залежностей, тому діють ті самі умови.

## 7. Патерни: коли який

| Проблема | Патерн |
|---|---|
| Дія має сповістити кількох слухачів (UI, звук, ефекти) | Observer: звичайна подія C# |
| Те саме, але між сценами або з налаштуванням в інспекторі | Канал подій на `ScriptableObject` |
| Поведінка залежить від стану (спокій, погоня, атака) | State |
| Змінні алгоритми (типи руху, прицілювання) | Strategy |
| Часте створення та знищення (кулі, ефекти) | Object Pool: готовий `UnityEngine.Pool.ObjectPool<T>` |
| Створення різних варіантів одного типу | Factory |
| Скасування, повтор, черга дій | Command |
| Відокремити UI від правил гри | MVP, а для UI Toolkit також MVVM |
| Багато об'єктів зі спільними даними | Flyweight: спільний `ScriptableObject` |
| Дороге обчислення, що рідко змінюється | Dirty Flag |

Канали подій не для всього: якщо відправник і слухач поруч, прямий виклик зрозуміліший. Кожна підписка має парну відписку: `OnEnable` і `OnDisable`, або `Initialize` і `OnDestroy`.

## 8. Дані

- Баланс, характеристики й описи предметів зберігаються в `ScriptableObject` з доступом лише на читання.
- **Не змінюй `ScriptableObject` під час гри.** Один ассет спільний для всіх, а в редакторі зміни лишаються після виходу з Play Mode [8]. Поточне здоров'я живе в `Health`, максимум у `HealthConfig`.
- Збереження гри: окремі прості класи з номером версії, запис через інтерфейс. `ScriptableObject` не є системою збережень.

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

## 9. Особливості Unity

- **Перевірка на null.** Для об'єктів Unity пиши `if (obj == null)`. Не застосовуй до них `?.`, `??` та `ReferenceEquals`: вони не бачать, що об'єкт знищено.
- **Update.** Не тримай порожніх `Update`. Фізика у `FixedUpdate`, камера у `LateUpdate`. Те, що змінюється рідко, роби через події.
- **Фізика.** Тіла рухай через `Rigidbody`, а не `transform`. У Unity 6 властивість називається `linearVelocity`.
- **Пам'ять.** У коді, що працює щокадру: без LINQ, склеювання рядків і нових колекцій. Використовуй варіанти `NonAlloc` або готові списки.
- **Оптимізація.** Спершу Profiler, потім зміни. Правила вище не потребують вимірів, складніші оптимізації потребують.
- **Асинхронність.** Для очікування в грі бери `Awaitable`. Один екземпляр можна чекати лише раз, бо вони беруться з пулу [9]. Передавай `destroyCancellationToken` і обробляй `OperationCanceledException`. `async void` лише для методів Unity та обробників подій. Ніколи не блокуй головний потік через `Task.Result` чи `Task.Wait`.
- **Потоки.** Більшість API Unity працює лише в головному потоці.
- **Статичні поля.** За замовчуванням Unity очищує їх на вході в Play Mode. Якщо це вимкнути заради швидкості, вони зберігаються між запусками [10]. Тому змінний статичний стан скидай явно:

```csharp
[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
private static void ResetStatics() => s_instance = null;
```

- **Ввід.** Лише Input System. Читання вводу окремо від руху: рух отримує напрямок, а не клавішу.
- **UI.** uGUI чи UI Toolkit ще не обрано (розділ 14). Не змішуй їх без причини.
- **Помилки.** Відсутнє посилання в інспекторі має одразу дати зрозумілу помилку, а не тихо пропускатися. Порожній `catch` заборонений.

## 10. Структура проєкту

Рішення проєкту. Папку створюй разом із першим файлом у ній.

```text
Assets/
  _Project/
    Scripts/
      Core/        UnderWorld.Core.asmdef (No Engine References)
      Gameplay/    UnderWorld.Gameplay.asmdef
      UI/          UnderWorld.UI.asmdef
      Bootstrap/   UnderWorld.Bootstrap.asmdef
      Editor/      UnderWorld.Editor.asmdef (лише платформа Editor)
    Tests/
      EditMode/
      PlayMode/
    Configs/  Prefabs/  Scenes/  Art/  Audio/
  Settings/        налаштування URP із шаблону
```

- Усередині шару групуй за функцією: `Gameplay/Combat`, `Gameplay/Movement`, а не `Interfaces`, `Enums`.
- Сторонні ассети тримай поза `_Project` і не редагуй їхній код.
- Без пробілів в іменах файлів і папок.

## 11. Стиль коду

Рішення проєкту на основі посібника Unity [7]. Відмінність: для приватних полів беремо `_`, а не `m_`, обидва варіанти припустимі.

| Елемент | Вигляд |
|---|---|
| Класи, методи, властивості, константи, enum | `PascalCase` |
| Приватні поля | `_camelCase` |
| Приватні статичні змінні поля | `s_camelCase` |
| Параметри, локальні змінні | `camelCase` |
| Інтерфейси | `IDamageable` |
| Булеві | `isGrounded`, `HasKey`, `CanAttack` |
| Події | `DoorOpened` (після), `DoorOpening` (до) |
| Асинхронні методи | суфікс `Async` |

- Простір імен відповідає шару й функції: `UnderWorld.Gameplay.Combat`.
- Unity 6.3 підтримує C# 9, тому `namespace X;` без дужок не скомпілюється.
- Один основний тип на файл, ім'я файлу збігається з типом.
- Модифікатори доступу пиши явно. Замість «магічних» чисел константа або конфіг.
- Коментар пояснює причину, а не переказує код.
- Перейменовуєш серіалізоване поле: додай `[FormerlySerializedAs("oldName")]`, інакше значення в префабах зникнуть.

## 12. Сцени, префаби, Git

Гілки, коміти та pull request описані в [GitWorkflow.md](GitWorkflow.md).

- Повторюваний об'єкт робимо префабом і правимо в ньому, а не в сцені.
- Переміщуй і перейменовуй ассети в редакторі. Поза ним переносити треба разом з `.meta`, інакше посилання зламаються.
- Скрипт, створений поза редактором, отримає `.meta` після відкриття Unity. Її потрібно закомітити.
- YAML сцен і префабів вручну правимо лише точково, з перевіркою в редакторі.
- `Library`, `Temp`, `Logs` та `UserSettings` не комітимо.
- Новий пакет додаємо, коли він закриває наявну потребу. `manifest.json` і `packages-lock.json` комітимо разом.

## 13. Перевірка

Правила з Core покриваємо EditMode-тестами: звичайний випадок, межі, помилкові дані. PlayMode-тести потрібні там, де важлива взаємодія з Unity. Виправлення помилки, за можливості, починаємо з тесту, що її відтворює.

Запуск без інтерфейсу, коли редактор встановлений, а проєкт у ньому закритий. Не додавай `-quit`: під час тестів він не підтримується.

```bash
<шлях-до-Unity> -batchmode -projectPath . -runTests -testPlatform EditMode -testResults Logs/editmode.xml -logFile Logs/tests.log
```

Перед завершенням задачі:

- [ ] Код компілюється, у консолі немає нових помилок і попереджень.
- [ ] Тести проходять.
- [ ] Поведінку перевірено в Play Mode.
- [ ] Кожна відповідальність має своє місце, залежності явні.
- [ ] Підписки мають відписки, асинхронні дії скасовуються.
- [ ] Щокадровий код не виділяє пам'ять.
- [ ] Числа балансу винесені в конфіг.
- [ ] `.meta` додані, зайвих файлів у коміті немає.
- [ ] Документи гри та схеми з `Docs/Architecture` відповідають зробленому.

Що не вдалося перевірити, називаємо прямо.

## 14. Рішення

| Питання | Стан |
|---|---|
| Залежності | Вручну через Bootstrap, без DI-фреймворку |
| Singleton | Винятків немає |
| UI: uGUI чи UI Toolkit | Відкрите, вирішити перед першим екраном |
| Мультиплеєр | Ні, гра одиночна |

## Джерела

1. Unity: [патерни та SOLID, загальні поради](https://unity.com/blog/games/level-up-your-code-with-game-programming-patterns)
2. Unity: [SOLID та 11 патернів](https://unity.com/blog/game-programming-patterns-update-ebook), основа розділів 3 і 7
3. Microsoft: [архітектурні принципи](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/architectural-principles)
4. Game Programming Patterns: [Singleton](https://gameprogrammingpatterns.com/singleton.html)
5. Game Programming Patterns: [Component](https://gameprogrammingpatterns.com/component.html)
6. [Альтернативи Singleton в Unity](https://medium.com/@swiftroll3d/singleton-alternatives-in-unity-c-05d608ed7fa2)
7. Unity: [іменування та стиль C#](https://unity.com/how-to/naming-and-code-style-tips-c-scripting-unity)
8. Unity: [дані в ScriptableObject](https://unity.com/how-to/separate-game-data-logic-scriptable-objects) та [канали подій](https://unity.com/how-to/scriptableobjects-event-channels-game-code)
9. Unity 6.3: [Awaitable](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/optimization/async-await-support/async-awaitable-introduction.md)
10. Unity 6.3: [вхід у Play Mode без domain reload](https://docs.unity.com/en-us/engine/6000.3/manual/programming-environment/code-reload-serialization/code-reloading-editor/domain-reloading.md)
11. Unity 6.3: [найкращі практики програмування](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/get-started/programming-best-practices), основа розділу 9
12. Unity: [організація проєкту](https://unity.com/how-to/organizing-your-project), основа розділів 10 і 12
