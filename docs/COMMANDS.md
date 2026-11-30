# Команды

После загрузки плагина введите нужную команду в командной строке AutoCAD или nanoCAD.

## Пользовательские команды

| Команда | Назначение |
| --- | --- |
| `ZBP_SHOW_PANEL` | Открыть основное окно пакетной печати по рамкам. |
| `SPDSPRINT` / `SPDS_PRINT` | Открыть режим пакетной печати СПДС. |
| `ZBP_RECTANGLE_BATCH_PLOT` | Открыть пакетную печать по прямоугольникам. |
| `ZBP_SINGLE_PLOT` | Напечатать один выбранный лист. |
| `ZBP_ADD_TITLE_BLOCK` | Добавить определение рамки в библиотеку. |
| `ZBP_MANAGE_LIBRARY` | Открыть библиотеку рамок. |
| `ZBP_SETTINGS` | Открыть параметры плагина. |
| `ZBP_OPEN_CONFIG` | Открыть папку пользовательских настроек и библиотеки. |
| `ZBP_SHORTCUT_SETTINGS` | Настроить сокращённые команды. |
| `ZBP_ABOUT` | Показать сведения о плагине. |
| `ZBP_INSTALL_AUTOLOAD` | Включить автозагрузку плагина для текущей версии AutoCAD. В nanoCAD добавьте DLL в список автозагрузки `APPLOAD`. |
| `ZBP_UNINSTALL_AUTOLOAD` | Удалить запись, созданную `ZBP_INSTALL_AUTOLOAD` для текущей версии AutoCAD. |

В параметрах печати доступны, в частности, печать прозрачности, печать весов линий, исключение внешней границы рамки и добавление закладок при объединении PDF.

## Совместимость

Эти имена сохранены для ранее созданных макросов и скриптов.

| Зарегистрированное имя | Эквивалентная команда |
| --- | --- |
| `_ZBP_INTERNAL_ADD_TITLE_BLOCK` | `ZBP_ADD_TITLE_BLOCK` |
| `_ZBP_INTERNAL_SHOW_PANEL` | `ZBP_SHOW_PANEL` |
| `_ZBP_INTERNAL_SINGLE_PLOT` | `ZBP_SINGLE_PLOT` |
| `_ZBP_INTERNAL_RECTANGLE_BATCH_PLOT` | `ZBP_RECTANGLE_BATCH_PLOT` |
| `_ZBP_INTERNAL_OPEN_CONFIG` | `ZBP_OPEN_CONFIG` |
| `_ZBP_INTERNAL_MANAGE_LIBRARY` | `ZBP_MANAGE_LIBRARY` |
| `_ZBP_INTERNAL_SETTINGS` | `ZBP_SETTINGS` |
| `_ZBP_INTERNAL_SHORTCUT_SETTINGS` | `ZBP_SHORTCUT_SETTINGS` |
| `_ZBP_INTERNAL_ABOUT` | `ZBP_ABOUT` |
| `_ZBP_INTERNAL_INSTALL_AUTOLOAD` | `ZBP_INSTALL_AUTOLOAD` |
| `_ZBP_INTERNAL_UNINSTALL_AUTOLOAD` | `ZBP_UNINSTALL_AUTOLOAD` |

## Служебные команды

| Команда | Назначение |
| --- | --- |
| `_ZBP_INTERNAL_PREVIEW` | Выполнить предварительный просмотр листа, запрошенный из окна печати. |
| `_ZBP_INTERNAL_PROFILE_RECTANGLE_SCAN` | Записать отчёт о производительности сканирования прямоугольных рамок в активном чертеже. |
| `_ZBP_INTERNAL_VERIFY_RECTANGLE_BATCH` | Запустить диагностические проверки распознавания бумаги и сканирования рамок и записать отчёт. |
