# FleetLog

FleetLog is an ASP.NET Core MVC application for managing company vehicles,
intended for municipalities and enterprises in Bulgaria.

It connects vehicles, drivers, assignments, fuel entries and repairs.
The interface is in Bulgarian, distances are recorded in kilometres,
and fuel quantities are recorded in litres.

Documentation updated on 3 December 2026.

## Roles and access

| Role | Access |
| --- | --- |
| Visitor | Public pages, registration and login. |
| User | A linked, active driver can view currently assigned active vehicles and their fuel and repair histories, and add fuel entries and repairs. |
| Administrator | Fleet management, driver management, assignment and release screens, and access to vehicle records. |

Public registration does not grant administrator privileges.
A registered account needs a linked driver profile and a current assignment
before vehicles appear in “Моите автомобили”.

Driver access depends on the signed-in account, active driver and vehicle,
and assignment dates. The end date is included in the assignment period.

## Main workflows

### Administrator

1. Configure a development administrator or sign in with an existing administrator.
2. Add vehicles and register or select user accounts.
3. Link user accounts to driver profiles.
4. Assign an active vehicle to an active driver.
5. Review assignments and set an end date when releasing a vehicle.

An assignment cannot overlap another assignment for the same vehicle.
A vehicle can be assigned again from the day after the previous end date.
Releasing an assignment preserves its history.

### Driver

1. Sign in and open “Моите автомобили”.
2. Select a currently assigned vehicle.
3. Review its details, fuel entries and repair history.
4. Add a fuel entry or repair with a valid date and mileage.
5. Confirm the new record and updated vehicle mileage.

Access is checked again on the server when submitting a form.
Changing a hidden vehicle ID or losing the active assignment does not
grant permission to create a record for that vehicle.

## Implemented features

- Administrator vehicle list with registration search and pagination.
- Stable ordering by registration number and vehicle ID.
- Search retained when navigating between pages.
- Vehicle creation, editing and guarded deletion.
- Unique vehicle registration numbers and VINs.
- Driver profiles linked to user accounts.
- Assignment creation, overlap checks and release with preserved history.
- Current vehicles filtered by the signed-in driver's account.
- Empty states for unassigned drivers and empty histories.
- Fuel and repair histories, with newest entries first.
- Automatic vehicle mileage updates after successful submissions.
- Bulgarian validation messages and custom 404 and 500 pages.
- Responsive navigation, forms and scrollable tables.

Vehicles with related records are protected from deletion.
Fuel and repair entries currently support adding and viewing;
editing and deleting those entries are outside the current scope.

## Architecture

FleetLog uses ASP.NET Core MVC with dependency injection and EF Core.

- Controllers handle requests, authorization, model validation and responses.
- View models define form inputs and the data displayed by Razor views.
- Services implement business rules and reusable queries.
- FleetLogDbContext stores domain and Identity data through EF Core.
- Razor views and Tag Helpers render the Bulgarian interface.
- The Admin area groups administrator screens for drivers and assignments.

The five domain entities are Vehicle, Driver, VehicleAssignment,
FuelEntry and Repair. ASP.NET Core Identity supplies account and role entities.

A user account is linked to a driver profile. Assignments connect drivers
and vehicles over date ranges. Fuel entries and repairs belong to vehicles,
so their histories remain associated with the vehicle when drivers change.

Some controller queries use FleetLogDbContext directly.
The project does not introduce a separate repository layer over EF Core.

### Service responsibilities

| Component | Responsibility |
| --- | --- |
| VehicleService | Vehicle search and pagination, duplicate checks and fuel/repair history checks. |
| DriverService | Validate and create driver profiles; prevent linking an account twice. |
| VehicleAssignmentService | Validate assignment dates and participants, reject overlaps and release assignments. |
| DriverVehicleService | Return the signed-in driver's current active vehicles. |
| VehicleAccessService | Decide whether an account may access a vehicle. |
| FuelEntryService | Validate date and mileage, save fuel entries and update vehicle mileage. |
| RepairService | Validate date and mileage, normalize text, save repairs and update mileage. |
| MileageRules | Shared rule permitting mileage equal to or above the current reading. |
| IdentitySeeder | Ensure application roles exist. |
| DevelopmentAdminSeeder | Configure a development administrator from private settings. |
| DevelopmentDemoSeeder | Create development demonstration accounts and fleet data. |
| BulgarianIdentityErrorDescriber | Provide Bulgarian Identity error messages. |

### Design decisions

- Authorization is enforced on the server; hiding buttons is only a UI aid.
- Assignment end dates are inclusive, making same-day access predictable.
- Assignment operations use serializable database transactions.
- Historical assignments are retained instead of deleted on release.
- Fuel and repair records and the corresponding mileage update are saved
  together through EF Core.
