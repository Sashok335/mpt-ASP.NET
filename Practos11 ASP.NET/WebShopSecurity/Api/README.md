# WebShop API с JWT

Это API практической работы №11. Полная инструкция по запуску API и React,
политики доступа и сценарии проверки находятся в [общем README](../README.md).

Откройте WebShopApi.sln в Visual Studio и выберите профиль WebShopSecurity.
API: http://localhost:5386, Swagger: http://localhost:5386/swagger.

Перед первым запуском на существующей WebShopDB выполните
Database/UpgradeReservations.sql и Database/UpgradeSecurity.sql.
Скрипт Scripts/Start-Api.ps1 делает это автоматически под текущим пользователем
Windows, владельцем экземпляра LocalDB. Он не создаёт новую базу.
