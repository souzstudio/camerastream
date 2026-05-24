# StreamHelper - Стриминг экрана iOS в виртуальную камеру

Приложение для стриминга экрана iPhone/iPad на ПК в виртуальную камеру для OBS.

## Структура проекта

```
StreamHelper/
├── iOS/StreamHelper/          # iOS приложение
│   ├── StreamHelperApp.swift
│   ├── ContentView.swift
│   ├── ScreenStreamManager.swift
│   └── Info.plist
└── Desktop/StreamHelperDesktop/  # Windows приложение
    ├── Program.cs
    ├── MainForm.cs
    └── StreamHelperDesktop.csproj
```

## Как использовать

### На ПК (Windows):

1. Откройте `StreamHelper/Desktop/StreamHelperDesktop.sln` в Visual Studio
2. Запустите проект (F5)
3. Нажмите "Запустить сервер"
4. Запомните IP адрес, который показан в приложении

### На iPhone/iPad:

1. Откройте `StreamHelper/iOS/StreamHelper.xcodeproj` в Xcode
2. Подключите устройство и запустите приложение
3. Введите IP адрес ПК и порт (по умолчанию 9001)
4. Нажмите "Начать стрим экрана"
5. Разрешите захват экрана в системном диалоге

## Для OBS

После запуска стрима на ПК появится превью экрана iPhone. Для использования в OBS:

1. Установите виртуальную камеру (например, OBS Virtual Camera)
2. В StreamHelper будет отображаться поток с iPhone
3. Используйте Window Capture в OBS для захвата окна StreamHelper

## Требования

- **iOS**: iOS 14.0+, Xcode 14+
- **Windows**: .NET 8.0, Windows 10+
- Устройства должны быть в одной сети Wi-Fi

## Особенности

- Захват экрана в реальном времени через ReplayKit
- TCP соединение для низкой задержки
- Превью потока на ПК
- Простой интерфейс на обеих платформах
