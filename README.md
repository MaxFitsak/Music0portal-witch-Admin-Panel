# Music-Portal

Музыкальный портал на ASP.NET Core (net10.0) в архитектуре Clean Architecture.

## Структура и направление зависимостей

```
Domain  ←  Application  ←  Infrastructure
                ↑                 ↑
                └──── MaksymMusic (Web), AdminPanel ────┘  (Infrastructure только в Program.cs)
```

| Проект | Содержимое | Зависит от |
|---|---|---|
| `Domain` | Сущности `User`, `Track`, `Genre`, `UserRole` | ничего |
| `Application` | Интерфейсы (`I*Repository`, `IUnitOfWork`, `IFileStorage`, `IPasswordHasher`), DTO, сервисы, AutoMapper-профиль | Domain |
| `Infrastructure` | `AppDbContext` (SQLite), репозитории, миграции, `BCryptPasswordHasher`, `LocalFileStorage` | Application |
| `MaksymMusic` | MVC-сайт: контроллеры, представления, локализация | Application (+ Infrastructure в `Program.cs`) |
| `AdminPanel` | Web API и `admin.html` | Application (+ Infrastructure в `Program.cs`) |

## Запуск

```bash
dotnet run --project MaksymMusic     # сайт
dotnet run --project AdminPanel      # админка (/admin.html, /scalar/v1)
```

Обе точки входа используют общую БД `music.db` в корне решения
(строка подключения `Data Source=../music.db`, путь считается от папки проекта).
Загруженные файлы лежат в `MaksymMusic/wwwroot/uploads/` (в git не попадают).

## Миграции

```bash
dotnet ef migrations add <Name> --project Infrastructure --startup-project MaksymMusic --output-dir Persistence/Migrations
dotnet ef database update      --project Infrastructure --startup-project MaksymMusic
```
# Music0portal-witch-Admin-Panel
# Music0portal-witch-Admin-Panel
