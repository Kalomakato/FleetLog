# Service coverage report

Measured on 1 December 2026 using Coverlet's XPlat Code Coverage collector.

## Test result

111 tests passed, 0 failed, 0 skipped.

## Business-logic line coverage

| Service | Covered lines | Total lines | Coverage |
| --- | ---: | ---: | ---: |
| DriverService.cs | 28 | 39 | 71.79% |
| DriverVehicleService.cs | 29 | 29 | 100.00% |
| FuelEntryService.cs | 35 | 35 | 100.00% |
| MileageRules.cs | 3 | 3 | 100.00% |
| RepairService.cs | 38 | 38 | 100.00% |
| VehicleAccessService.cs | 27 | 27 | 100.00% |
| VehicleAssignmentService.cs | 72 | 72 | 100.00% |
| VehicleService.cs | 68 | 68 | 100.00% |
| Total | 300 | 311 | 96.46% |

The eight business-logic services exceed the 65% line-coverage target.

## Scope and calculation

Coverage includes all eight business-logic service files listed above,
including executable lines in their result records.

Source paths are normalized. Each executable line number is counted once
per file across all reported classes. A line is covered if any matching
entry has a positive hit count.

The total is covered lines divided by executable lines, rather than an
average of individual service percentages.

The following files are excluded from the business-logic total:

- IdentitySeeder.cs: startup role creation.
- DevelopmentAdminSeeder.cs: development administrator setup.
- DevelopmentDemoSeeder.cs: development demonstration data.
- BulgarianIdentityErrorDescriber.cs: localized Identity error messages.

These exclusions define the business-logic reporting scope; they do not
remove files from the collected coverage report.

Including every reported file in the Services folder gives
300 covered lines out of 597: 50.25%.

RoleNames.cs contains constants and contributes no executable lines
to this report.

## Risk scenarios covered

- Unauthenticated access and access to another driver's vehicle.
- Inactive drivers and vehicles, expired and future assignments.
- Driver accounts that are missing or already linked.
- Duplicate vehicle registration numbers and VINs.
- Fuel and repair submissions for missing vehicles.
- Mileage below, equal to, and above the current reading.
- Rejected submissions leaving records and mileage unchanged.
- Future-dated fuel and repair submissions.
- Overlapping assignments and inclusive assignment end dates.
- Reassignment beginning the day after an assignment ends.
- Missing or inactive vehicles and drivers during assignment.
- Releasing missing assignments and preserving an existing end date.
- Changed vehicle IDs and assignments released before submission.

## Reproduce the collection

Run from the directory containing FleetLog.sln:

    dotnet test FleetLog.sln --collect:"XPlat Code Coverage" --results-directory ./TestResults/2026-12-01-final

The command prints the generated coverage.cobertura.xml path.

The report used for these figures was:

    TestResults/2026-12-01-final/f8ef21f9-b624-4908-8e1e-cf1c1f2e3b59/coverage.cobertura.xml

Each run can create a different report subdirectory.
Generated reports are ignored by Git; this summary is retained.

To recalculate the figures, apply the file scope and line-deduplication
method described above to the new Cobertura report.

## Limitations

These figures measure line coverage, not branch coverage.
100% line coverage does not prove that every possible outcome is tested.

The remaining uncovered lines in DriverService include SQL Server-specific
database exception handling. SQLite tests do not verify SQL Server error
numbers or production concurrency behavior.

Controller submission tests do not exercise the complete HTTP middleware
pipeline. Manual browser security checks are documented separately in
SECURITY-CHECKS.md and do not contribute to these coverage figures.

## Historical baselines

- 16 November 2026, commit 20e0b4e: 15 passing tests.
  The original four-service scope covered 68/105 lines (64.76%).
- 1 December 2026, before the additional tests: 69 passing tests.
  The current eight-service business scope covered 222/311 lines (71.38%).
  The full Services folder covered 222/597 lines (37.19%).

The November four-service baseline uses a smaller scope and is not
directly comparable with the current eight-service total.

---

# Отчет за покритието на услугите с тестове

Измерено на 1 декември 2026 г. чрез колектора
XPlat Code Coverage на Coverlet.

## Резултат от тестовете

111 успешни теста, 0 неуспешни, 0 пропуснати.

## Покритие на редовете с бизнес логика

