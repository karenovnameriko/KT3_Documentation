# Микросервисный интернет-магазин

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![License](https://img.shields.io/badge/License-Not%20specified-lightgrey)

## 1. Описание проекта

Микросервисный интернет-магазин — учебное приложение на ASP.NET Core и .NET 10. Проект состоит из четырёх отдельных сервисов: API Gateway, ProductsService, UsersService и OrdersService.

Для маршрутизации запросов между сервисами используется Ocelot. Клиент отправляет запросы через единый адрес API Gateway.

## 2. Основные возможности

- Регистрация пользователей и вход в систему с проверкой пароля.
- Получение и обновление профиля пользователя.
- Просмотр, поиск, создание, изменение и удаление товаров.
- Просмотр заказов и получение заказа по идентификатору.
- Создание заказа с проверкой пользователя, товаров и их количества на складе.
- Получение корзины пользователя и управление её содержимым через API.

## 3. Системные требования

- Операционная система: Windows, macOS или Linux.
- .NET 10 SDK для сборки и запуска исходного кода.
- .NET 10 Runtime для запуска опубликованной версии.
- Оперативная память: не менее 4 ГБ.
- Не менее 1 ГБ свободного места на диске.
- Свободные локальные порты: 5000, 5001, 5002 и 5003.
- HTTP-клиент для отправки запросов, например JetBrains Rider.

## 4. Установка и запуск

### 4.1. Получение проекта

```bash
git clone https://github.com/karenovnameriko/KT3_Documentation.git
cd KT3_Documentation
```

### 4.2. Сборка

```bash
dotnet restore
dotnet build KT4_Microservices.slnx
```

### 4.3. Запуск из исходного кода

Каждый сервис необходимо запустить в отдельном окне терминала.

**ProductsService:**

```bash
dotnet run --project ProductsService --urls http://localhost:5001
```

**UsersService:**

```bash
dotnet run --project UsersService --urls http://localhost:5002
```

**OrdersService:**

```bash
dotnet run --project OrdersService --urls http://localhost:5003
```

**ApiGateway:**

```bash
dotnet run --project ApiGateway --urls http://localhost:5000
```

После запуска всех сервисов запросы можно отправлять через API Gateway по адресу `http://localhost:5000`.

### 4.4. Публикация готовой версии

Для подготовки опубликованных приложений выполните команды из корневой папки проекта:

```bash
dotnet publish ProductsService -c Release -o publish/ProductsService
dotnet publish UsersService -c Release -o publish/UsersService
dotnet publish OrdersService -c Release -o publish/OrdersService
dotnet publish ApiGateway -c Release -o publish/ApiGateway
```

Запустите опубликованные приложения в отдельных терминалах:

```bash
dotnet publish/ProductsService/ProductsService.dll --urls http://localhost:5001
dotnet publish/UsersService/UsersService.dll --urls http://localhost:5002
dotnet publish/OrdersService/OrdersService.dll --urls http://localhost:5003
dotnet publish/ApiGateway/ApiGateway.dll --urls http://localhost:5000
```

Для запуска опубликованной версии необходим .NET 10 Runtime. Файл `ocelot.json` должен находиться рядом с опубликованным приложением API Gateway.

## 5. Пример использования

Для отправки запросов можно использовать HTTP Client в JetBrains Rider. Примеры запросов также находятся в файле `requests.http`.

**Регистрация пользователя:**

```http
POST http://localhost:5000/api/users/register
Content-Type: application/json

{
  "name": "Иван Иванов",
  "email": "ivan@example.com",
  "password": "123456"
}
```

**Получение списка товаров:**

```http
GET http://localhost:5000/api/products
```

**Создание заказа:**

```http
POST http://localhost:5000/api/orders
Content-Type: application/json

{
  "userId": 1,
  "items": [
    {
      "productId": 1,
      "quantity": 2
    }
  ]
}
```

При успешном создании заказа сервер возвращает ответ `201 Created`.

## 6. Структура проекта

```text
KT3_Documentation/
├── ApiGateway/
│   ├── Program.cs
│   └── ocelot.json
├── ProductsService/
│   ├── Controllers/
│   ├── Models/
│   └── Program.cs
├── UsersService/
│   ├── Controllers/
│   ├── Models/
│   └── Program.cs
├── OrdersService/
│   ├── Controllers/
│   ├── Models/
│   └── Program.cs
├── docs/
│   ├── diagrams/
│   │   ├── class-diagram.drawio
│   │   ├── class-diagram.png
│   │   ├── sequence-diagram.drawio
│   │   └── sequence-diagram.png
│   ├── screenshots/
│   ├── tz.pdf
│   └── user-guide.pdf
├── requests.http
├── KT4_Microservices.slnx
└── README.md
```

## 7. Документация

| Документ | Описание |
|---|---|
| [Техническое задание](docs/tz.pdf) | Исходное техническое задание проекта |
| [Руководство пользователя](docs/user-guide.pdf) | Инструкции по работе с приложением |
| [Диаграмма классов](docs/diagrams/class-diagram.png) | Структура классов проекта |
| [Диаграмма последовательности](docs/diagrams/sequence-diagram.png) | Взаимодействие компонентов |
| [HTTP-запросы](requests.http) | Примеры запросов для проверки API |
| [Скриншоты](docs/screenshots/) | Результаты выполнения запросов |

## 8. Хранение данных

Данные пользователей, товаров и заказов хранятся в оперативной памяти. После перезапуска сервисов данные могут сбрасываться к начальному состоянию.

Пароли пользователей хешируются с помощью `PasswordHasher<User>`.

## 9. Лицензия

Проект выполнен в учебных целях. Отдельная лицензия для проекта не указана.