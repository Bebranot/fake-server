# SS14 Hub-Stub Server (`fake-server`)

Лёгкий сервер-заглушка для Space Station 14 (SS14), предназначенный для размещения в хабе. Игроки подключаются, видят тёмный полноэкранный экран с информацией о сервере и ссылкой на Discord, но не могут попасть в игровой мир — это позволяет безопасно удерживать онлайн на хабе без нагрузки и без базы данных.

## Что изменено относительно базового SS14
- **`Content.Shared/_Stub/`** — общие реплицируемые CVar (`StubCCVars.cs`).
- **`Content.Client/_Stub/`** — полноэкранная тёмная карточка-заглушка (заголовок, описание, кнопки «Открыть Discord», «Скопировать ссылку» с индикацией копирования и опциональная кнопка отключения).
- **`Content.Server/_Stub/`** — серверное ужесточение (блокировка раундов, карт, спавна, чата, голосований и команд).
- **`Resources/`** — очищен от тяжёлых ресурсов (`Audio`, `Maps`, `Changelog`, лишние `Textures`), сохранены шрифты, локали, базовый конфиг и минимальный `clientCommandPerms.yml`.

## Быстрый старт (локально)
1. Убедитесь, что сабмодуль `RobustToolbox` инициализирован:
   ```powershell
   git submodule update --init --recursive
   ```
2. Соберите проект:
   ```powershell
   dotnet build -nologo -clp:ErrorsOnly
   ```
3. Скопируйте `Resources/server_config.local.toml.example` в локальный конфиг и оставьте `auth.mode = 0` (локальный тест без авторизации SS14 и без публикации в хаб).
4. Запустите сервер с вашим локальным конфигом (например, `runserver-stub.bat` / `runserver-stub.sh` или `dotnet run --project Content.Server -- --config-file <путь_к_конфигу>`).

## Развёртывание на хабе (продакшн)
1. Отредактируйте `Resources/server_config.toml`:
   - оставьте `auth.mode = 1` (обязательная авторизация SS14 для хаба);
   - заполните название и описание сервера, включите публикацию в хабе;
   - укажите свои тексты и ссылку на Discord в секции `[stub]`.
2. PostgreSQL не требуется — база данных отключена (используется режим в памяти).
3. Запустите сервер с `Resources/server_config.toml`.

## Как изменить текст и ссылку на Discord
Пересборка не требуется — поменяйте значения в `Resources/server_config.toml` (подробный список CVar находится в `Content.Shared/_Stub/StubCCVars.cs`):
- `stub.enabled` (`true`) — включить/выключить экран-заглушку;
- `stub.badge_text` (`"DISCORD HUB"`) — верхний бейдж на карточке;
- `stub.title` — заголовок;
- `stub.body` — основной текст;
- `stub.discord_url` — ссылка на Discord (`https://discord.gg/REPLACE_ME`);
- `stub.open_button_text`, `stub.copy_button_text`, `stub.copied_button_text` — подписи кнопок и уведомление о копировании;
- `stub.show_disconnect_button` (`true`), `stub.disconnect_button_text` — показ и подпись кнопки выхода;
- `stub.footer_text` — нижняя подпись.

## Безопасность
- Карты и станции не загружаются, раунды не запускаются.
- Спавн, вход в игру и режим наблюдателя отключены.
- Чат (`say`, `whisper`, `ooc`, `looc`, `me`, рация) и голосования отключены.
- `Resources/clientCommandPerms.yml` не выдаёт обычным игрокам никаких консольных команд.
- Включены базовые ограничения на флуд и подключения.
- PostgreSQL отключён.
