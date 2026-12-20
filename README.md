# URL Shortener

Простой API для создания коротких URL и сбора статистики по переходам

Демонстрация работы: https://shorturl.aloegames.com/

Swagger: https://shorturl.aloegames.com/swagger

## Возможности

- Создание коротких ссылок
- Редирект по короткому URL
- Сбор статистики переходов
- REST API
- PostgreSQL в качестве базы данных
- Swagger для демонстрации HTTP-запросов
- Запуск через Docker Compose

## Установка

```bash
git clone https://github.com/ryzij/URL-Shortener.git url-short
cd url-short
```

### Настройка окружения

```bash
cp .env.example .env
```

Пример `.env`:
```
# Укажите свои значения

# Postgres
POSTGRES_USER=app
POSTGRES_PASSWORD=app
POSTGRES_DB=appdb

# Auth
JWT_SECRET_KEY=mysecretkeyqwertyuiopasdfghjklzxcvbnm
JWT_EXPIRES=01:00:00

# Admin
ADMIN_USERNAME=admin
ADMIN_PASSWORD=admin
ADMIN_EMAIL=admin@example.com

# Cloudflare turnstile
CLOUDFLARE_TURNSTILE_ENABLED=true
CLOUDFLARE_TURNSTILE_SECRET_KEY=YOUR_SECRET_KEY

# Web server
USE_SWAGGER=true
USE_STATIC_FILES=true
```

### Настройка `docker-compose.yml`

```bash
cp docker-compose.example.yml docker-compose.yml
```

Пример `docker-compose.yml`:
```yml
services:
  api:
    build:
      context: .
      dockerfile: URL-Shortener/Dockerfile
    ports:
      - "5000:8080"
    depends_on:
      - db
    environment:
      ConnectionStrings__DefaultConnection: Host=db;Database=${POSTGRES_DB};Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD}
      AuthSettings__SecretKey: ${JWT_SECRET_KEY}
      AuthSettings__Expires: "${JWT_EXPIRES}"
      Admin__Username: ${ADMIN_USERNAME}
      Admin__Password: ${ADMIN_PASSWORD}
      Admin__Email: ${ADMIN_EMAIL}
      CloudflareTurnstileSettings__Enabled: ${CLOUDFLARE_TURNSTILE_ENABLED}
      CloudflareTurnstileSettings__SecretKey: ${CLOUDFLARE_TURNSTILE_SECRET_KEY}
      WebServerSettings__UseSwagger: ${USE_SWAGGER}
      WebServerSettings__UseStaticFiles: ${USE_STATIC_FILES}

  db:
    image: postgres:17
    restart: always
    environment:
      POSTGRES_USER: ${POSTGRES_USER}
      POSTGRES_PASSWORD: ${POSTGRES_PASSWORD}
      POSTGRES_DB: ${POSTGRES_DB}
    volumes:
      - pg_data:/var/lib/postgresql/data

volumes:
  pg_data:
```

### Настройка реверс-прокси

На примере Caddy

`/etc/caddy/Caddyfile`:

```
# главный сайт
example.com {
  reverse_proxy 127.0.0.1:5000
}

# домен для коротких url
exam.pl {
  @root path /
  # редирект на главный сайт, если после / нет шорт кода
  redir @root https://example.com{uri}

  # убираем /go из пути
  rewrite * /go{uri}
  reverse_proxy 127.0.0.1:5000
}
```

## Запуск

```bash
docker compose up --build -d
```

После запуска Swagger будет доступен по адресу:
http://localhost:5000/swagger