- Mileage cannot decrease; equal mileage is accepted.
- Search pagination uses a secondary ID sort to keep ordering deterministic.
- Read-only queries use AsNoTracking where appropriate.
- Development seeders are separate from normal business services.
- SQL Server is the application database; SQLite supports isolated service tests.

Serializable transactions and automated tests do not by themselves establish
behavior under every concurrent production workload.

## Validation and security

Validation is applied at several levels:

- Browser validation provides immediate feedback.
- Server model validation handles requests that bypass client validation.
- Service rules reject future dates, lower mileage and assignment conflicts.
- Database constraints enforce unique registration numbers, VINs and driver
  account links, with foreign keys protecting relationships.

ASP.NET Core Identity handles authentication and roles.
State-changing forms use anti-forgery protection.
Vehicle access is checked for details, histories and submission actions.

EF Core generates parameterized queries. The registration search was
checked in SQL logs and used parameters for the search and pagination.

Repair descriptions containing HTML were displayed as escaped text during
manual testing. They were not rendered as executable markup.

Outside Development, unexpected exceptions use the Bulgarian error page.
The custom 404 and 500 pages were tested locally with their actual HTTP
status codes and without a visible stack trace. The temporary failure
endpoint used for testing was removed.

See [SECURITY-CHECKS.md](SECURITY-CHECKS.md) for the recorded checks and limits.
These checks are not a complete security audit.

## Technologies and project layout

- C#, .NET 8 and ASP.NET Core MVC.
- ASP.NET Core Identity and EF Core 8.0.31.
- Microsoft SQL Server.
- Razor views, Tag Helpers, Bootstrap, HTML and CSS.
- jQuery Validation and Unobtrusive Validation.
- xUnit, SQLite and Coverlet for automated testing.

```text
FleetLog.sln
FleetLog/
├── Areas/Admin/          Administrator controllers and views
├── Controllers/          MVC request handling
├── Data/
│   ├── Enums/
│   ├── Migrations/
│   └── Models/
├── Services/             Business rules, queries and seeders
├── ViewModels/           Form inputs and view data
├── Views/                Razor views and shared layouts
├── wwwroot/              Static assets
└── Program.cs            Dependency injection and middleware
FleetLog.Tests/           Automated tests
COVERAGE.md               Measured coverage and scope
SECURITY-CHECKS.md        Manual validation and security checks
WORKFLOW-CHECKS.md        Workflow and browser rehearsal
```

## Setup

### Prerequisites

- .NET 8 SDK and Git.
- A running Microsoft SQL Server instance.
- EF Core CLI 8.0.31.

SQL Server may be local, remote or in a configured Docker container.
The repository does not provision the database server automatically.

### Clone and restore

```bash
git clone https://github.com/Kalomakato/FleetLog.git
cd FleetLog
dotnet restore FleetLog.sln
```

Run subsequent commands from this repository root.

### EF Core CLI

Install if needed:

```bash
dotnet tool install --global dotnet-ef --version 8.0.31
```

For an existing installation, use the update command where appropriate:

```bash
dotnet tool update --global dotnet-ef --version 8.0.31
dotnet ef --version
```

If an incompatible newer global version is installed, use a separate tool
folder instead of changing it:

```bash
dotnet tool install dotnet-ef --version 8.0.31 --tool-path ./ef-tools
```

Invoke that installation as `./ef-tools/dotnet-ef` on macOS/Linux or
`.\ef-tools\dotnet-ef.exe` on Windows. Do not commit generated tool files.

When using the separate tool installation on Windows, run migrations
from the repository root with:

При отделна инсталация на инструмента в Windows изпълнете миграциите
от основната папка на хранилището чрез:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:DOTNET_ENVIRONMENT = "Development"
.\ef-tools\dotnet-ef.exe database update --project FleetLog/FleetLog.csproj --startup-project FleetLog/FleetLog.csproj
```

Configure the database connection first, as described below.
Първо настройте връзката с базата данни, както е описано по-долу.

### Database connection

The project already has a User Secrets ID.
Configure ConnectionStrings:DefaultConnection outside source control.

The following command contains placeholders, not usable credentials:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" 'Server=localhost,1433;Database=FleetLog;User Id=YOUR_SQL_USER;Password=YOUR_SQL_PASSWORD;Encrypt=True;TrustServerCertificate=True;' --project FleetLog/FleetLog.csproj
```

Use values appropriate to your SQL Server instance. Avoid exposing actual
credentials in shared terminals, screenshots, shell history or commits.

