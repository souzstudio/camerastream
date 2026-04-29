# Быстрый старт

## 1. Собрать Desktop приложение (Windows)

```bash
cd Desktop
dotnet publish CameraStreamDesktop/CameraStreamDesktop.csproj -c Release -r win-x64 --self-contained -o publish
```

Готовый EXE будет в `Desktop/publish/CameraStreamDesktop.exe`

## 2. Собрать iOS IPA

### Через GitHub Actions (без Mac):

```bash
# Инициализируй git репозиторий
git init
git add .
git commit -m "Initial commit"

# Создай репозиторий на GitHub и запуш
git remote add origin https://github.com/YOUR_USERNAME/camerastream.git
git push -u origin main
```

Затем:
1. Зайди на GitHub → твой репозиторий
2. Перейди в Actions
3. Выбери "Build iOS IPA"
4. Нажми "Run workflow"
5. Скачай артефакт после сборки

### Если есть Mac:

```bash
cd iOS
xcodebuild -project CameraStream.xcodeproj \
  -scheme CameraStream \
  -configuration Release \
  -sdk iphonesimulator \
  build
```

## 3. Использование

### Desktop (Windows):
1. Запусти `CameraStreamDesktop.exe`
2. Приложение будет ждать подключения iPhone

### iOS:
1. Установи IPA на iPhone (через Xcode или TestFlight)
2. Открой приложение
3. Выбери режим (Camera/Screen)
4. Выбери подключение (WiFi/USB)
5. Нажми "Start Streaming"

### Виртуальная камера для OBS:
1. В Desktop приложении нажми "Start Virtual Camera"
2. В OBS добавь источник → Video Capture Device
3. Выбери "CameraStream Virtual Camera"

## Требования

- **Desktop:** Windows 10/11, .NET 8.0
- **iOS:** iPhone с iOS 15.0+
- **Сеть:** iPhone и ПК в одной WiFi сети (для WiFi режима)

## Порты

- TCP 8888 - для передачи видео
- Убедись что порт открыт в файрволе

## Troubleshooting

### Desktop не видит iPhone:
- Проверь что оба устройства в одной сети
- Отключи файрвол временно
- Проверь IP адрес iPhone в настройках

### Виртуальная камера не работает:
- Установи OBS Virtual Camera
- Или запусти `install.bat` от администратора

### Низкое качество:
- В iOS коде измени `compressionQuality` в `NetworkManager.swift`
- Увеличь значение (0.8 → 0.95)
