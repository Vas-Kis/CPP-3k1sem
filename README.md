# CrossApp
 Наскрізний проєкт з крос-платформного програмування.
 Предметна область: Склад. Сутності: Product (товар), StockBatch (партія), Warehouse (склад), Movement (переміщення). 
 

 ## Запуск
 dotnet build
 dotnet run --project src/Cli
 ## Середовище
 .NET SDK 10.0, Windows 11 x64

 ## Додаткове завдання:
 У каталозі publish для RID linux-x64 78,77 МБ
 У каталозі publish для RID win-x64 76,62 МБ 

 ## Різниця self-contained vs framework-dependent:
 Framework-dependent публікація: лише код і залежності, без runtime.
 Self-contained публікація: каталог великий і прив’язаний до RID.


| RID | Режим | Розмір publish | Потрібен runtime |
| :--- | :---: | :---: | :---: |
| win-x64 | self-contained | 153,71 | ні |
| win-x64 | framework-dependent | 0,39 | так (.NET 10) |
| linux-x64 | self-contained | 157,58 | ні |

## Інваріанти:
* Обов'язкова присутність ідентифікатора
* SKU не може бути порожнім
* Назва не може бути порожньою
* Початковий залишок не може бути від'ємним
* SKU товару має бути унікальним у межах одного складу

Метод `Product.FromImportResult` перетворює коректні DTO на сутності `Product`,
зберігає помилки імпорту та додає помилки інваріантів із номерами рядків.

`Warehouse.AddProduct` перевіряє унікальність SKU у парі «склад — товар» і повідомляє
значення SKU та ідентифікатор складу при порушенні.

`Order` починається у стані `Draft`. Дозволені переходи: `Draft → Confirmed`,
`Draft → Cancelled` і `Confirmed → Cancelled`; решта переходів відхиляється.

