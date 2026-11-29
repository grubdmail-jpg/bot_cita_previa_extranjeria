# Cita previa de Extranjería

Приложение автоматизирует выбор провинции Madrid и процедуры Toma de huellas (код `4010`) на официальном сайте записи с помощью Selenium. Оно запускает отдельное окно Firefox; обычный Firefox и его профиль остаются отдельными и не изменяются.

## Требования

- Windows
- .NET 10 SDK
- Mozilla Firefox
- При первом запуске нужен интернет: Selenium Manager автоматически подготовит совместимый драйвер Firefox

## Запуск

```powershell
dotnet build 'CITA PREVIA EXTRANJERÍA.csproj'
dotnet run --project 'CITA PREVIA EXTRANJERÍA.csproj'
```

Нажмите «Открыть окно автоматизации», затем кнопки «Выбрать Madrid», «Continuar» и «Выбрать Toma de huellas». Если сайт попросит выбрать oficina, сделайте это в окне Firefox. Вход в Google в окне автоматизации не выполняется.
