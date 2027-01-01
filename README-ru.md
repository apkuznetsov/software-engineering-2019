# Проекты по программной инженерии, 2019–2021

[English version](README.md)

[![build](https://img.shields.io/github/actions/workflow/status/apkuznetsov/software-engineering-2019/ci.yml?branch=main&label=build)](https://github.com/apkuznetsov/software-engineering-2019/actions/workflows/ci.yml)
![license](https://img.shields.io/github/license/apkuznetsov/software-engineering-2019)
![.NET](https://img.shields.io/badge/.NET-10-blue?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-10.0.16-green)
![xUnit](https://img.shields.io/badge/xUnit-2.9.3-orange)
![Blazor WebAssembly](https://img.shields.io/badge/Blazor%20WebAssembly-10.0.16-blue)


Три университетских проекта в одном собираемом решении: модель автозаправочной станции (2019), плагин
«Коричневые знаки» для картографической системы (2020) и модель газовоздушного тракта котельной в
SCADA-среде (2021).

Переработан именно проект 2019 года: его домен, его хранилище и его командная строка собираются,
запускаются и проходят тесты на любой операционной системе. Два других продукта оставлены как архив —
уцелевшие фрагменты проприетарного ГИС-плагина и проприетарного SCADA-проекта, и каждый пробел в них
назван в заметках, а не отдан на догадку читателю.

| Продукт | Год | Код | Заметки |
| --- | --- | --- | --- |
| Модель АЗС | 2019 | [`src/`](src) | домен, хранилище SQLite, сервисы, командная строка, интерфейс Windows 2019 года |
| Плагин «Коричневые знаки» для ITS.GIS | 2020 | [`itsgis-plugin-2020/`](itsgis-plugin-2020) | библиотека геометрии, 18 диаграмм проектирования, один устаревший файл отрисовки |
| Модель газовоздушного тракта котельной | 2021 | [`gas-boiler-simulation-2021/`](gas-boiler-simulation-2021) | панели WinCC OA, изображения и управляющий скрипт |

## Живое демо

[Мастер сетки АЗС](https://apkuznetsov.github.io/software-engineering-2019/) — `GasStation.Core`
прямо в браузере, на двух страницах. **Сетка**: расставляйте элементы и читайте, какое правило
отвергает станцию. **Прогон**: машины выходят на шоссе под сеткой, въезжают через въезд, берут свободную
колонку, наливают литры со скоростью, которую колонка и объявляет, платят на кассе и уезжают обратно на
шоссе; дозаправщик вызывается, когда бак падает до 15 %, инкассация — когда касса переходит за 90 %.
Демо показывает домен и не заменяет продукт: интерфейс 2019 года в него не входит, а четыре образца
топологий вшиты в сборку из `data/topologies/`, а не скопированы. Исходники —
[`src/GasStation.Demo`](src/GasStation.Demo) поверх
[`StationRun`](src/GasStation.Core/Modeling/StationRun.cs) и
[`GridRoute`](src/GasStation.Core/Topology/GridRoute.cs), публикация —
[`deploy-pages.yml`](.github/workflows/deploy-pages.yml), проверки —
[`tests/GasStation.Demo.Tests`](tests/GasStation.Demo.Tests). Обе цепочки ставят workload `wasm-tools`
до публикации, поэтому сборка оптимизируется по размеру в CI так же, как измеряется дома: до первого
кадра мастер скачивает около 1,9 МБ в gzip. У Pages нет серверного fallback для адресов
одностраничного роутера, поэтому обе половины мастера — виды одного документа, и при открытии сайта
станция **уже работает**: `?view=layout` открывает редактор, `?autoplay=0` не даёт часам стартовать.
Отказы валидатора показаны по-английски, а строка, которую выдала доменная логика, осталась в
подсказке каждой строки. Машина, которая не получила
колонку за 120 секунд собственных часов прогона, уезжает без покупки: в коде 2019 года очереди не было,
поэтому это терпение — выбор именно этого прогона, и он назван в том месте, где задан.

## Запуск в 3 команды

```
dotnet tool restore
dotnet build software-engineering.slnx
dotnet run --project src/GasStation.Cli -- selftest --dir data/topologies
```

Первая строка — не украшение: `dotnet-ef` берётся из [`.config/dotnet-tools.json`](.config/dotnet-tools.json),
и без него миграции на свежем клоне не применить. Нужен .NET 10 SDK, зафиксированный в
[`global.json`](global.json) с `rollForward: latestFeature`.

Все проверки репозитория одним прогоном выполняет [`scripts/smoke.sh`](scripts/smoke.sh): он работает в
свежем клоне и с пустым кешем пакетов, так что ваше рабочее дерево не трогается. Что именно доказывает
каждый шаг — в [`docs/VERIFY.md`](docs/VERIFY.md).

## Пример запуска

```
$ dotnet run --project src/GasStation.Cli -- validate data/topologies/medium.json
topology is correct

$ dotnet run --project src/GasStation.Cli -- info data/topologies/small.json
grid: 10x7
serviceAreaBorderColIndex: 4
blank: 32
cashCounter: 1
entry: 1
exit: 1
fuelDispenser: 1
fuelTank: 2
road: 8
serviceArea: 24
tank 6,0: АИ-92 10000 total, 10000 left, critical 1500
tank 6,5: АИ-95 40000 total, 20000 left, critical 6000

$ dotnet run --project src/GasStation.Cli -- selftest --dir data/topologies --seed 42
selftest: 4 samples load, validate, and survive a round trip
selftest: seed 42 draws 0.668106 87.100000 0.959202 0.260245 95.480000 4.733453 0.692590 91.100000 0.104712
```

Команды четыре: `emit-samples [--out <каталог>]`, `info <файл>`, `validate <файл>` и
`selftest [--dir <путь>] [--seed <число>]`. Без команды или с неизвестной командой печатается строка
использования, код возврата — 2. Четыре образца топологий в
[`data/topologies/`](data/topologies) созданы самой программой и воспроизводятся байт в байт при
перегенерации.

Что делает `selftest`, в том порядке, в котором это делает код:

```mermaid
sequenceDiagram
    participant U as оператор
    participant C as GasStation.Cli
    participant L as TopologySaverAndLoader
    participant V as TopologyValidator
    participant R as SeededRandomSource
    U->>C: selftest --dir data/topologies --seed 42
    C->>L: загрузить каждый из четырёх образцов
    L-->>C: топология или отказ
    C->>V: проверить правила корректности
    V-->>C: список нарушений
    C->>L: сохранить загруженное во временный файл
    L-->>C: байты совпадают с образцом
    C->>R: по три значения из каждого закона, одно сид
    R-->>C: та же последовательность во второй попытке
    C-->>U: строка на каждый шаг, код возврата 0
```

## Как разложен код

```
src/GasStation.Core/          сетка, шаблонные элементы, законы распределения, правила модели
src/GasStation.Data/          Entity Framework Core поверх файла SQLite, миграция InitialSqlite
src/GasStation.Bll/           IFuelService и ICarService: единственный путь к хранилищу
src/GasStation.CommonLayer/   DTO, общие для слоёв
src/GasStation.Cli/           командная строка, работает на любой системе
src/GasStation.App/           интерфейс Windows 2019 года: конструктор сетки и окно моделирования
src/GasStation.Demo/          мастер сетки в браузере, публикуется на GitHub Pages
itsgis-plugin-2020/           src/ItsGis.Geometry, diagrams/, legacy/CardinalPointsDrawing.cs
gas-boiler-simulation-2021/   panels/, pictures/, scripts/Model.ctl и README со списком всех файлов
tests/ scripts/ docs/ data/topologies/
```

Одиннадцать проектов в [`software-engineering.slnx`](software-engineering.slnx). Папка десктоп-проекта —
`src/GasStation.App/`, а файл проекта и имя сборки остались `GasStationMs.*`: имя 2019 года сохранено
намеренно, потому что переименование переписало бы ресурсные манифесты, к которым привязаны формы.
Отдельной папки у продукта 2019 года нет — его код лежит в `src/`, а продукты 2020 и 2021 годов папки
свои сохраняют.

Стрелки — это связи `<ProjectReference>` из этих файлов и больше ничего:

```mermaid
flowchart LR
    App["GasStation.App — интерфейс Windows 2019 года"] --> Core["GasStation.Core — сетка, элементы, законы, валидатор"]
    App --> Bll["GasStation.Bll — IFuelService, ICarService"]
    Bll --> Data["GasStation.Data — EF Core поверх SQLite"]
    Bll --> Common["GasStation.CommonLayer — DTO"]
    Cli["GasStation.Cli — командная строка"] --> Core
    Demo["GasStation.Demo — мастер в браузере"] --> Core
    Data --> Db[("data/local/gas-station.db")]
    Core --> Files[("data/topologies/*.json")]
```

Десктоп-проект — единственный, кто потребляет и домен, и сервисы; командная строка знает только о домене,
и потому она запускается где угодно. Ни тот, ни другой не открывает файл базы напрямую: путь к
[`GasStation.Data`](src/GasStation.Data) лежит только через [`GasStation.Bll`](src/GasStation.Bll), а
[`CompositionRoot`](src/GasStation.App/CompositionRoot.cs) — единственное место, где десктоп превращает
интерфейс сервиса в объект.

## Хранилище

```
dotnet ef database update --project src/GasStation.Data
```

создаёт `data/local/gas-station.db` только на основании миграций. Каталог топлива и машина-образец
заложены как данные внутри миграции `InitialSqlite`, поэтому и то и другое есть на свежем клоне без
дополнительных скриптов. Файл, который открывает слой, задан значением `Data:Path` в
[`appsettings.json`](appsettings.json).

## Что проверяется

111 тестов: 72 в [`tests/GasStation.Tests/`](tests/GasStation.Tests) (правила корректности топологии — по
одному нарушению на проверку, JSON-документ и отказы при его разборе, границы каждого закона
распределения, воспроизводимость запуска с заданным сидом, сервисы против временного файла SQLite и
командная строка, запущенная с аргументами) и 8 в [`tests/ItsGis.Geometry.Tests/`](tests/ItsGis.Geometry.Tests)
(крайние точки фигуры знака: север, юг, восток, запад) и 31 в
[`tests/GasStation.Demo.Tests/`](tests/GasStation.Demo.Tests) (оба вида мастера: границы сетки, коды кистей,
тексты отказов, четыре встроенных образца, девять значений от сида и прогон, который ведут кнопкой шага,
а не стенными часами).

Мастер проверяется как компонент: [`tests/GasStation.Demo.Tests`](tests/GasStation.Demo.Tests)
рендерит страницу через bunit поверх настоящего доменного сборника. Рендерер настольный, не браузерный;
опубликованную страницу дополнительно проверяют на URL Pages до того, как деплой засчитан.

[`ci.yml`](.github/workflows/ci.yml) при каждом пуше в `main` и `refactoring` прогоняет восстановление
пакетов, сборку, тесты, проверки репозитория и проверку путей из документов на `ubuntu-latest`. Значок статуса здесь не поставлен,
пока не будет первого зелёного прогона на ветке по умолчанию.

## Что здесь не работает

- **Интерфейс 2019 года не запускается на Linux и macOS.** Он собирается как `net10.0-windows` и
  остаётся единственной частью решения, которой требуется Windows. Разрешение ресурсов и поведение во
  время работы никогда не проверялись: CI собирает его на Linux с `EnableWindowsTargeting`, что доказывает
  собираемость, а не работоспособность. Интерфейс планируется заменить, а не починить.
- **Плагин ITS.GIS запустить нельзя.** Код, который взаимодействовал с картографической системой, его
  команды и установка относились к одной проприетарной среде и не опубликованы. От этого проекта здесь
  остались тестируемая геометрия и документация проектирования.
- **Фрагмент WinCC OA не запускается.** Проект такой среды хранит конфигурацию точек, тексты сообщений и
  базы данных рядом с панелями; они относились к одной машине и одной установке. Панели и управляющий
  скрипт оставлены, потому что это читаемый текст.
- **Пояснительные записки не опубликованы.** PDF-файлы курсовых документов содержат имена людей, не
  имеющих отношения к этому репозиторию, поэтому [`docs/`](docs) пересказывают их по коду, заданию и
  диаграммам — без имён.
- **Скриншотов в этом дереве нет.** Захват интерфейса лежит в релизе ниже как запись того, как выглядело
  окно 2019 года. Пересъёмка не планируется: интерфейс исторический, а то, как станция работает в прогоне,
  показывает браузерный мастер.

## Где код расходится с исходным заданием

| В задании | В коде | Где смотреть |
| --- | --- | --- |
| сетка от 10 до 35 колонок и от 7 до 25 строк | 10–20 колонок, 7–13 строк | `src/GasStation.Core/Topology/TopologyConstants.cs` |
| объём бака до 750 000 литров | 10 000–75 000 литров | `src/GasStation.Core/TemplateElements/FuelTank.cs` |
| ТРК ставится только на территории АЗС, о чём конструктор и предупреждает | проверка смотрит только на край сетки и на пустых соседей | `src/GasStation.App/Grid/TopologyBuilderFuelDispenser.cs` |

Это унаследованные расхождения: они зафиксированы, а не сглажены. Правило, которого требовало задание
2019 года и которого в коде не было, — машина должна проехать от въезда к ТРК, а от неё к выезду, —
теперь реализовано: `TopologyValidator.CheckRouteConnectivity` обходит сетку от въезда и отвергает
топологию, где выезд, ТРК или касса недостижимы.

## Исторические материалы

Экраны интерфейса 2019 года, анимированные захваты, четыре файла топологий в старом бинарном формате и
файл базы данных, который тот проект подключал, входят в релиз
[Legacy media and 2019 data files](https://github.com/apkuznetsov/software-engineering-2019/releases/tag/legacy-media-2019-2022).
Формат топологий 2019 года — бинарная сериализация графа объектов; этот API из современного .NET удалён,
поэтому прочесть те файлы здешнему коду нечем.

## Версии

Каждая строка взята из файла сборки, а не из памяти.

| Компонент | Версия | Где задано |
| --- | --- | --- |
| .NET SDK | 10.0.405, `rollForward: latestFeature` | `global.json` |
| Целевые фреймворки | `net10.0`; `net10.0-windows` — у десктоп-проекта | `*.csproj` |
| Entity Framework Core | 10.0.16 (`Sqlite`, `Design`) | `src/GasStation.Data/GasStation.Data.csproj` |
| Microsoft.Extensions | 10.0.16 (`Configuration.Json`, `Logging.Console`) | `src/GasStation.Data/GasStation.Data.csproj` |
| SimpleInjector | 5.7.0 | `src/GasStation.App/GasStationMs.App.csproj` |
| System.Resources.Extensions | 10.0.16 | `src/GasStation.App/GasStationMs.App.csproj` |
| xUnit | 2.9.3, runner 4.0.2, тестовый SDK 18.13.0 | `tests/*/*.csproj` |
| bunit | 2.16.3 | `tests/GasStation.Demo.Tests/GasStation.Demo.Tests.csproj` |

Линейка .NET выбрана осознанно: 10.0.x — LTS, тогда как 11.0.x на NuGet это короткий цикл поддержки, а
следующий LTS придёт с .NET 12.
| Blazor WebAssembly | 10.0.16 | `src/GasStation.Demo/GasStation.Demo.csproj` |
| Инструмент dotnet-ef | 10.0.16 | `.config/dotnet-tools.json` |

## Заметки

[`docs/README.md`](docs/README.md) — указатель трёх заметок о продуктах: что лежит в каждой папке, чего
в ней нет и какие числа домен не принимает.

## Графика

Каждая картинка, которую грузит приложение, нарисована в этом репозитории:
[`scripts/make-icons.py`](scripts/make-icons.py) пишет файлы на месте, в тех размерах, которые ждёт
читатель ресурсов, а режим `--check` падает, если закоммиченный файл расходится с выводом скрипта. Значки
браузерного мастера — те же руки, inline-SVG. Диаграммы проектирования 2020 года и экраны справки окна
2019 года — материал, сделанный для этих проектов. Где проходит граница между кодом и графикой, сказано в
[`NOTICE`](NOTICE).

## Лицензия

Apache-2.0 — см. [`LICENSE`](LICENSE) и [`NOTICE`](NOTICE).
