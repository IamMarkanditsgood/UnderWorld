# Механіки

Загальна ідея гри: [GameDesign.md](GameDesign.md). Хто користується механіками: [Characters.md](Characters.md).

## Список

| Механіка | Статус | Залежить від |
|---|---|---|
| Персонаж: рух, камера, керування ([схема](../Architecture/Character.md)) | Затверджено | |
| Система здібностей і комбо ([схема](../Architecture/Abilities.md)) | Затверджено | Персонаж |
| Меч, лук, вогняний шар, щит, прискорення ([опис](../Architecture/Abilities.md#перші-пять-здібностей)) | Затверджено | Система здібностей |
| [Зброя: підбір і викидання](#зброя-підбір-і-викидання) | Затверджено | Система здібностей |
| [Interaction: door and lever](#interaction-door-and-lever) ([design](../Architecture/Interaction.md)) | Approved | Character |

Статуси:

- **Ідея**: обговорюємо, код не пишемо.
- **Затверджено**: Mark погодив, можна реалізовувати.
- **Реалізовано**: працює у грі, опис відповідає коду.

## Керування

| Кнопка | Дія |
|---|---|
| WASD | рух |
| Миша | приціл |
| Ліва кнопка миші | удар зброєю, яка в руках |
| Права кнопка миші | вогняний шар |
| Shift | прискорення |
| Пробіл (тримати) | щит (припущення) |
| Q | лук (припущення) |
| E | interact: door, lever, pick up a weapon |
| G | викинути зброю |

Прив'язки живуть в `Assets/InputSystem_Actions.inputactions`. У шаблоні вже є дії Move, Look, Attack, Interact, Crouch, Jump, Previous, Next, Sprint. Які з них потрібні грі: не визначено.

## Зброя: підбір і викидання

- **Статус:** Затверджено
- **Що робить гравець:** підходить до меча, підбирає його, б'є ним і може викинути.
- **Що відбувається у відповідь:** меч з'являється в руці й дає серію ударів. Після викидання він лежить біля ніг, і його можна підібрати знову.
- **Правила та обмеження:** у руках одна зброя. Якщо підібрати іншу, стара лишається на землі. Без зброї її удари недоступні.
- **Числа для балансу:** радіус підбору 2 м.
- **Особливі випадки:** викидання під час удару скасовує удар. Якщо поруч кілька мечів, береться найближчий.
- **Готово, коли:** без меча ліва кнопка миші нічого не робить, з мечем б'є, після G знову нічого не робить.
- **Де в коді:** `Scripts/Gameplay/Weapons`, ассет `Configs/Weapons/Sword.asset`, префаби `Prefabs/Weapons`.
- **Як додати нову зброю:** меню **UnderWorld > New Weapon...**, далі за [посібником для дизайнера](../DesignerGuide.md#1-нова-зброя).

## Interaction: door and lever

- **Status:** Approved
- **What the player does:** comes to a door or a lever, sees the prompt and presses E.
- **What happens in response:** the door opens or closes. The lever opens and closes a gate that cannot be opened by hand.
- **Rules and limits:** reaches 2 m and not through a wall. Of several objects, the nearest to the cursor is picked. Dead and stunned characters do not interact.
- **Balance numbers:** reach 2 m (`Interactor` in the character prefab), leaf movement 0.4 s.
- **Done when:** in the `Prototype` scene the door opens with E and the gate only with the lever.
- **Where in code:** `Scripts/Gameplay/Interaction`, `Scripts/Gameplay/World`, prefabs `Prefabs/World`.

## Шаблон

Скопіюй блок нижче для нової механіки й додай рядок у список. Обов'язкові лише перші три пункти.

```markdown
## Назва механіки

- **Статус:** Ідея
- **Що робить гравець:**
- **Що відбувається у відповідь:**
- **Навіщо це грі:**
- **Правила та обмеження:** (вартість, перезарядка, коли недоступно)
- **Числа для балансу:** (назва, стартове значення, одиниця)
- **Особливі випадки:** (смерть під час дії, пауза, дві дії одночасно)
- **Що видно й чути:**
- **Готово, коли:** (що можна перевірити у грі)
- **Де в коді:** (заповнюється після реалізації)
```