TrustServerCertificate=True is intended for local development with a
self-signed certificate. Deployment requires appropriate certificate configuration.

On Windows with SQL Server LocalDB installed, Windows authentication
can be used instead:

```powershell
sqllocaldb start MSSQLLocalDB
dotnet user-secrets set "ConnectionStrings:DefaultConnection" 'Server=(localdb)\MSSQLLocalDB;Database=FleetLogInstallCheck;Trusted_Connection=True;TrustServerCertificate=True;' --project FleetLog/FleetLog.csproj
```

Clones share the project's User Secrets ID for the same operating-system
account. Changing these settings can therefore affect another local clone.

### Apply migrations

Start SQL Server first, then apply all existing migrations.

macOS/Linux:

```bash
export ASPNETCORE_ENVIRONMENT=Development
dotnet ef database update --project FleetLog/FleetLog.csproj --startup-project FleetLog/FleetLog.csproj
```

Windows PowerShell:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef database update --project FleetLog/FleetLog.csproj --startup-project FleetLog/FleetLog.csproj
```

If DOTNET_ENVIRONMENT is already set, ensure it also selects Development.

Development loads local User Secrets. The SQL account needs sufficient
permissions to apply the migrations. Do not create a new migration just
to install the application.

Application startup does not apply migrations automatically.

### Build and run

```bash
dotnet build FleetLog.sln
dotnet run --project FleetLog/FleetLog.csproj --launch-profile http
```

Open [http://localhost:5185](http://localhost:5185).
Keep the terminal running; press Ctrl+C to stop the application.

For HTTPS:

```bash
dotnet dev-certs https --trust
dotnet run --project FleetLog/FleetLog.csproj --launch-profile https
```

Open [https://localhost:7103](https://localhost:7103).

Both supplied profiles use Development.
Deployment must supply its own configuration; development administrator
and demo seeders do not run outside Development.

### Configuration keys

| Key | Purpose |
| --- | --- |
| ConnectionStrings:DefaultConnection | SQL Server connection string. |
| ConnectionStrings__DefaultConnection | Environment-variable equivalent. |
| DevelopmentAdmin:Email | Development administrator email. |
| DevelopmentAdmin:Password | Development administrator password. |
| DevelopmentDemo:Enabled | Enables demo seeding when true. |
| DevelopmentDemo:Password | Shared password chosen locally for the three demo drivers. |

## Development access and seed data

There are no published or default passwords.

Choose passwords with at least eight characters, including uppercase and
lowercase Latin letters, a digit and a special character.

Configure both administrator settings together.
For example, set the administrator email:

```bash
dotnet user-secrets set "DevelopmentAdmin:Email" "fleetlog.admin@example.com" --project FleetLog/FleetLog.csproj
```

On macOS with zsh, enter and save the administrator password without
placing its literal value in the command history:

```zsh
read -s "fleetlogAdminPassword?Enter administrator password: "
```

```zsh
if [[ -n "${fleetlogAdminPassword//[[:space:]]/}" ]]; then
  dotnet user-secrets set "DevelopmentAdmin:Password" "$fleetlogAdminPassword" --project FleetLog/FleetLog.csproj >/dev/null
else
  echo "No password entered; nothing saved."
fi
unset fleetlogAdminPassword
```

To configure the demo driver password, use the same process:

```zsh
read -s "fleetlogDemoPassword?Enter demo driver password: "
```

```zsh
if [[ -n "${fleetlogDemoPassword//[[:space:]]/}" ]]; then
  dotnet user-secrets set "DevelopmentDemo:Password" "$fleetlogDemoPassword" --project FleetLog/FleetLog.csproj >/dev/null
else
  echo "No password entered; nothing saved."
