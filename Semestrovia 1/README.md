# Wiki настольной игры «Грешочки»

Учебный проект на C# с собственным HTTP-сервером `HttpListener`, MVC, собственной ORM, Repository, шаблонизатором и PostgreSQL.

## Функции
- Публичная Wiki: описание игры и правила на главной странице; каталог карт на отдельной странице.
- Админ-панель: авторизация и CRUD для описания игры, карт и правил.
- AJAX через `fetch()` используется только в админ-панели для входа и CRUD-операций.
- Клиентская и серверная валидация.

## Сущности
- `GameDescription` — описание игры.
- `GameCard` — карта.
- `GameRule` — раздел правил.
- `User` — администратор.

После запуска открыть `http://localhost:9999/connection/`. Админ-панель: `http://localhost:9999/connection/Wiki/admin.html`.

База PostgreSQL и начальные данные создаются скриптом `Database/OrisDb.sql` при первом создании тома. Для повторной инициализации можно выполнить `docker compose down -v`, затем `docker compose up --build` (удалит данные базы).

Данные демо-администратора:
- Логин: `admin`
- Пароль: `GreshkiAdmin2026!`

Для локального запуска без Docker требуется .NET 10 SDK и PostgreSQL. Строку подключения можно задать через `WIKI_CONNECTION_STRING`.

## Структура
- `Framework/` — HTTP-сервер, маршрутизация, результаты, авторизация.
- `HtmlTemplater/` — шаблонизатор из HomeWork_7.
- `MiniHttpServer.ORM/` — собственная ORM на Npgsql.
- `Models/` — четыре модели предметной области.
- `Repositories/` — доступ к данным.
- `Controllers/` — MVC-контроллеры.
- `Templates/` — HTML-шаблоны, обрабатываемые собственным шаблонизатором.
- `static/Wiki/` — отдельная папка сайта, CSS и JS.
- `Database/OrisDb.sql` — создание таблиц и начальное заполнение.

## Синтаксис шаблонизатора
Шаблоны Wiki используют синтаксис:

```html
<h1>${model.Title}</h1>
$if(model.HasRules)
  $foreach(model.Rules)
    <p>${item.Title}</p>
  $endforeach
$else
  <p>Правила пока не добавлены.</p>
$endif
```
