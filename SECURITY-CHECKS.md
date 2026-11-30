# Validation and security checks

Checked locally on 30 November 2026.

## Browser and server validation

- Opened the repair creation form as an assigned demo driver.
- Left the required description empty while completing the other fields.
- The form displayed: “Въведете описание на ремонта.”
- Submitted the form directly using the native HTML form submit method,
  bypassing client validation while retaining the anti-forgery token.
- The server returned the form with the same required-field error.

Result: the tested required-field rule is enforced on the server,
independently of browser validation.

## Anti-forgery protection

- Completed an otherwise valid repair form.
- Removed its hidden __RequestVerificationToken input using DevTools.
- Submitted the form.

Result: the request returned HTTP 400.

## HTML escaping

Saved this description through the repair form:

    <b>HTML test</b><script>alert('FleetLog test')</script>

The repair history displayed the tags as literal text, rather than
rendering bold HTML or executing the script.

The view outputs the description using @repair.Description, without
Html.Raw.

Result: the tested repair description is HTML-encoded on display.

This check intentionally added one repair to demo vehicle CB8001TT,
with cost 0 and mileage 31000.

## Database uniqueness

Inspected SQL Server's sys.indexes metadata.

The following indexes had IsUnique = true and IsDisabled = false:

| Table | Column | Index |
| --- | --- | --- |
| Drivers | UserId | IX_Drivers_UserId |
| Vehicles | RegistrationNumber | IX_Vehicles_RegistrationNumber |
| Vehicles | VIN | IX_Vehicles_VIN |

Result: enabled unique indexes exist in the actual database.
This check inspected the indexes; it did not attempt duplicate SQL inserts.

## Parameterized vehicle search

Searched for CB80 as an administrator and inspected EF Core command logs.

The generated count and page queries used:

    WHERE UPPER([v].[RegistrationNumber])
        LIKE @__normalizedSearch_0_contains ESCAPE N'\'

Pagination also used parameters:

    ORDER BY [v].[RegistrationNumber], [v].[Id]
    OFFSET @__p_1 ROWS FETCH NEXT @__p_2 ROWS ONLY

Result: the observed search and pagination values were passed as SQL
parameters. Sensitive-data logging was not enabled.

## Scope

These are targeted checks of the listed workflows, not a complete
security audit. No passwords, authentication cookies, or anti-forgery
token values are included in this document.

# Проверки на валидацията и сигурността

Проверено локално на 30 ноември 2026 г.

## Валидация в браузъра и на сървъра

- Формата за добавяне на ремонт е отворена като демо шофьор
  с текущо назначен автомобил.
- Задължителното описание е оставено празно, а останалите полета
  са попълнени.
- Показано е съобщението: „Въведете описание на ремонта.“
- Формата е изпратена директно чрез вградения HTML метод submit,
  заобикаляйки клиентската валидация, но запазвайки anti-forgery токена.
- Сървърът е върнал формата със същото съобщение за задължително поле.

Резултат: провереното правило за задължително поле се прилага
на сървъра независимо от валидацията в браузъра.

## Защита срещу подправени заявки

- Попълнена е валидна форма за ремонт.
- Скритото поле __RequestVerificationToken е премахнато чрез DevTools.
- Формата е изпратена.

Резултат: заявката е отхвърлена с HTTP 400.

## HTML кодиране на описанията

Чрез формата за ремонт е записано следното описание:

    <b>HTML test</b><script>alert('FleetLog test')</script>

В историята на ремонтите таговете се показват като обикновен текст.
Текстът не се форматира като HTML и скриптът не се изпълнява.

Изгледът показва описанието чрез @repair.Description,
без използване на Html.Raw.

Резултат: провереното описание се HTML-кодира при показване.

Тази проверка умишлено добавя един ремонт към демо автомобила
CB8001TT със стойност 0 и километраж 31000.

## Уникалност в базата данни

Проверени са метаданните в sys.indexes на SQL Server.

Следните индекси имат IsUnique = true и IsDisabled = false:

| Таблица | Колона | Индекс |
| --- | --- | --- |
| Drivers | UserId | IX_Drivers_UserId |
| Vehicles | RegistrationNumber | IX_Vehicles_RegistrationNumber |
| Vehicles | VIN | IX_Vehicles_VIN |

Резултат: в реалната база данни съществуват активни уникални индекси.
Проверката разглежда индексите; не са правени опити за добавяне
на дублирани записи чрез SQL.

## Параметризирано търсене на автомобили

Извършено е търсене по CB80 като администратор.
Проверени са SQL командите в логовете на EF Core.

Заявките за броя резултати и текущата страница използват:

    WHERE UPPER([v].[RegistrationNumber])
        LIKE @__normalizedSearch_0_contains ESCAPE N'\'

Страницирането също използва параметри:

    ORDER BY [v].[RegistrationNumber], [v].[Id]
    OFFSET @__p_1 ROWS FETCH NEXT @__p_2 ROWS ONLY

Резултат: наблюдаваните стойности за търсене и странициране
се подават като SQL параметри.
Логването на чувствителни данни не е включвано.

## Обхват

Това са целеви проверки на описаните действия, а не пълен одит
на сигурността. Документът не съдържа пароли, бисквитки за
удостоверяване или стойности на anti-forgery токени.