| Услуга | Покрити редове | Общо редове | Покритие |
| --- | ---: | ---: | ---: |
| DriverService.cs | 28 | 39 | 71.79% |
| DriverVehicleService.cs | 29 | 29 | 100.00% |
| FuelEntryService.cs | 35 | 35 | 100.00% |
| MileageRules.cs | 3 | 3 | 100.00% |
| RepairService.cs | 38 | 38 | 100.00% |
| VehicleAccessService.cs | 27 | 27 | 100.00% |
| VehicleAssignmentService.cs | 72 | 72 | 100.00% |
| VehicleService.cs | 68 | 68 | 100.00% |
| Общо | 300 | 311 | 96.46% |

Осемте услуги с бизнес логика надвишават целта от 65% покритие на редовете.

## Обхват и изчисление

Включени са всички осем файла, посочени в таблицата,
заедно с изпълнимите редове в техните типове за резултат.

Пътищата към файловете се нормализират. Всеки изпълним ред се брои
само веднъж за съответния файл, дори да присъства при няколко класа
в отчета. Редът е покрит, ако поне един от съответстващите записи
показва изпълнение.

Общият процент се изчислява като броя покрити редове, разделен
на броя изпълними редове. Не се осредняват процентите на услугите.

Следните файлове са извън обхвата на бизнес логиката:

- IdentitySeeder.cs: създаване на роли при стартиране.
- DevelopmentAdminSeeder.cs: настройване на администратор за разработка.
- DevelopmentDemoSeeder.cs: създаване на демонстрационни данни.
- BulgarianIdentityErrorDescriber.cs: преведени съобщения за грешки на Identity.

Това определя обхвата на обобщението за бизнес логиката.
Файловете остават включени в събрания отчет за покритие.

За всички отчетени файлове в папката Services резултатът е
300 покрити реда от 597: 50.25%.

RoleNames.cs съдържа константи и не добавя изпълними редове
към този отчет.

## Покрити рискови сценарии

- Достъп без удостоверяване и достъп до автомобил на друг шофьор.
- Неактивни шофьори и автомобили, изтекли и бъдещи назначения.
- Липсващи потребителски профили и профили, вече свързани с шофьор.
- Дублирани регистрационни номера и VIN.
- Подаване на зареждане или ремонт за липсващ автомобил.
- Километраж под, равен на и над текущото показание.
- Отхвърлени заявки, които не създават записи и не променят километража.
- Зареждания и ремонти с бъдеща дата.
- Припокриващи се назначения и включена крайна дата.
- Повторно назначаване от деня след края на предходното назначение.
- Липсващи или неактивни автомобили и шофьори при назначаване.
- Освобождаване на липсващо назначение и запазване на вече зададена крайна дата.
- Променен идентификатор на автомобил и освобождаване преди подаване на заявката.

## Повторно генериране на отчета

Изпълнете от папката, съдържаща FleetLog.sln:

    dotnet test FleetLog.sln --collect:"XPlat Code Coverage" --results-directory ./TestResults/2026-12-01-final

Командата извежда пътя до генерирания coverage.cobertura.xml.

За настоящите резултати е използван:

    TestResults/2026-12-01-final/f8ef21f9-b624-4908-8e1e-cf1c1f2e3b59/coverage.cobertura.xml

При всяко изпълнение може да се създаде различна подпапка.
Генерираните отчети се игнорират от Git; това обобщение се съхранява.

За преизчисляване приложете описаните обхват и метод за преброяване
на уникалните редове към новия отчет във формат Cobertura.

## Ограничения

Резултатите измерват покритие на редовете, а не покритие
на разклоненията. Покритие от 100% на редовете не доказва,
че са проверени всички възможни резултати.

Непокритите редове в DriverService включват обработка на изключения,
специфични за SQL Server. Тестовете със SQLite не проверяват
номерата на грешките на SQL Server или поведението при конкурентни
заявки в реална среда.

Тестовете на контролерите за подаване на записи не изпълняват
целия HTTP конвейер. Ръчните проверки в браузъра са описани
отделно в SECURITY-CHECKS.md и не участват в тези проценти.

## Предходни измервания

- 16 ноември 2026 г., commit 20e0b4e: 15 успешни теста.
  Първоначалният обхват от четири услуги покрива 68/105 реда (64.76%).
- 1 декември 2026 г., преди допълнителните тестове: 69 успешни теста.
  Настоящият обхват от осем услуги покрива 222/311 реда (71.38%).
  Цялата папка Services покрива 222/597 реда (37.19%).

Ноемврийското измерване използва по-малък обхват от четири услуги
и не е пряко сравнимо с настоящия общ резултат за осем услуги.