# Проверка в текущей среде

Текущая рабочая среда Devin — Ubuntu Linux. WPF является Windows-only технологией, поэтому полноценный запуск UI и end-to-end проверка окна приложения должны выполняться на Windows 10/11.

Что проверено здесь:

```bash
export PATH=/home/ubuntu/.dotnet:$PATH
dotnet restore /home/ubuntu/repos/ElectronicLibrary/ElectronicLibrary.sln
dotnet build /home/ubuntu/repos/ElectronicLibrary/ElectronicLibrary.sln --no-restore
```

Результат: сборка прошла успешно без ошибок и предупреждений.

Для сборки Windows-targeted WPF проекта на Linux в `ElectronicLibrary.csproj` добавлено:

```xml
<EnableWindowsTargeting>true</EnableWindowsTargeting>
```

Это позволяет проверять компиляцию в Linux, но не заменяет запуск приложения на Windows.
