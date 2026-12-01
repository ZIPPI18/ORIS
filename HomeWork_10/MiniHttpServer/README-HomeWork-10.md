# Домашняя работа № 10

## Новые маршруты

- `GET /cookie/set` — установить `testCookie`.
- `GET /cookie/get` — получить `testCookie` в JSON.
- `GET /cookie/delete` — удалить `testCookie`.
- `POST /auth/login` — вход (форма или JSON: `login=student`, `password=test123`).
- `POST /auth/logout` — завершить сеанс.
- `GET /user/profile` — защищённый маршрут, требует действующую cookie `sessionId`.

Логин и пароль `student/test123` 
