# Домашняя работа № 10

Работа выполнена поверх исходного проекта домашней работы № 9. Существующие контроллеры, маршруты, статические файлы, ORM и шаблоны сохранены; функциональность № 10 добавлена отдельными контроллерами и сервисом.

## Новые маршруты

- `GET /cookie/set` — установить `testCookie`.
- `GET /cookie/get` — получить `testCookie` в JSON.
- `GET /cookie/delete` — удалить `testCookie`.
- `POST /auth/login` — вход (форма или JSON: `login=student`, `password=test123`).
- `POST /auth/logout` — завершить сеанс.
- `GET /user/profile` — защищённый маршрут, требует действующую cookie `sessionId`.

Учитывайте префикс сервера из `settings.json` (по умолчанию `/connection`), например `/connection/auth/login`.

## Тесты

MSTest-проект находится в `MiniHttpServer.Framework.UnitTests`. Запуск из каталога решения:

```bash
dotnet test MiniHttpServer.slnx
```

Логин и пароль `student/test123` предназначены только для локальной учебной демонстрации.
