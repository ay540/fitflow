# Подключение PostgreSQL на Render

1. В Render создай `PostgreSQL` в том же workspace, где находится Web Service.
2. Открой Web Service → `Environment` → `Add Environment Variable`.
3. Добавь `DATABASE_URL` и вставь `Internal Database URL` из созданной базы.
4. Добавь `FITFLOW_ADMIN_EMAIL` и `FITFLOW_ADMIN_PASSWORD`.
5. Если сервис запускается не через Dockerfile, добавь переменную `DISABLE_HTTPS_REDIRECT=true`. Для Dockerfile она уже задана автоматически.
6. Сохрани изменения и выбери `Manual Deploy` → `Deploy latest commit`.
7. После deploy открой `https://<адрес-сервиса>/health`.

Ожидаемый ответ:

```json
{"status":"ok","database":"PostgreSQL","tables":14}
```

Не добавляй пароль PostgreSQL в GitHub и не отправляй его в чат. Render передаёт `DATABASE_URL` приложению как секретную переменную окружения.
