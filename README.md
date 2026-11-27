# ПР 6 — Авторизация ЖКХ

WPF-приложение на основе ПР 3. Вход под ролью жильца, диспетчера или администратора. После неверного пароля появляется капча.

## Запуск на учебном ПК

В базе HousingManagementDB на PC\SQLEXPRESS уже есть таблицы Users и Roles, а также учётные записи для показа. Откройте Ushakov_HousingAuthorization.sln в Visual Studio 2022 (.NET Framework 4.8) и нажмите Ctrl+F5.

## Перенос на другой ПК

Используйте базу HousingManagementDB из ПР 4 и укажите свой экземпляр SQL Server в HousingAuthorization/App.config. Если в базе ещё нет таблиц Users и Roles, выполните Database/01_CreateUsers.sql и Database/02_AddRoles.sql по порядку. Пользователя можно создать через ПР 5. По умолчанию ему назначится роль Resident (1). Для диспетчера RoleID равен 2, для администратора — 3.
