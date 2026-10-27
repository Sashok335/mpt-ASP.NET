# WebShop API со слоями Repository Service Controller

Отдельная копия API использует прежнюю SQL Server базу WebShopDB. Все восемь
исходных сущностей и новая ProductReservation обслуживаются через репозитории,
сервисы, DTO и тонкие контроллеры. Приложение открывается в Visual Studio через
WebShopApi.sln. Профиль WebShopApiLayered запускает Swagger на
http://localhost:5286/swagger внутри Windows.

## Подключение и обновление схемы

Строка подключения находится в appsettings.json. На Windows ARM64 утилита
sqllocaldb определяет именованный канал для установленного LocalDB.

Для существующей WebShopDB один раз выполните из папки проекта в PowerShell.

```powershell
sqllocaldb start MSSQLLocalDB
sqlcmd -S '(localdb)\MSSQLLocalDB' -E -b -i .\Database\UpgradeReservations.sql
```

Скрипт допускает повторный запуск. Он добавляет Products.StockQuantity,
Products.RowVersion и таблицу ProductReservations. Для существующих товаров
начальный демонстрационный остаток равен 20, для новых товаров значение
передаётся в DTO. Копия структуры прежней базы находится в Database/WebShopDB.sql,
а прежнее наполнение — в Database/DemoData.sql.

## Слои и DI

- Repository выполняет запросы EF Core, загружает связанные данные, отслеживает
  изменения и вызывает SaveChangesAsync. Контекст находится только в Data,
  Repositories и конфигурации DI.
- Service проверяет связи и бизнес-условия, вызывает IMapper и репозитории.
  ServiceResult содержит результат либо ошибку NotFound, Validation или Conflict.
- Controller вызывает сервис и переводит ServiceResult в 200, 201, 204,
  400, 404 или 409. Ответы с ошибкой используют ProblemDetails.
- MappingProfile задаёт преобразование сущностей в DTO чтения с вложенными
  связанными данными и преобразование DTO записи обратно в сущности.
  Для PATCH PreCondition пропускает отсутствующие и null-поля, включая числа.
  Связи при записи задаются ID. Пароли хешируются при маппинге, хеши исключены
  из DTO чтения.

DbContext, репозитории, сервисы и IMapper зарегистрированы как Scoped. Один
HTTP-запрос получает общий DbContext для всех репозиториев, поэтому изменения
связанных сущностей сохраняются вместе. Объекты освобождаются после запроса.
MapperConfiguration зарегистрирован как Singleton, поскольку конфигурация
после запуска неизменяема. Проверка AssertConfigurationIsValid выполняется
при старте. Версия AutoMapper 15.1.4 зафиксирована в файле проекта. При отсутствии ключа
библиотека пишет предупреждение о лицензии в журнал. Ключ можно задать
через переменную AutoMapper__LicenseKey.

## CRUD для всех сущностей

Базовые маршруты — /api/roles, /api/users, /api/categories, /api/products,
/api/carts, /api/cartitems, /api/orders, /api/orderitems и /api/reservations.

Для каждого маршрута доступны GET списка с page=1 и pageSize=10 по умолчанию,
GET /{id}, POST, PUT /{id}, PATCH /{id}, DELETE /{id}. Список сортируется по ID,
заголовок X-Total-Count содержит число записей до пагинации. Успешное создание
возвращает 201 и Location. PUT, PATCH и DELETE возвращают 204.

Для товара POST и PUT требуют productName, price, categoryId и stockQuantity.
В PATCH можно передавать отдельные поля. Поле createdAt заказа отображает
существующий столбец OrderDate. Во вложенных DTO используются компактные
представления без циклических ссылок.

## Резервирование и отмена

POST /api/reservations/reserve принимает такой JSON.

```json
{
  "userId": 3,
  "productId": 1,
  "quantity": 2
}
```

Используйте существующие ID из GET /api/users и GET /api/products.
Сервис проверяет пользователя, товар, положительное количество и доступный
остаток. Затем уменьшает StockQuantity и добавляет ProductReservation с датой
UTC. В методе ReserveAsync выполняется один SaveChangesAsync через репозиторий.

POST /api/reservations/{id}/cancel возвращает количество в остаток и записывает
CancelledAt. В методе CancelAsync выполняется один SaveChangesAsync.
Повторная отмена или отмена отсутствующего резерва возвращает 404.
Недостаточный остаток возвращает 409 с сообщением и доступным количеством.

У резервов также доступен CRUD. POST выполняет резервирование. PUT и PATCH
разрешены для активного резерва и пересчитывают остатки, в том числе при смене
товара. DELETE активного резерва возвращает ресурс и удаляет запись. DELETE
отменённого резерва удаляет историю без повторного возврата.

SQL Server rowversion защищает товар и резерв от конкурирующих изменений.
Конфликт сохранения возвращает 409. EF Core автоматически сохраняет набор
изменений атомарно при единственном SaveChangesAsync. Отдельный UnitOfWork
и явные транзакции в приложении отсутствуют.
