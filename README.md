# Shop API

Бэкенд для платформы онлайн-курсов. Реализована аутентификация, каталог, покупка курсов и админ-панель. Проект построен на Clean Architecture.

## Стек
- ASP.NET Core 9 Web API
- Entity Framework Core 9 + PostgreSQL
- JWT Bearer, BCrypt
- Docker, docker-compose

## Запуск
Поднять приложение и базу данных:
```bash
docker-compose up --build
```

- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger
- Админ по умолчанию: admin@admin.com / admin123

## Эндпоинты
Для ролей User и Admin требуется заголовок `Authorization: Bearer <token>`.

| Группа | Методы | Роли | Описание |
|---|---|---|---|
| /api/auth | POST register, login; GET me | Public, User | Регистрация, логин, данные пользователя |
| /api/courses | GET /, GET /{id}; POST /{id}/purchase | Public, User | Каталог курсов и покупка |
| /api/user | GET/PUT profile; GET courses | User | Профиль и купленные курсы |
| /api/admin | CRUD курсов и уроков | Admin | Управление контентом |

## Конфигурация
Настройки БД и JWT находятся в `src/Shop.Api/appsettings.json`. В продакшене секреты необходимо выносить в переменные окружения.
