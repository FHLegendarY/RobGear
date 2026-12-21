# RobGear: сайт и API

Сайт RobGear, API аккаунтов и конфигурация Docker для Ubuntu VPS. ZIP с Windows-приложением выкладывается отдельно на VPS, не в Git.

**Stack:** ASP.NET 8 (Clean Architecture + CQRS/MediatR), PostgreSQL 16, Nginx, vanilla HTML/CSS/JS. All wrapped in Docker Compose.

## Quick start (dev, http)

```bash
cp .env.example .env
# edit .env if you want
docker compose up -d --build
```

## Password reset email

With an empty `SMTP_HOST`, the development Compose override captures recovery
messages in [Mailpit](http://127.0.0.1:8025/). Set `SMTP_HOST` and `SMTP_FROM`
in the local `.env` file to send via your provider in either Compose mode.
If the provider requires authentication, also set `SMTP_USER` and
`SMTP_PASSWORD` in that file.

Use `SMTP_SECURITY=StartTls` for explicit TLS (default port 587) or
`SMTP_SECURITY=SslOnConnect` for implicit TLS (default port 465).
Set `SMTP_PORT` when the provider uses another port. Recreate the API
container after changing `.env` so it receives the new settings.

## Развёртывание RobGear на хостинге

На Ubuntu VPS запускается **сайт и API**, а RobGear.exe устанавливается на Windows. Для VPS нужны Docker Engine и Docker Compose v2. Клонируйте https://github.com/FHLegendarY/RobGear.git и выполняйте команды из папки с файлом `docker-compose.prod.yml`.

1. Направьте DNS-запись домена на VPS. Откройте входящие TCP-порты 80 и 443 и проверьте, что их может занять Caddy.
2. Создайте серверный файл настроек.

   ```bash
   cp .env.prod.example .env.prod
   chmod 600 .env.prod
   ```

3. Впишите домен без `https://` в `SITE_DOMAIN`, почту и пароль администратора в `ADMIN_EMAIL` и `ADMIN_PASSWORD`, пароль приложения почты в `SMTP_PASSWORD`. Для `POSTGRES_PASSWORD` и `JWT_SECRET` используйте отдельные случайные значения. Например, выполните `openssl rand -hex 32` дважды.
4. Запустите сайт.

   ```bash
   docker compose --env-file .env.prod -f docker-compose.prod.yml up -d --build
   docker compose --env-file .env.prod -f docker-compose.prod.yml ps
   ```

На хост публикуются только **80/tcp (HTTP)** и **443/tcp (HTTPS)**. Порты API (5000) и PostgreSQL (5432) доступны только внутри Docker. Для тестовой установки на ПК порты 18080/15432/8025/15050 слушают только loopback после пересоздания dev-контейнеров. Не используйте dev-конфигурацию на VPS.

Caddy получает сертификат для домена автоматически и перенаправляет HTTP на HTTPS. Ссылки для восстановления пароля используют тот же домен. Для отправки писем хостингу нужен исходящий доступ к выбранному SMTP-серверу.

Для уже существующей установки проверьте прежнее имя проекта перед запуском: новое имя по умолчанию — robgear-prod; при необходимости сохраняйте прежнее имя через -p, чтобы Docker не создал пустой том вместо прежнего.

После запуска откройте главную и `/api/health` на HTTPS-домене. Проверьте регистрацию и восстановление пароля на тестовой почте.

На сервере автоматически создаётся новая база. Для переноса существующих аккаунтов и подписок нужен отдельный экспорт и импорт PostgreSQL. Храните резервные копии базы и тома `app_storage` с файлами каталога.

### Проверки перед публичным релизом

- Проверьте DNS, ответ HTTP с переходом на HTTPS и сертификат с внешней сети. Убедитесь, что /api/health возвращает 200 и PostgreSQL не опубликован на хост.
- Проверьте регистрацию, подтверждение email и сброс пароля на тестовом адресе с VPS. Не отправляйте реальные ключи и пароли в Git.
- Кнопка главной страницы скачивает `/downloads/RobGear-v0.4.307-Windows-x64.zip`. Перед обновлением сайта положите проверенный ZIP в `frontend/downloads/` на VPS. Не добавляйте архив в Git. После выкладки проверьте скачивание и вход в Windows-приложении через `https://robgear.shop`.
- Убедитесь, что права позволяют распространять встроенные изображения. Архив для скачивания должен содержать только готовое приложение и необходимые зависимости, без исходников или настроек аккаунта. Старые архивы и предыдущая история в этот репозиторий не перенесены.
