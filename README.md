# Лабораторна робота №1 — Модульне тестування ПЗ

**Дисципліна:** Автоматизовані системи тестування програмного продукту
**Варіант 2:** бібліотека `AnalaizerClassLibrary`, метод `CreateStack()`
**Виконав:** Викович Назарій, група ПМ-33

## Що тестується

Метод `AnalaizerClass.CreateStack()` перетворює вираз зі статичного поля
`AnalaizerClass.expression` у зворотний польський запис (ЗПЗ) і повертає його
у вигляді `System.Collections.ArrayList`.

## Структура репозиторію

```
Calculator/
├── AnalizerClassLibrary/            # бібліотека, що тестується (метод CreateStack)
├── CalcClassBr/                     # бібліотека математичних функцій
├── ErrorLibrary/                    # коди помилок
├── GraphInterface/                  # графічний інтерфейс калькулятора
├── AnalaizerClassLibrary.Tests/     # <-- проєкт модульних тестів (MSTest)
│   ├── CreateStackTests.cs          # ГРУПА А: тести відповідності (зелені)
│   ├── CreateStackDefectTests.cs    # ГРУПА Б: демонстрація дефектів (навмисно червоні)
│   ├── App.config
│   └── AnalaizerClassLibrary.Tests.csproj
└── Database/
    └── CreateTestDatabase.sql       # створення БД CreateStackTestDB з тестовими наборами
```

## Як запустити тести

1. **Створити базу даних з тестовими даними.**
   Відкрити `Database/CreateTestDatabase.sql` у SQL Server Management Studio
   або у Visual Studio (*View → SQL Server Object Explorer → New Query*),
   підключитися до `(localdb)\MSSQLLocalDB` і виконати скрипт (F5).
   У результаті створюється БД `CreateStackTestDB` з таблицями
   `dbo.RpnTestCases` (35 наборів) і `dbo.ExceptionTestCases` (4 набори).

2. **Додати проєкт тестів у розв'язок.**
   Скопіювати теку `AnalaizerClassLibrary.Tests` поруч з іншими проєктами,
   далі у Visual Studio: *Solution → Add → Existing Project…* і вибрати
   `AnalaizerClassLibrary.Tests.csproj`.
   NuGet-пакети `MSTest.TestAdapter` і `MSTest.TestFramework` (2.2.10)
   відновлюються автоматично під час першої збірки.

