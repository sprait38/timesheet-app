# Timesheet App

Учёт трудозатрат по проектам: табель с фильтрами и пагинацией, отчёт по проектам с контролем бюджета, закрытие/открытие периодов.

## Стек

| Слой | Технологии |
|---|---|
| Backend | .NET 8, ASP.NET Core, MediatR (CQRS), FluentValidation, MongoDB.Driver |
| База данных | MongoDB 7.0 |
| Frontend | React 18, TypeScript, Vite 5, Zustand, React Hook Form + Yup, Axios |
| Тесты | xUnit, Moq (23 юнит-теста) |
| Инфраструктура | Docker, Docker Compose, nginx |

## Быстрый старт (всё в Docker)

```bash
docker compose up --build
```

- Frontend — http://localhost:3000
- API — http://localhost:5000
- Swagger UI — http://localhost:5000/swagger

Остановка:

```bash
docker compose down        # остановить
docker compose down -v     # остановить и удалить данные MongoDB
```

## Запуск для разработки

Бэкенд и Mongo в Docker, фронтенд — с hot-reload через Vite:

```bash
# 1. Поднять БД и API
docker compose up -d mongo backend

# 2. Запустить фронтенд
cd frontend
npm install
npm run dev
```

Vite на `http://localhost:3000` проксирует `/api` на `http://localhost:5000` (см. `frontend/vite.config.ts`).

> Порт 3000 занимает либо Vite, либо контейнер `frontend` — одновременно их запускать нельзя.

### Локально без Docker

Требуется .NET 8 SDK и MongoDB.

```bash
cd backend
dotnet run --project Timesheet.Api
```

Строку подключения можно переопределить переменными окружения:

```bash
MongoDb__ConnectionString="mongodb://localhost:27017"
MongoDb__DatabaseName="TimesheetDb"
```

## Тестовые данные

Загружаются автоматически при старте бэкенда (`DbInitializer`) — только если коллекции пусты, поэтому повторный запуск данные не дублирует.

- **Сотрудники:** Иванов И.И. (ставка 500 → 650 с 01.03.2026), Петров П.П. (ставка 400)
- **Проекты:** PRJ-001 «Проект Альфа» (бюджет 100 000), PRJ-002 «Проект Бета» (бюджет 200 000)
- **Записи:** 10 записей за январь–март 2026

Проверочный сценарий: в марте у Иванова ставка 650, поэтому 8 ч на проекте Альфа дают 5 200 ₽.

## API

Все ответы — JSON. Базовый путь — `/api`.

### Записи табеля

| Метод | Путь | Описание |
|---|---|---|
| `GET` | `/api/time-entries?year&month&employeeId&projectId&page&pageSize` | Список с фильтрами и пагинацией (сортировка по дате, затем по id) |
| `POST` | `/api/time-entries` | Создать запись |
| `PUT` | `/api/time-entries/{id}` | Обновить запись (требуется актуальный `version`) |
| `DELETE` | `/api/time-entries/{id}` | Удалить запись |

### Справочники

| Метод | Путь | Описание |
|---|---|---|
| `GET` | `/api/employees` | Список сотрудников |
| `PUT` | `/api/employees/{id}/rates` | Заменить ставки сотрудника |
| `GET` | `/api/projects` | Список проектов |

### Отчёты и периоды

| Метод | Путь | Описание |
|---|---|---|
| `GET` | `/api/reports/projects?year&month` | Отчёт по проектам: часы, стоимость, бюджет, процент освоения |
| `POST` | `/api/periods/close` | Закрыть период (`{"year": 2026, "month": 3}`) |
| `POST` | `/api/periods/open` | Открыть период |

Пример создания записи:

```bash
curl -X POST http://localhost:5000/api/time-entries \
  -H "Content-Type: application/json" \
  -d '{"employeeId":"e1","projectId":"p1","date":"2026-03-05","hours":8,"comment":"Разработка"}'
```

## Бизнес-правила

Проверяются на сервере (`TimeEntryPolicy`), дублируются на клиенте для быстрой валидации формы.

| Правило | Нарушение |
|---|---|
| Часы положительны и кратны 0.5 | `400` |
| Не более 24 ч в одной записи | `400` |
| Не более 24 ч суммарно за день на сотрудника | `400` |
| На дату записи у сотрудника есть действующая ставка | `400` |
| Дата входит в период проекта | `400` |
| Период не закрыт для редактирования (и для старой, и для новой даты) | `400` |
| `version` совпадает с текущей (оптимистичная блокировка) | `409` |

Стоимость записи рассчитывается как `часы × ставка` с округлением до копеек. Переработкой считается день, где суммарно больше 12 ч.

### Коды ошибок

| Статус | `code` | Когда |
|---|---|---|
| `400` | `Validation` | Не прошла валидация; в `errors` — словарь «поле → сообщения» |
| `400` | `Business` | Нарушено бизнес-правило |
| `404` | `NotFound` | Сущность не найдена |
| `409` | `Conflict` | Конфликт версий |
| `500` | `Internal` | Внутренняя ошибка (детали не раскрываются, пишутся в лог) |

## Структура проекта

```
backend/
  Timesheet.Api/
    Controllers/          REST-контроллеры
    Features/             MediatR: команды, запросы, обработчики, валидаторы
    Models/               Документы MongoDB
    DTOs/                 Контракты API
    Infrastructure/
      Data/               MongoDbContext, DbInitializer (индексы, сидинг)
      Behaviors/          ValidationBehavior (FluentValidation в пайплайне MediatR)
      Filters/            ApiExceptionFilter + доменные исключения
      Services/           PeriodService, EmployeeRateService, TimeEntryPolicy
  Timesheet.Tests/        Юнит-тесты
  Timesheet.sln
frontend/
  src/
    api/                  HTTP-клиенты
    components/           Страницы и модальное окно записи
    store/                Zustand-сторы
    types/                Типы TypeScript
  nginx.conf              SPA + прокси /api
docker-compose.yml
```

## Тесты

```bash
cd backend
dotnet test
```

Или без установленного SDK — в контейнере:

```bash
docker run --rm -v "${PWD}/backend:/src" -w /src mcr.microsoft.com/dotnet/sdk:8.0 dotnet test Timesheet.sln
```

Покрыто: выбор ставки на дату, проверка закрытого периода, правила часов и суточного лимита, период проекта, расчёт стоимости и переработки.

Проверка типов фронтенда:

```bash
cd frontend
npx tsc --noEmit
```

## Индексы MongoDB

Создаются при старте (`MongoDbContext.EnsureIndexesAsync`):

- `time_entries`: `{EmployeeId, Date}`, `{ProjectId, Date}`, `{Date}` — фильтры и сортировка
- `closed_periods`: уникальный `{Year, Month}` — защита от двойного закрытия
- `projects`: уникальный `{Code}`

## Известные ограничения

- Аутентификации нет: поля `CreatedBy` / `UpdatedBy` заполняются значением `system`.
- `Amount` хранится в записи и не пересчитывается задним числом при изменении ставки. Отчёт считает стоимость по актуальным ставкам, поэтому суммы в табеле и отчёте после изменения ставки могут расходиться.
- Управление закрытыми периодами доступно только через API (в UI нет).
- UI ставок сотрудника отсутствует (только `PUT /api/employees/{id}/rates`).