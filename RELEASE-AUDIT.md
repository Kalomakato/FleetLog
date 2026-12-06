# Release candidate audit — 5 December 2026

## Structural requirements

| Requirement | Minimum | Observed | Result |
| --- | ---: | ---: | --- |
| Domain entities | 5 | 5 | Pass |
| Controllers | 5 | 9 | Pass |
| Views | 10 | 23 | Pass |

Domain entities: Driver, FuelEntry, Repair, Vehicle and VehicleAssignment.

Controllers include the main application controllers and Admin area
controllers. Views exclude layouts, partials, _ViewImports and _ViewStart.

## Public repository

https://github.com/Kalomakato/FleetLog

The repository files and README were accessible in a signed-out
Chrome Incognito window on 5 December 2026.

## Release build and tests

Commands:

    dotnet build FleetLog.sln --configuration Release
    dotnet test FleetLog.sln --configuration Release --no-build

Results:

- Build succeeded with 0 warnings and 0 errors.
- 111 tests passed, 0 failed, 0 skipped.

## Coverage

The measurement recorded on 1 December 2026 reports:

| Scope | Covered lines | Total lines | Coverage |
| --- | ---: | ---: | ---: |
| Eight business-logic services | 300 | 311 | 96.46% |
| All reported files in Services | 300 | 597 | 50.25% |

The business-logic result exceeds the 65% target.
The scope, exclusions and limitations are documented in COVERAGE.md.

Coverage was not collected again during this audit.
Changes since the recorded measurement were documentation changes.

## Git history requirement

Verified on 6 December 2026 at commit 8a3a40e:

- 30 commits for 11 November–6 December 2026.
- 17 distinct author dates among those commits.
- main and origin/main point to the same commit.

The minimum requirements of 30 commits and 7 distinct dates are met.

## Other verification evidence

- README.md records the fresh Windows installation check:
  a new LocalDB database, successful migrations, demo seeding,
  driver sign-in and a saved decimal fuel entry.
- WORKFLOW-CHECKS.md records administrator assignment, driver fuel
  and repair submissions, and persistence after an application restart.
- SECURITY-CHECKS.md records targeted validation and security checks.

## Outstanding items and limitations

- Safari and Edge were skipped; their compatibility is not verified.
- Narrow-layout checks used desktop browser windows, not physical phones.
- SQLite tests do not establish all SQL Server-specific exception
  or concurrency behavior.

This report records observed evidence, not a guarantee that every
possible defect has been excluded.

---

# Одит на версията за предаване — 5 декември 2026 г.

## Изисквания към структурата

| Изискване | Минимум | Установено | Резултат |
| --- | ---: | ---: | --- |
| Домейн модели | 5 | 5 | Покрито |
| Контролери | 5 | 9 | Покрито |
| Изгледи | 10 | 23 | Покрито |

Домейн моделите са Driver, FuelEntry, Repair, Vehicle и VehicleAssignment.

Броят на контролерите включва основното приложение и областта Admin.
От броя на изгледите са изключени оформленията, частичните изгледи,
_ViewImports и _ViewStart.

## Публично хранилище

https://github.com/Kalomakato/FleetLog

На 5 декември 2026 г. файловете и README бяха достъпни в прозорец
Chrome Incognito без вход в GitHub.

## Release компилация и тестове

Команди:

    dotnet build FleetLog.sln --configuration Release
    dotnet test FleetLog.sln --configuration Release --no-build

Резултати:

- Успешна компилация с 0 предупреждения и 0 грешки.
- 111 успешни теста, 0 неуспешни и 0 пропуснати.

## Покритие с тестове

Измерването от 1 декември 2026 г. показва:

| Обхват | Покрити редове | Общо редове | Покритие |
| --- | ---: | ---: | ---: |
| Осем услуги с бизнес логика | 300 | 311 | 96.46% |
| Всички отчетени файлове в Services | 300 | 597 | 50.25% |

Резултатът за бизнес логиката надвишава целта от 65%.
Обхватът, изключенията и ограниченията са описани в COVERAGE.md.

При този одит покритието не е измервано повторно.
Промените след записаното измерване са по документацията.

## Изискване към Git историята

Проверено на 6 декември 2026 г. при commit 8a3a40e:

- 30 commits за периода 11 ноември–6 декември 2026 г.
- 17 различни авторски дати сред тези commits.
- main и origin/main сочат към един и същ commit.

Минималните изисквания за 30 commits и 7 различни дати са изпълнени.

## Други доказателства от проверките

- README.md описва новата Windows инсталация:
  нова LocalDB база, успешни миграции, демо данни,
  вход на шофьор и записано зареждане с десетични стойности.
- WORKFLOW-CHECKS.md описва назначаване от администратор,
  добавяне на зареждане и ремонт от шофьор и запазване на данните
  след рестартиране на приложението.
- SECURITY-CHECKS.md описва целевите проверки на валидацията
  и сигурността.

## Незавършени задачи и ограничения


- Safari и Edge са пропуснати; съвместимостта с тях не е потвърдена.
- Проверени са тесни прозорци на настолни браузъри, а не физически телефони.
- SQLite тестовете не установяват всички специфични за SQL Server
  сценарии с изключения или конкурентни заявки.

Документът записва наблюдаваните резултати и не гарантира,
че са изключени всички възможни дефекти.