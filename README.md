# CameraStream - iOS Camera/Screen Streaming App

Приложение для стриминга камеры и экрана iPhone на ПК через USB или WiFi с виртуальной камерой для OBS.

## Структура проекта

- `iOS/` - iOS приложение (Swift/SwiftUI)
- `Desktop/` - Desktop приложение для Windows (C# WinForms)
- `.github/workflows/` - GitHub Actions для автоматической сборки

## Возможности

- Трансляция камеры iPhone
- Трансляция экрана iPhone
- Подключение по USB или WiFi
- Виртуальная камера для OBS/Zoom/Teams
- Низкая задержка, высокое качество
- Дизайн в стиле Camo

## Автоматическая сборка

### iOS IPA (GitHub Actions)
1. Push в main ветку
2. GitHub Actions автоматически соберет IPA
3. Скачать артефакт из Actions → Build iOS IPA

### Desktop App (GitHub Actions)
1. Push в main ветку
2. GitHub Actions автоматически соберет EXE
3. Скачать артефакт из Actions → Build Desktop App

## Ручная сборка

### iOS App
```bash
cd iOS
xcodebuild -project CameraStream.xcodeproj -scheme CameraStream -configuration Release archive
```

### Desktop App
```bash
cd Desktop
dotnet publish CameraStreamDesktop/CameraStreamDesktop.csproj -c Release -r win-x64 --self-contained
```

## Установка виртуальной камеры

1. Запустить `Desktop/CameraStreamDesktop/VirtualCameraDriver/install.bat` от имени администратора
2. Или использовать OBS Virtual Camera (если установлен OBS Studio)

## Использование

1. Запустить Desktop приложение на ПК
2. Запустить iOS приложение на iPhone
3. Выбрать режим (Camera/Screen)
4. Выбрать подключение (USB/WiFi)
5. Нажать "Start Streaming"
6. Нажать "Start Virtual Camera" в Desktop приложении
7. Выбрать "CameraStream Virtual Camera" в OBS/Zoom/Teams
