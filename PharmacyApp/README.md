# ФармУчет — Аптека: учет лекарств (ПМ.01, ПК 1.1–1.5)

Веб-приложение для автоматизации учета лекарственных препаратов в аптеке, разработанное на платформе **ASP.NET Core 8.0 (Web API)** с использованием **Entity Framework Core** и реляционной базы данных **SQLite**.

## Структура проекта
- `PharmacyApp.sln` — файл решения Visual Studio 2022.
- `PharmacyApp/PharmacyApp.csproj` — файл проекта (добавлен `<RollForward>Major</RollForward>` для запуска на .NET 8, 10 и 11 без переустановки).
- `PharmacyApp/Models/` — модели сущностей БД (`Medicine`, `Batch`) и объекты передачи данных (`Dtos.cs`).
- `PharmacyApp/Data/PharmacyDbContext.cs` — контекст базы данных EF Core и начальное заполнение демо-данными.
- `PharmacyApp/Controllers/` — контроллеры REST API (`MedicinesController`, `BatchesController`, `ReportsController`).
- `PharmacyApp/wwwroot/` — клиентский интерфейс (`index.html`, `style.css`, `app.js`).

## Как запустить

### Способ 1: Через Visual Studio 2022
1. Распакуйте архив в любую папку.
2. Откройте файл `PharmacyApp.sln` в Visual Studio 2022.
3. Нажмите **F5** (или зеленую кнопку запуска **PharmacyApp**).
4. При первом запуске автоматически создастся файл базы данных `pharmacy.db` с тестовыми данными и откроется браузер по адресу `http://localhost:5050`.

### Способ 2: Через командную строку / VS Code (.NET 8 / 10 / 11 SDK)
1. Откройте терминал в папке `PharmacyApp/PharmacyApp` (где лежат `PharmacyApp.csproj` и `Program.cs`).
2. Выполните команду:
   ```bash
   dotnet run
   ```
3. Откройте в браузере `http://localhost:5050` (интерфейс аптеки) или `http://localhost:5050/swagger` (документация REST API).

> Благодаря параметру `<RollForward>Major</RollForward>` в `PharmacyApp.csproj` проект автоматически запустится как на .NET 8, так и на более новых установленных версиях (.NET 10 / 11).