Перевірки, що стосуються однієї сутності (наприклад, невід'ємний залишок товару),
залишаються в ній. Перевірка унікальності SKU потребує знання інших товарів того
самого складу, тому в цьому прикладі вона виконується при додаванні товару до `Warehouse`.

## Лабораторна робота 5: сервісний шар

Контракт `ICatalogStore` у Core має дві реалізації: `InMemoryCatalogStore` для
тимчасових даних і `FileCatalogStore` для збереження каталогу у JSON.
`CatalogService` залежить лише від `ICatalogStore` та надає операції додавання,
приходу, видачі, перегляду і пошуку товарів. Конкретне сховище створюється в
`src/Cli/StoreFactory.cs`; контейнер DI не використовується.

```powershell
dotnet run --project src/Cli -f net10.0 -- demo-events
dotnet run --project src/Cli -f net10.0 -- demo-events --file
```

Без `--file` використовуються початкові дані в пам'яті, які не зберігаються
між запусками. З `--file` каталог читається при першому зверненні та
зберігається після кожної зміни у `data/catalog.json` відносно каталогу
запущеного застосунку (`AppContext.BaseDirectory`); наступний запуск побачить
попередні записи. Команда `demo-events` також демонструє відмову для неіснуючого ID.
Призначення: облік залишків товарів по партіях.

## Лабораторна робота 7: звіти через LINQ

Запити розміщені в `src/Core/Reports/ReportService.cs`: приймають `IEnumerable<Product>`
і не залежать ні від сховища, ні від консолі. `src/Cli/Program.cs` лише викликає їх
і виводить результат.

| Команда | Що показує |
| :--- | :--- |
| `report-top` (типова) | топ-5 товарів за залишком |
| `report-low` | товари із залишком менше 10 |
| `report-groups` | кількість позицій і сумарний залишок за одиницею виміру |
| `report-groups-query` | те саме, що `report-groups`, у синтаксисі запитів |
| `report-sum` | кількість позицій, сума, середній і максимальний залишок |
| `report-movements` | товари × переміщення: кількість, прихід і видача |
| `report-active` | топ-5 товарів за кількістю переміщень |
| `benchmark` | час звіту на 100 000 записів |
| `demo-deferred` | демо відкладеного виконання |
| `demo-events` | демо подій каталогу (лабораторна робота 6) |

```powershell
dotnet run --project src/Cli -f net10.0 -- report-groups
dotnet run --project src/Cli -f net10.0 -- report-sum --file
```

### Відкладене виконання

Виклик `source.Where(p => p.Quantity < 10)` у `src/Cli/DeferredExecutionDemo.cs` лише
описує запит; список перебирається під час кожного виклику `Count()` і під час `ToList()`.
Перший `Count()` дав 3, а другий - 4, бо між ними до `source` додано товар SKU-999 із
залишком 3, і другий виклик заново перебрав уже змінене джерело. `ToList()` зафіксував
4 елементи в окремому списку, тому після `source.Clear()` `snapshot.Count` так само
дорівнює 4. Методи `ReportService` завершуються `ToList()` або агрегатами, тому їхні
запити виконуються один раз, ще до повернення результату.

### Додаткові завдання

**1. GroupJoin.** `MovementsByProduct` з'єднує товари з переміщеннями за ідентифікатором
товару і повертає `MovementSummary`. Використано `GroupJoin`, а не `Join`, щоб товари без
переміщень лишалися у звіті з нулями. Переміщення беруться із `SampleData.Movements()`,
тому з `--file` вони не збігаються з товарами, створеними під час роботи.

**2. Метод-розширення `TopBy`.** Використовується у `TopByQuantity` та `TopByMovements`.
Окрім критерію та N, приймає другий ключ, щоб порядок за рівних значень був сталим.

**3. Синтаксис запитів.** `ByUnitQuery` повторює `ByUnit`. Із `group ... by ... into g` групування
читається майже як SQL, а `let` дає змогу назвати суму один раз і використати її в `orderby` та
`select`. Методний синтаксис коротший для лінійних ланцюжків і має те, чого немає у
синтаксисі запитів: `Take`, `ThenBy` із `StringComparer`, `ToList`. Зокрема, `group by` не приймає
`StringComparer`, тому `ByUnit` об'єднує "шт" і "ШТ", а `ByUnitQuery` - ні; на даних `SampleData`
результати однакові.

**4. Вимірювання часу.** Звіт `LowStock` на 100 000 записів (у результаті 49 918), медіана 51 запуску
після прогріву, Release:

```powershell
dotnet run --project src/Cli -f net10.0 -c Release -- benchmark
```

| net10.0, запуск | Без `ToList` у середині | З `ToList` у середині |
| :--- | :---: | :---: |
| 1 | 44,02 мс | 43,76 мс |
| 2 | 25,77 мс | 25,22 мс |
| 3 | 32,21 мс | 33,79 мс |
| Виділено пам'яті | 3900 КБ | 4680 КБ |

Різниця в часі між варіантами (до 5 %) менша за розкид між запусками, тому переваги в швидкості
не видно: час визначає сортування, яке і так буферизує всі елементи. Проміжні `ToList` виділяють
на 20 % більше пам'яті (два зайві списки), тому вони тут не потрібні.

## Лабораторна робота 8: async/await, скасування, тести

<!-- lab08 DoD8 - як запустити тести й перевірити скасування. -->

Команда `import` асинхронно читає JSON-список товарів через `JsonCatalogImporter` і додає
нові записи через `CatalogService.ImportAsync`. Записи з наявним Id пропускаються, тому
повторний імпорт у те саме сховище додає 0 записів.

```powershell
dotnet run --project src/Cli -f net10.0 -- import                              # data/import.json, 17 записів
dotnet run --project src/Cli -f net10.0 -- import data/import-broken.json      # Дані відхилено: Запис 2: ...
```

### Тести

```powershell
dotnet test
```

Проєкт `tests/Core.Tests` (xUnit) посилається лише на Core. Сховище в тестах -
`InMemoryCatalogStore`; диск використовує тільки тест із тимчасовим файлом, який видаляється у `finally`.

| Тест | Що перевіряє | Очікуваний результат |
| :--- | :--- | :--- |
| `Receive_WithNegativeQuantity_Throws_AndKeepsState` | інваріант приходу | `ArgumentOutOfRangeException`, залишок 10 |
| `Add_RaisesChangedExactlyOnce` | подія `Changed` | одна подія виду `Added` |
| `Issue_MoreThanStock_ThrowsDomainException_AndKeepsState` | бізнес-правило видачі | `DomainException`, залишок 3 |
| `LowStock_CountsOnlyBelowThreshold` (2 набори) | звіт дефіциту | 2 позиції для порогу 10, 0 для порогу 1 |
| `TopByQuantity_IsDeterministic` | другий ключ топ-N | `SKU-BIG`, `SKU-MID` |
| `ImportAsync_WhenAlreadyCancelled_Throws` | скасування | `OperationCanceledException` |
| `ImportAsync_WithInvalidRecord_ThrowsDomainException_AndAddsNothing` | поганий запис у файлі | `DomainException` "Запис 2: ...", сховище порожнє |

### Перевірка скасування

```powershell
dotnet run --project src/Cli -f net10.0 -- import --timeout=0      # Імпорт скасовано.
```

`--timeout=мс` викликає `cts.CancelAfter(мс)`; значення 0 скасовує одразу. Під час імпорту
Ctrl+C також скасовує токен (`e.Cancel = true` не дає завершити процес), але файл із 17 записами
читається за мілісекунди, тому натиснути вчасно можна лише на великому файлі.

### DomainException і ArgumentException

`ArgumentException` означає, що метод отримав некоректний аргумент: наприклад,
`Product.RegisterArrival(-5)` кидає `ArgumentOutOfRangeException`. `DomainException` означає,
що аргумент коректний, але порушено бізнес-правило: `Product.Issue(5)` при залишку 3,
недопустимий перехід стану `Order`, повторний SKU у `Warehouse`, переміщення з кількістю 0.
Технічні помилки (`FileNotFoundException`, `JsonException`) лишаються технічними.
