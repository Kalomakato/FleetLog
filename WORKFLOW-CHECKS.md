# Full workflow rehearsal

Performed manually on 3 December 2026 using the local FleetLog application.

## Assignment and driver access

An administrator assigned vehicle CB8003TT to Георги Димитров
(demo.driver3@example.com), starting on 3 December 2026 with no end date.

The assignment appeared as active. After signing in as that driver,
the vehicle was available through “Моите автомобили”, and its details
and history pages opened successfully.

No passwords are recorded in this document.

## Starting values

- Vehicle mileage: 33000 km.
- Fuel history: 1 entry, 35 litres, total cost 95.00.
- Repair history: 1 entry, total cost 180.00.

## Records added by the assigned driver

### Fuel

- Date: 3 December 2026.
- Quantity: 20 litres.
- Cost: 50.00.
- Mileage: 33100 km.

The fuel history showed both entries. Combined quantity was 55 litres
and combined cost was 145.00.

### Repair

- Date: 3 December 2026.
- Description: Тест на пълния работен процес.
- Cost: 120.00.
- Mileage: 33200 km.
- Service centre: Тестов сервиз.

The repair history contained 2 entries with a combined cost of 300.00.
Vehicle details showed the updated mileage of 33200 km.

Totals were calculated from the displayed history entries.

## Persistence after restart

The application was stopped with Ctrl+C and restarted using:

    dotnet run --project FleetLog/FleetLog.csproj --launch-profile http

After refreshing and reopening the vehicle, the following were confirmed:

| Check | Expected and observed result |
| --- | --- |
| Vehicle mileage | 33200 km |
| Fuel entries | 2 |
| Total fuel quantity | 55 litres |
| Total fuel cost | 145.00 |
| Repair entries | 2 |
| Total repair cost | 300.00 |

The added records and updated mileage persisted after the application restart.

## Browser and layout checks

| Browser | Normal-width navigation and forms | Narrow-window navigation and forms |
| --- | --- | --- |
| Chrome | Passed | Passed |
| Firefox | Passed | Passed |
| Safari | Skipped | Skipped |
| Edge | Skipped | Skipped |

Chrome and Firefox checks included:

- Navigation to “Моите автомобили” and the assigned vehicle.
- Opening vehicle details and fuel and repair histories.
- Opening the add-fuel and add-repair forms.
- Checking that labels, fields and buttons remained readable and reachable.
- Using “Отказ” without creating additional records.
- Checking navigation with a narrowed browser window.

No overlapping or inaccessible controls were reported in these checks.

## Scope and limitations

The assignment, submission and restart workflow passed the manual checks.

Browser verification is partial: Safari and Edge were explicitly skipped.
Their compatibility has not been verified by this rehearsal.

Narrow-layout checks used resized desktop browser windows.
Exact viewport sizes and browser versions were not recorded.
These checks do not establish compatibility with physical mobile devices.

The application process was restarted; the database server was not restarted.
This was a manual rehearsal, not an automated end-to-end test.

---

# Проверка на пълния работен процес

Извършена ръчно на 3 декември 2026 г. в локалното приложение FleetLog.

## Назначаване и достъп на шофьора

Администратор назначи автомобил CB8003TT на Георги Димитров
(demo.driver3@example.com), с начална дата 3 декември 2026 г.
и без крайна дата.

Назначението се показваше като активно. След вход с профила на шофьора
автомобилът беше достъпен през „Моите автомобили“. Страниците с данните
и историята на автомобила се отваряха успешно.

Документът не съдържа пароли.

## Начални стойности

- Километраж на автомобила: 33000 км.
- История на зарежданията: 1 запис, 35 литра, обща стойност 95.00.
- История на ремонтите: 1 запис, обща стойност 180.00.

## Записи, добавени от назначения шофьор

### Зареждане

- Дата: 3 декември 2026 г.
- Количество: 20 литра.
- Стойност: 50.00.
- Километраж: 33100 км.

Историята показваше двата записа. Общото количество беше 55 литра,
а общата стойност — 145.00.

### Ремонт

- Дата: 3 декември 2026 г.
- Описание: Тест на пълния работен процес.
- Стойност: 120.00.
- Километраж: 33200 км.
- Сервиз: Тестов сервиз.

Историята съдържаше 2 ремонта с обща стойност 300.00.
В данните на автомобила се показваше обновен километраж 33200 км.

Общите стойности са изчислени от показаните записи в историята.

## Запазване на данните след рестартиране

Приложението беше спряно с Ctrl+C и стартирано отново чрез:

    dotnet run --project FleetLog/FleetLog.csproj --launch-profile http

След обновяване на страницата и повторно отваряне на автомобила
бяха потвърдени следните стойности:

| Проверка | Очакван и наблюдаван резултат |
| --- | --- |
| Километраж на автомобила | 33200 км |
| Брой зареждания | 2 |
| Общо количество гориво | 55 литра |
| Обща стойност на зарежданията | 145.00 |
| Брой ремонти | 2 |
| Обща стойност на ремонтите | 300.00 |

Добавените записи и обновеният километраж се запазиха след
рестартирането на приложението.

## Проверки на браузъри и оформление

| Браузър | Навигация и форми при нормална ширина | Навигация и форми в тесен прозорец |
| --- | --- | --- |
| Chrome | Успешно | Успешно |
| Firefox | Успешно | Успешно |
| Safari | Пропуснато | Пропуснато |
| Edge | Пропуснато | Пропуснато |

Проверките в Chrome и Firefox включваха:

- Навигация до „Моите автомобили“ и назначения автомобил.
- Отваряне на данните на автомобила и историята на зарежданията и ремонтите.
- Отваряне на формите за добавяне на зареждане и ремонт.
- Проверка дали надписите, полетата и бутоните остават четими и достъпни.
- Използване на „Отказ“, без да се създават допълнителни записи.
- Проверка на навигацията при стеснен прозорец на браузъра.

При тези проверки не бяха съобщени застъпващи се или недостъпни контроли.

## Обхват и ограничения

Ръчните проверки на назначаването, добавянето на записи и запазването
на данните след рестартиране преминаха успешно.

Проверката на браузърите е частична: Safari и Edge бяха изрично пропуснати.
Съвместимостта с тях не е потвърдена чрез тази проверка.

Проверките при малка ширина използваха стеснени прозорци на настолни браузъри.
Точните размери на видимата област и версиите на браузърите не са записани.
Тези проверки не установяват съвместимост с физически мобилни устройства.

Рестартиран беше процесът на приложението, а не сървърът на базата данни.
Това е ръчна проверка, а не автоматизиран тест на целия работен процес.