3. **Перевірити рядок з'єднання** — константа `CONNECTION_STRING` на початку
   файлу `CreateStackTests.cs`. Вона підставляється в атрибут:

   ```csharp
   [DataSource("System.Data.SqlClient", CONNECTION_STRING,
               "RpnTestCases", DataAccessMethod.Sequential)]
   ```

   Якщо база підключається як файл `.mdf`, замінити на
   `Data Source=(localdb)\MSSQLLocalDB;AttachDbFilename=<повний шлях>;Integrated Security=True`
   (у шляху не повинно бути подвійних пробілів — інакше з'єднання не встановлюється).

4. **Запустити тести:** *Test → Test Explorer → Run All Tests* (`Ctrl+R, A`).

5. **Покриття коду:** *Test → Analyze Code Coverage for All Tests*
   (доступно у Visual Studio Enterprise) або розширення Fine Code Coverage.

## Склад тестів

Тести поділено на дві групи з різним призначенням.

### Група А — тести відповідності (`CreateStackTests`)

Перевіряють **фактичну** поведінку методу. Усі проходять. Забезпечують захист
від регресії: якщо код бібліотеки зміниться, тести покажуть, що саме.

| Тест-метод | Джерело даних | Наборів |
|---|---|---|
| `CreateStack_ExpressionFromDatabase_ReturnsExpectedRpn` | `RpnTestCases` | 35 |
| `CreateStack_ExpressionFromDatabase_ReturnsExpectedTokenCount` | `RpnTestCases` | 35 |
| `CreateStack_DoesNotModifyInputExpression` | `RpnTestCases` | 35 |
| `CreateStack_CalledTwice_ReturnsSameResult` | `RpnTestCases` | 35 |
| `CreateStack_InvalidExpression_ThrowsExpectedException` | `ExceptionTestCases` | 4 |
| `CreateStack_ExtraClosingBracket_ThrowsInvalidOperationException` | — | 1 |
| `CreateStack_NullExpression_ThrowsNullReferenceException` | — | 1 |
| `CreateStack_EmptyExpression_ReturnsEmptyArrayList` | — | 1 |
| `CreateStack_MoreThanMaxOperands_DoesNotLimitResult` | — | 1 |
| `CreateStack_ModAfterMult_ActualBehaviour` | — | 1 |
| `CreateStack_UnclosedBracket_ActualBehaviour` | — | 1 |
| `CreateStack_BracketDepthAboveLimit_ActualBehaviour` | — | 1 |
| `CreateStack_ForeignBracketType_ActualBehaviour` | — | 1 |

**13 методів, 152 запуски, усі зелені.**

### Група Б — демонстрація дефектів (`CreateStackDefectTests`)

Перевіряють поведінку, якої вимагає специфікація. Метод її не забезпечує, тому
ці тести **навмисно червоні** — це і є доказ дефектів. Повідомлення кожного
описує суть проблеми та посилається на пункт специфікації.

| Тест-метод | Дефект |
|---|---|
| `CreateStack_ModAfterMult_ShouldUseEqualPriority_D1` | Д1 — пріоритет `%` |
| `CreateStack_UnclosedBracket_ShouldNotLeaveBracketInResult_D2` | Д2 — дужка у ЗПЗ |
| `CreateStack_ExpressionWithSpaces_ShouldIgnoreSpaces_D3` | Д3 — пробіли як токени |
| `CreateStack_LeadingClosingBracket_ShouldNotAppearInResult_D4` | Д4 — `)` на початку |
| `CreateStack_ExtraClosingBracket_ShouldNotThrowSystemException_D5` | Д5 — аварійне завершення |
| `CreateStack_NullExpression_ShouldNotThrowNullReference_D6` | Д6 — `null` |
| `CreateStack_MoreThanMaxOperands_ShouldReportError08_D8` | Д8 — Error 08 не виявляється |

**7 методів, 7 запусків, усі червоні — за задумом.**

Разом: **20 тест-методів, 159 запусків** (152 зелені + 7 навмисно червоних).

У Test Explorer групи розрізняються за категорією: `Correctness`,
`ActualBehaviour`, `DefectDemo` (*Group By → Traits*).

## Покриття коду

| Метод | Покриття блоків |
|---|---|
| `CreateStack()` | **100 %** |
| `IsOperator(string)` | 100 % |
| `Separate` | 94,1 % — службовий код автомата ітератора |
| `GetPriority(string)` | 87,5 % — недосяжна гілка `default` (Д7) |
| решта методів класу | 0 % — інші варіанти завдання |
| `AnalaizerClass` у цілому | 29,6 % |

## Виявлені дефекти

| № | Дефект | Приклад |
|---|---|---|
| Д1 | Пріоритет `%` (3) вищий за `*` і `/` (2), хоча математично вони рівні | `6*4%5` → `6 4 5 % *` замість `6 4 * 5 %` |
| Д2 | Незакрита дужка потрапляє у результуючий ЗПЗ | `(2+3` → `2 3 + (` |
| Д3 | Пробіли стають окремими токенами ЗПЗ | `2 + 3` → `2 " " " " 3 +` |
| Д4 | Закрита дужка на початку виразу потрапляє у результат | `)2` → `2 )` |
| Д5 | Зайва закрита дужка спричиняє `InvalidOperationException` замість коду помилки Error 01 | `2+3)` |
| Д6 | `expression = null` спричиняє `NullReferenceException` | `null` |
| Д7 | Гілка `default: return 5` у `GetPriority` недосяжна (мертвий код) | — |
| Д8 | Метод не виявляє жодної помилки, хоча розділ 3 специфікації покладає на нього пошук «решти всіх помилок» — зокрема Error 08 (понад 30 токенів) | вираз із 41 токена обробляється мовчки |

Дефекти Д2–Д6 не виявляються під час звичайної роботи калькулятора, оскільки
метод `Estimate()` викликає `CreateStack()` лише після `CheckCurrency()` і
`Format()`. Проте сам по собі метод `CreateStack()` є публічним і не захищений
від некоректних вхідних даних.
