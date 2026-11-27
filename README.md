# ПР 6 — Авторизация ЖКХ

WPF-приложение на основе ПР 3. Пользователи входят под ролью жильца, диспетчера или администратора. После неверного пароля появляется капча.

1. Откройте Ushakov_HousingAuthorization.sln в Visual Studio 2022 (.NET Framework 4.8).
2. В SSMS выполните скрипты из папки Database для базы HousingManagementDB из ПР 4. Они добавляют Users и Roles, если их ещё нет.
3. Для входа используйте пользователя из ПР 5. Новые записи получают роль Resident. Для показа других ролей у нужных учебных пользователей можно изменить RoleID: Dispatcher — 2, Admin — 3.

Сервер задаётся в HousingAuthorization/App.config. По умолчанию используется PC\SQLEXPRESS и вход Windows.
