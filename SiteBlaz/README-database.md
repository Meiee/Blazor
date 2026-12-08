# База данных Coffee Здесь (SiteMainBD)

Проект использует .NET 8 и EF Core 8. При первом запуске создаётся новая база SQL Server и шесть таблиц с ключами и связями. Тестовые цены условные: четыре напитка с существующими изображениями и три добавки. Реальных пользователей нет.

## Запуск на Windows

Установите .NET 8 SDK и SQL Server Express LocalDB (например, компонент Visual Studio Installer). Проверьте в терминале:
```powershell
sqllocaldb info
sqllocaldb start MSSQLLocalDB
dotnet restore
dotnet build
dotnet run
```
Команды dotnet выполняются в папке SiteBlaz. Если стандартный экземпляр LocalDB отсутствует, создайте его командой sqllocaldb create MSSQLLocalDB.

По умолчанию строка подключения находится в appsettings.json. Для установленного SQL Server Express вместо LocalDB можно использовать Server=.\\SQLEXPRESS;Database=SiteMainBD;Trusted_Connection=True;TrustServerCertificate=True в JSON (две обратные косые черты в JSON). Либо передайте строку через переменную окружения ConnectionStrings__CoffeeDatabase. Не сохраняйте логины и пароли SQL в Git.

Откройте адрес, который выводит dotnet run. В SQL Server Management Studio или SQL Server Object Explorer подключитесь к (localdb)\MSSQLLocalDB (Windows Authentication). В Databases появится SiteMainBD.

## Проверка
1. На главной странице видны четыре напитка и цены из Coffees.
2. Добавьте два одинаковых напитка и ещё один другой, откройте корзину через меню сайта, измените количество, проверьте сумму.
3. Нажмите Оформить. Появится номер заказа; корзина очистится только после успешной записи.
4. Выполните запрос в SSMS:
```sql
USE SiteMainBD;
SELECT * FROM dbo.Coffees;
SELECT * FROM dbo.Purchases ORDER BY ID DESC;
SELECT p.PurchaseId, c.Name, COUNT(*) AS Quantity, SUM(p.Price) AS Total
FROM dbo.PurContents p JOIN dbo.Coffees c ON c.ID = p.CoffeeId
GROUP BY p.PurchaseId, c.Name
ORDER BY p.PurchaseId DESC;
```

## Решения и ограничения
- Создание через EnsureCreatedAsync предназначено только для новой локальной/учебной БД. Оно не обновляет существующую схему и не удаляет данные. Для последующей эволюции схемы следует перейти на миграции EF Core (не применять их напрямую поверх EnsureCreated).
- Корзина хранится в области Blazor Server circuit, сохраняется при внутренней навигации, но не при полной перезагрузке или новой сессии.
- Количество хранится как отдельные строки PurContents (по одной на напиток), чтобы не менять исходную схему. Цена фиксируется на момент заказа.
- Авторизации в исходном сайте нет: UserId допускает NULL для гостевого заказа. Поле Pass предназначено только для будущего хэша пароля; регистрация и авторизация не реализованы.
- QR, выбор добавок, оплата и административная часть не реализованы. Поля и связи БД для QR и добавок предусмотрены.
- Старые строки с учётными данными удалены из изменённых исходников, но могут оставаться в истории Git. Если пароль реальный, его необходимо сменить.
- Локальный запуск и тесты на SQL Server необходимо выполнить по инструкции выше.