fi
unset fleetlogDemoPassword
```

### Windows PowerShell: configure passwords privately

The preceding hidden-input commands are for zsh. On Windows PowerShell,
use the following process from the repository root.

For the administrator, first configure DevelopmentAdmin:Email as shown
above. Configure its password with:

```powershell
$fleetlogSecretKey = "DevelopmentAdmin:Password"
```

For the demo drivers, use this key instead:

```powershell
$fleetlogSecretKey = "DevelopmentDemo:Password"
```

Choose one key at a time, then enter the corresponding password privately:

```powershell
$fleetlogSecurePassword = Read-Host "Enter the chosen password" -AsSecureString
```

Save it without displaying it:

```powershell
try {
    $fleetlogPlainPassword = [System.Net.NetworkCredential]::new("", $fleetlogSecurePassword).Password
    if ([string]::IsNullOrWhiteSpace($fleetlogPlainPassword)) {
        throw "No password entered."
    }

    dotnet user-secrets set "$fleetlogSecretKey" "$fleetlogPlainPassword" --project FleetLog/FleetLog.csproj > $null
    if ($LASTEXITCODE -ne 0) {
        throw "Could not save the password."
    }

    Write-Host "Password saved."
}
finally {
    Remove-Variable fleetlogPlainPassword, fleetlogSecurePassword, fleetlogSecretKey -ErrorAction SilentlyContinue
}
```

Repeat with the other key if configuring both administrator and demo access.
Keep the passwords private. These commands save settings in User Secrets,
not in tracked project files.

After successfully setting the demo password, enable seeding:

```bash
dotnet user-secrets set "DevelopmentDemo:Enabled" "true" --project FleetLog/FleetLog.csproj
```

Restart the application in Development.

### Initial demonstration fleet

| Account | Initial current assignment |
| --- | --- |
| demo.driver1@example.com | CB8001TT |
| demo.driver2@example.com | CB8002TT |
| demo.driver3@example.com | None, demonstrating the empty state. |

Demo drivers receive the User role. Administrator access uses the
separately configured administrator credentials.

The initial seed creates:

- Three driver accounts and three driver profiles.
- Twelve vehicles, CB8001TT through CB8012TT; the last is inactive.
- Two open assignments and one past assignment.
- Twelve fuel entries and twelve repairs.

Administrator search for CB80 demonstrates pagination across multiple pages.

Dates are relative to the first creation of each demo vehicle.
Existing demo vehicles are identified by VIN and skipped on subsequent
starts. Their history, mileage, dates and assignments are not reset.

Seeders do not reset existing account passwords. A mismatch between the
configured and existing account password causes an explanatory startup failure.

Two consecutive starts were checked without duplicate demo records.
These counts and assignments describe the initial seed; subsequent user
actions change them. The workflow rehearsal later assigned CB8003TT to
demo.driver3@example.com and added fuel and repair records.

Disable demo seeding with:

```bash
dotnet user-secrets set "DevelopmentDemo:Enabled" "false" --project FleetLog/FleetLog.csproj
```

This does not delete records or disable existing accounts.

## Tests and measured coverage

Run automated tests:

```bash
dotnet test FleetLog.sln
```

Collect coverage:

```bash
dotnet test FleetLog.sln --collect:"XPlat Code Coverage" --results-directory ./TestResults
```

Measured on 1 December 2026:

| Measure | Result |
| --- | --- |
| Tests | 111 passed, 0 failed, 0 skipped |
| Eight business-logic services | 300/311 executable lines: 96.46% |
| All reported files in Services | 300/597 executable lines: 50.25% |

The business-logic scope includes DriverService, DriverVehicleService,
FuelEntryService, MileageRules, RepairService, VehicleAccessService,
VehicleAssignmentService and VehicleService.

Startup/development seeders and BulgarianIdentityErrorDescriber are
excluded from that business-logic total, but remain in the full report.

See [COVERAGE.md](COVERAGE.md) for file-level results, methodology,
historical baselines and limitations.

Line coverage is not branch coverage. SQLite tests do not establish
SQL Server-specific exception or concurrency behavior.
Manual checks do not contribute to these percentages.

## Recorded manual verification

- Required fields with and without client validation.
- Anti-forgery rejection, database unique indexes and parameterized search.
- Escaped repair descriptions containing HTML.
- Custom Bulgarian 404 and 500 pages outside Development.
- Demo seeding without duplication across two starts.
- Administrator assignment followed by driver fuel and repair submissions.
- Records, calculated totals and mileage preserved after application restart.
- Chrome and Firefox navigation and forms at normal and narrow widths.

Safari and Edge were explicitly skipped during the 3 December rehearsal.
Narrow checks used resized desktop windows, not physical mobile devices.

See [WORKFLOW-CHECKS.md](WORKFLOW-CHECKS.md) and
[SECURITY-CHECKS.md](SECURITY-CHECKS.md).

A fresh-clone installation was also checked on a separate Windows laptop
with LocalDB on 23 October 2026. A decimal-validation regional-settings
issue was fixed in commit 6772efd. This historical installation check
predates the later Identity, assignment and access-control features;
it is not a fresh-install verification of the current revision.

## Current limitations

- Fuel and repair entries cannot be edited or deleted.
- Historical entries below the current vehicle mileage are rejected.
- Driver access is based on current assignments, not former assignments.
- Release sets an assignment end date; it does not erase its history.
- Cross-browser verification is incomplete.
- SQL Server-specific concurrency and exception paths are not fully tested.

Screenshots are optional and are not required to follow the setup.

---

# Български

## Предназначение

FleetLog е ASP.NET Core MVC приложение за управление на служебни
автомобили в общини и предприятия.

То свързва автомобили, шофьори, назначения, зареждания и ремонти.
Интерфейсът е на български език. Разстоянията са в километри,
а количествата гориво — в литри.

Документацията е обновена на 3 декември 2026 г.

## Роли и достъп

| Роля | Достъп |
| --- | --- |
| Посетител | Публични страници, регистрация и вход. |
| User | Свързан активен шофьор вижда текущо назначените активни автомобили, историята им и може да добавя зареждания и ремонти. |
| Administrator | Управление на автопарка, шофьорите, назначенията и достъп до записите за автомобилите. |

Публичната регистрация не предоставя администраторски права.
Профилът трябва да бъде свързан с шофьор и да има текущо назначение,
за да се показват автомобили в „Моите автомобили“.

Достъпът зависи от вписания потребител, активния статус на шофьора
и автомобила и периода на назначението. Крайната дата е включена.

## Основни работни процеси

### Администратор

1. Настройва администратор за разработка или влиза със съществуващ профил.
2. Добавя автомобили и регистрира или избира потребителски профили.
3. Свързва потребителите с профили на шофьори.
4. Назначава активен автомобил на активен шофьор.
5. Преглежда назначенията и задава крайна дата при освобождаване.

Назначенията за един автомобил не могат да се припокриват.
Ново назначение е възможно от деня след предходната крайна дата.
Освобождаването запазва историята.

### Шофьор

1. Влиза в профила си и отваря „Моите автомобили“.
2. Избира текущо назначен автомобил.
3. Преглежда данните, зарежданията и ремонтите.
4. Добавя зареждане или ремонт с валидна дата и километраж.
5. Проверява новия запис и обновения километраж.

Сървърът проверява достъпа отново при изпращане на формата.
Променен скрит идентификатор или прекратен достъп не дават право
за създаване на запис за автомобила.

## Функционалности

- Администраторски списък с търсене по регистрационен номер и странициране.
- Стабилна подредба по регистрационен номер и идентификатор.
- Запазване на търсенето при преминаване между страниците.
- Добавяне, редактиране и защитено изтриване на автомобили.
- Уникални регистрационни номера и VIN.
- Шофьорски профили, свързани с потребителски акаунти.
- Назначаване, проверка за припокриване и освобождаване с история.
- Филтриране на автомобилите според вписания шофьор.
- Съобщения при липса на назначения или записи.
- Истории на зарежданията и ремонтите с най-новите записи първо.
- Автоматично обновяване на километража при успешно записване.
- Българска валидация и собствени страници за грешки 404 и 500.
- Адаптивни форми, навигация и таблици с превъртане.

Автомобилите със свързани записи са защитени от изтриване.
Зарежданията и ремонтите могат да се добавят и преглеждат;
редактиране и изтриване не са включени.

## Архитектура и отговорности

Приложението използва MVC, внедряване на зависимости и EF Core.

- Контролерите обработват заявки, права, валидация и отговори.
- View моделите описват входните данни и съдържанието на изгледите.
- Услугите съдържат бизнес правила и многократно използвани заявки.
- FleetLogDbContext управлява домейн данните и Identity.
- Razor изгледите и Tag Helpers изграждат интерфейса.
- Областта Admin групира екраните за шофьори и назначения.

Домейн моделите са Vehicle, Driver, VehicleAssignment, FuelEntry и Repair.
Identity предоставя моделите за потребители и роли.

Назначенията свързват шофьори и автомобили за определен период.
Зарежданията и ремонтите принадлежат на автомобила, така че историята
се запазва при смяна на шофьора.

Част от заявките в контролерите използват FleetLogDbContext директно.
Няма отделен repository слой над EF Core.

| Компонент | Отговорност |
| --- | --- |
| VehicleService | Търсене, странициране, проверки за дублиране и история на зарежданията и ремонтите. |
| DriverService | Валидация и създаване на шофьори; предотвратяване на повторно свързване на акаунт. |
| VehicleAssignmentService | Дати, участници, припокриване и освобождаване на назначения. |
| DriverVehicleService | Текущите активни автомобили на вписания шофьор. |
| VehicleAccessService | Проверка на правото за достъп до автомобил. |
| FuelEntryService | Дата, километраж, запис на зареждане и обновяване на автомобила. |
| RepairService | Дата, километраж, нормализиране на текст, запис на ремонт и обновяване на автомобила. |
| MileageRules | Общо правило за километраж, равен на или над текущия. |
| IdentitySeeder | Създаване на необходимите роли. |
| DevelopmentAdminSeeder | Администратор за разработка чрез частни настройки. |
| DevelopmentDemoSeeder | Демонстрационни профили и данни. |
| BulgarianIdentityErrorDescriber | Български съобщения за грешки на Identity. |

Структурата на папките е показана в английската секция.
FleetLog.Tests съдържа автоматизираните тестове, а отделните Markdown
отчети документират покритието и ръчните проверки.

## Проектни решения

- Правата се проверяват на сървъра; скриването на бутони не е защита.
- Крайната дата на назначението е включена в периода.
- Операциите по назначения използват serializable транзакции.
- Освобождаването запазва историческия запис.
- Зареждането или ремонтът и новият километраж се записват заедно чрез EF Core.
- Километражът не може да намалява; равна стойност е допустима.
- Допълнителното сортиране по ID осигурява детерминирана подредба.
- При подходящите заявки само за четене се използва AsNoTracking.
- Демонстрационното зареждане е отделено от бизнес услугите.
- Приложението използва SQL Server, а изолираните тестове — SQLite.

Транзакциите и тестовете не доказват поведението при всички възможни
конкурентни заявки в реална среда.

## Валидация и сигурност

- Клиентската валидация предоставя незабавна обратна връзка.
- Сървърната валидация обработва и заявки, заобикалящи браузърните проверки.
- Услугите отхвърлят бъдещи дати, по-нисък километраж и конфликтни назначения.
- Уникални индекси защитават регистрационните номера, VIN и връзката с акаунт.
- Външните ключове защитават връзките между записите.
- Identity управлява удостоверяването и ролите.
- Формите, променящи данни, използват anti-forgery защита.
- Достъпът се проверява за данните, историята и добавянето на записи.

Проверената SQL заявка за търсене използва параметри за текста
и страницирането. HTML в описание на ремонт се показваше като
екраниран текст, без изпълнение като код.

Извън Development неочакваните грешки използват българска страница.
Страниците 404 и 500 са проверени локално с правилните HTTP кодове
и без видима следа на стека. Временният тестов endpoint е премахнат.

Подробности: [SECURITY-CHECKS.md](SECURITY-CHECKS.md).
Това не представлява пълен одит на сигурността.

## Технологии и настройване

Използват се .NET 8, ASP.NET Core MVC и Identity, EF Core 8.0.31,
SQL Server, Razor, Bootstrap, jQuery Validation, xUnit, SQLite и Coverlet.

Необходими са .NET 8 SDK, Git, работещ SQL Server и EF Core CLI 8.0.31.
SQL Server може да е локален, отдалечен или в конфигуриран Docker контейнер.
Хранилището не го инсталира автоматично.

### Клониране и инструменти

```bash
git clone https://github.com/Kalomakato/FleetLog.git
cd FleetLog
dotnet restore FleetLog.sln
dotnet tool install --global dotnet-ef --version 8.0.31
```

Последната команда е за липсващ инструмент.
При съществуваща инсталация използвайте подходящата команда за обновяване
или отделна папка за инструментите, както е описано в английската секция.

Всички команди се изпълняват от основната папка на хранилището.

### Връзка с базата данни

Проектът има конфигуриран User Secrets ID.
Настройте ConnectionStrings:DefaultConnection извън Git.

Примерът съдържа заместители, а не реални данни за достъп:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" 'Server=localhost,1433;Database=FleetLog;User Id=YOUR_SQL_USER;Password=YOUR_SQL_PASSWORD;Encrypt=True;TrustServerCertificate=True;' --project FleetLog/FleetLog.csproj
```

