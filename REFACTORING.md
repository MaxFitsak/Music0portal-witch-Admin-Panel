# Переход с трёхслойной архитектуры на Clean Architecture

## Что куда переехало

| Было | Стало |
|---|---|
| `Domain/Entities` | `Domain/Entities` (без изменений) |
| `Domain/Intrefaces` (`IRepository<T>`, `IUnitOfWork`) | `Application/Abstractions`: отдельные `IUserRepository`, `ITrackRepository`, `IGenreRepository`, `IUnitOfWork` |
| `Domain/EF`, `Domain/Repositories`, `Domain/Migrations` | `Infrastructure/Persistence` (`AppDbContext`, `Repositories`, `Migrations`) |
| `Aplication/Infrastructure/*` (DI-расширения) | `Application/DependencyInjection.cs` и `Infrastructure/DependencyInjection.cs` |
| `BCrypt` прямо в `AuthService` | `IPasswordHasher` (Application) и `BCryptPasswordHasher` (Infrastructure) |
| Запись файлов и `WebRootPath` в `MusicService` | `IFileStorage` (Application) и `LocalFileStorage` (Infrastructure) |
| `Aplication` (опечатка) | `Application` |
| `Web/Models/*` (мёртвые дубли сущностей) | удалены |
| Контроллеры админки с `DbContext` напрямую | контроллеры → `I*AdminService` → репозитории |

## Что изменилось по сути

* **Domain** не имеет зависимостей: из `Domain.csproj` убраны пакеты EF Core.
* **Application** не знает про EF Core, BCrypt и файловую систему; в нём остались только интерфейсы и бизнес-логика.
* **Представления и контроллеры** работают с DTO (`TrackDto`, `GenreDto`, `HomeIndexResultDto`), а не с сущностями. `ViewBag` на главной заменён типизированной моделью.
* **Репозитории** получили методы под сценарии. Главная страница больше не загружает все треки в память: фильтр, сортировка и пагинация выполняются в БД.
* `LoginAsync` возвращает `AuthenticatedUserDto`, а не сущность с хешем пароля.
* `DbContext` реализует `IUnitOfWork`, отдельный `EfUnitOfWork` не нужен.
* Сервисы регистрируются одним вызовом: `AddApplication()` и `AddInfrastructure(...)`. Дубли в `Program.cs` убраны.

## Отличия в поведении (проверьте)

1. **Поиск по названию** сопоставляется в памяти только по колонкам `Id` и `Title`, потому что SQLite приводит к нижнему регистру лишь ASCII. Выборка, сортировка и пагинация остаются в БД.
2. **Сортировка по названию и исполнителю** теперь делается в SQLite (бинарное сравнение), а не в .NET. Порядок строк с разным регистром может отличаться.
3. **Загрузка трека:** владелец ищется по email, нику или имени. Раньше `Get(nickname)` искал по колонке Email, то есть фактически работал только email.
4. **AdminPanel:**
   * удалены `PUT`/`POST` для `User` и `Track`: они принимали сырую сущность, включая пароль, и админка ими не пользуется;
   * ответы больше не содержат поле `Password`;
   * `PUT /api/Genre/{id}` принимает `GenreInputDto`.
5. **Строка подключения** теперь `Data Source=../music.db` (было `/Users/f1opl/...`).
6. `Views/Home/index.cshtml` переименован в `Index.cshtml`, чтобы работало на Linux.
7. Удалены неиспользуемые `ValidationException`, `SoccerContextExtensions`, маппинг `User → AuthDTO` (копировал хеш пароля).

## Не проверялось

Проект собран без `dotnet` SDK, поэтому **компиляция и запуск не проверялись**. Статически проверено только:
направление зависимостей, отсутствие старых namespace и разрешимость `using`.

Первые шаги на вашей машине:

```bash
dotnet build
dotnet ef migrations list --project Infrastructure --startup-project MaksymMusic
# проверка, что модель совпадает со снимком: Up/Down новой миграции должны быть пустыми
dotnet ef migrations add Check --project Infrastructure --startup-project MaksymMusic --output-dir Persistence/Migrations
dotnet ef migrations remove --project Infrastructure --startup-project MaksymMusic
```

Файлы `wwwroot/uploads/*` в архив не включены. Скопируйте их из старого проекта, иначе ссылки на треки и обложки в `music.db` не откроются.

## Дальнейшие шаги (не делались)

* `[Authorize]` и проверка роли Musician на `Music/Upload`: сейчас POST доступен всем.
* Авторизация в AdminPanel и ограничение CORS (`AllowAnyOrigin`).
* Id пользователя в claims вместо поиска по имени и email.
* Белый список расширений при загрузке файлов.
* Тесты для сервисов Application (репозитории легко подменяются).