Не публикувайте реални пароли в команди, история на терминала,
снимки или commits. TrustServerCertificate=True е за локална разработка;
при внедряване е нужна подходяща конфигурация на сертификатите.

За Windows с инсталиран LocalDB:

```powershell
sqllocaldb start MSSQLLocalDB
dotnet user-secrets set "ConnectionStrings:DefaultConnection" 'Server=(localdb)\MSSQLLocalDB;Database=FleetLogInstallCheck;Trusted_Connection=True;TrustServerCertificate=True;' --project FleetLog/FleetLog.csproj
```

Копията на проекта споделят User Secrets ID за един и същ потребител
на операционната система. Промяна на настройка може да засегне друго копие.

### Миграции и стартиране

Първо стартирайте SQL Server.

macOS/Linux:

```bash
export ASPNETCORE_ENVIRONMENT=Development
dotnet ef database update --project FleetLog/FleetLog.csproj --startup-project FleetLog/FleetLog.csproj
```

Windows PowerShell:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef database update --project FleetLog/FleetLog.csproj --startup-project FleetLog/FleetLog.csproj
```

Ако DOTNET_ENVIRONMENT вече е зададена, тя също трябва да избира Development.

Прилагат се всички съществуващи миграции. Не създавайте нова миграция
само за инсталиране. Приложението не ги прилага автоматично при старт.

```bash
dotnet build FleetLog.sln
dotnet run --project FleetLog/FleetLog.csproj --launch-profile http
```

Отворете [http://localhost:5185](http://localhost:5185).
За спиране използвайте Ctrl+C.

За HTTPS:

```bash
dotnet dev-certs https --trust
dotnet run --project FleetLog/FleetLog.csproj --launch-profile https
```

Отворете [https://localhost:7103](https://localhost:7103).

Профилите използват Development и зареждат локалните User Secrets.
При внедряване се предоставя отделна конфигурация.
Еквивалентът на низа за връзка като променлива на средата е
ConnectionStrings__DefaultConnection.

## Администратор и демонстрационни данни

Няма публикувани пароли или пароли по подразбиране.

Настройте чрез User Secrets:

| Настройка | Предназначение |
| --- | --- |
| DevelopmentAdmin:Email | Имейл на администратора за разработка. |
| DevelopmentAdmin:Password | Неговата парола; настройва се заедно с имейла. |
| DevelopmentDemo:Enabled | Включва демо зареждането при true. |
| DevelopmentDemo:Password | Локално избрана обща парола за трите демо шофьора. |

Паролите трябва да имат поне осем символа, главна и малка латинска буква,
цифра и специален символ.

В английската секция са дадени отделни инструкции за macOS със zsh
и за Windows PowerShell. Използвайте командите за вашата среда.

В PowerShell изберете DevelopmentAdmin:Password за администратора
или DevelopmentDemo:Password за демо шофьорите. След това въведете
паролата чрез Read-Host с -AsSecureString и изпълнете блока за записване.
Настройвайте по един ключ наведнъж. За администратора предварително
задайте и DevelopmentAdmin:Email.

Паролите се записват в User Secrets, а не в проследявани файлове.
Не ги включвайте в снимки, документация или commits.

След успешно задаване на демо паролата:

```bash
dotnet user-secrets set "DevelopmentDemo:Enabled" "true" --project FleetLog/FleetLog.csproj
```

Рестартирайте приложението в Development след прилагане на миграциите.

### Първоначален набор

| Профил | Първоначално текущо назначение |
| --- | --- |
| demo.driver1@example.com | CB8001TT |
| demo.driver2@example.com | CB8002TT |
| demo.driver3@example.com | Няма; показва празното състояние. |

Демо шофьорите получават само роля User.
Администраторът използва отделните DevelopmentAdmin настройки.

Създават се три акаунта и три шофьора, дванадесет автомобила
CB8001TT–CB8012TT, две отворени и едно минало назначение,
дванадесет зареждания и дванадесет ремонта.
Последният автомобил е неактивен.

Търсене по CB80 като администратор демонстрира повече от една страница.

Датите са спрямо първото създаване на автомобила.
Съществуващите демо автомобили се разпознават по VIN и се пропускат.
Историята, километражът и назначенията не се презаписват.

Паролите не се сменят автоматично. Несъответствие между конфигурираната
парола и съществуващия профил води до обяснителна грешка при стартиране.

Две последователни стартирания са проверени без дублиране.
Посочените назначения и бройки описват първоначалното състояние.
По-късните действия ги променят: при проверката на работния процес
CB8003TT беше назначен на demo.driver3@example.com и получи нови записи.

Изключване на демо зареждането:

```bash
dotnet user-secrets set "DevelopmentDemo:Enabled" "false" --project FleetLog/FleetLog.csproj
```

Това не изтрива данните и не деактивира профилите.
Демо и администраторското зареждане не работят извън Development.

## Тестове и измерено покритие

```bash
dotnet test FleetLog.sln
```

Събиране на покритие:

```bash
dotnet test FleetLog.sln --collect:"XPlat Code Coverage" --results-directory ./TestResults
```

Измерено на 1 декември 2026 г.:

| Показател | Резултат |
| --- | --- |
| Тестове | 111 успешни, 0 неуспешни, 0 пропуснати |
| Осем услуги с бизнес логика | 300/311 изпълними реда: 96.46% |
| Всички отчетени файлове в Services | 300/597 изпълними реда: 50.25% |

Бизнес обхватът включва DriverService, DriverVehicleService,
FuelEntryService, MileageRules, RepairService, VehicleAccessService,
VehicleAssignmentService и VehicleService.

Seeders и BulgarianIdentityErrorDescriber не участват в този бизнес
процент, но остават в пълния отчет.

[COVERAGE.md](COVERAGE.md) съдържа резултатите по файлове, методиката
и ограниченията. Покритието на редовете не е покритие на разклоненията.
SQLite тестовете не доказват специфичното поведение на SQL Server
при изключения и конкурентни заявки. Ръчните проверки не участват в процента.

## Документирани ръчни проверки

- Задължителни полета с включена и заобиколена клиентска валидация.
- Anti-forgery защита, уникални индекси и параметризирано търсене.
- Екранирани описания на ремонти, съдържащи HTML.
- Български страници 404 и 500 извън Development.
- Повторно демо зареждане без дублиране.
- Назначаване от администратор и добавяне на записи от шофьора.
- Запазване на записи, изчислени общи стойности и километраж след рестарт.
- Навигация и форми в Chrome и Firefox при нормална и малка ширина.

Safari и Edge са изрично пропуснати при проверката на 3 декември.
Използвани са стеснени настолни прозорци, а не физически мобилни устройства.

Подробности:
[WORKFLOW-CHECKS.md](WORKFLOW-CHECKS.md) и
[SECURITY-CHECKS.md](SECURITY-CHECKS.md).

На 23 октомври 2026 г. е проверено ново клониране на отделен Windows
лаптоп с LocalDB. Проблем с регионалните настройки при десетична
валидация е отстранен с commit 6772efd. Тази историческа проверка
предхожда Identity, назначенията и по-късните ограничения на достъпа.
Тя не доказва инсталиране на текущата версия от нулата.

## Ограничения

- Зарежданията и ремонтите не могат да се редактират или изтриват.
- Исторически записи под текущия километраж се отхвърлят.
- Достъпът на шофьора зависи от текущите, а не от миналите назначения.
- Освобождаването задава крайна дата и запазва историята.
- Проверката на всички браузъри не е завършена.
- Специфичните за SQL Server конкурентни сценарии и изключения
  не са напълно покрити с тестове.

Снимките на екрана са незадължителни за настройването и използването.
## Fresh Windows installation check — 5 December 2026

A fresh clone was tested in a new folder against a newly created
LocalDB database named FleetLogFreshCheck20261205.

- Dependency restore succeeded.
- EF Core CLI 8.0.31 was installed separately from the global 10.0.9 tool.
- All three existing migrations completed successfully.
- Demo seeding and sign-in as demo.driver1@example.com succeeded.
- A fuel entry for CB8001TT saved with 20.50 litres, cost 55.25
  and mileage 31100.
- The history displayed the decimal values as 20,50 and 55,25
  under the Windows regional formatting.
- No tracked files changed in the Windows clone.
  Only the locally installed ef-tools folder was untracked.

The check exposed missing PowerShell password-configuration instructions.
These were added to this README. Passwords were stored in User Secrets;
no local credentials or generated tools were committed.

This check verified driver sign-in and a saved decimal fuel entry.
Administrator sign-in and persistence after restarting were not
separately verified during this Windows session.

## Проверка на нова Windows инсталация — 5 декември 2026 г.

Ново клониране в отделна папка беше проверено с новосъздадена
LocalDB база FleetLogFreshCheck20261205.

- Зависимостите бяха възстановени успешно.
- EF Core CLI 8.0.31 беше инсталиран отделно от глобалния инструмент 10.0.9.
- Трите съществуващи миграции преминаха успешно.
- Демо зареждането и входът с demo.driver1@example.com бяха успешни.
- За CB8001TT беше записано зареждане с 20.50 литра, стойност 55.25
  и километраж 31100.
- Историята показваше десетичните стойности като 20,50 и 55,25
  според регионалното форматиране на Windows.
- Нямаше промени в проследяваните файлове на Windows копието.
  Единствено локалната папка ef-tools беше непроследявана.

Проверката установи липсващи инструкции за задаване на пароли
в PowerShell. Те са добавени в този README. Паролите са съхранени
в User Secrets; локални данни за достъп и генерирани инструменти
не са включени в Git.

Проверени са входът на шофьор и записването на зареждане с десетични
стойности. Входът на администратор и запазването след рестартиране
не са проверявани отделно в тази Windows сесия.

## Release audit / Одит преди предаване

See [RELEASE-AUDIT.md](RELEASE-AUDIT.md) for the structural checks,
Release build and test results, and remaining verification items.

Вижте [RELEASE-AUDIT.md](RELEASE-AUDIT.md) за проверките на структурата,
Release компилацията, тестовете и оставащите проверки.