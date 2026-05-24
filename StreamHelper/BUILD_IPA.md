# Сборка IPA для StreamHelper

## Требования
- macOS с Xcode 14+
- Apple Developer аккаунт
- Сертификаты для подписи приложения

## Способ 1: Через Xcode (рекомендуется)

1. Откройте `StreamHelper/iOS/StreamHelper.xcodeproj` в Xcode
2. Выберите свою команду разработки в Signing & Capabilities
3. Подключите iPhone/iPad или выберите Any iOS Device
4. Product → Archive
5. После архивации нажмите "Distribute App"
6. Выберите метод распространения (Ad Hoc, Development, или App Store)
7. Следуйте инструкциям мастера экспорта

## Способ 2: Через командную строку

```bash
# Перейдите в папку проекта
cd StreamHelper/iOS

# Создайте архив
xcodebuild -project StreamHelper.xcodeproj \
  -scheme StreamHelper \
  -configuration Release \
  -archivePath ./build/StreamHelper.xcarchive \
  archive

# Экспортируйте IPA
xcodebuild -exportArchive \
  -archivePath ./build/StreamHelper.xcarchive \
  -exportPath ./build \
  -exportOptionsPlist ExportOptions.plist
```

## Способ 3: Через GitHub Actions

Используйте workflow из `.github/workflows/build-ios.yml` для автоматической сборки.

## Установка на устройство

### Через Xcode:
1. Window → Devices and Simulators
2. Выберите устройство
3. Перетащите IPA файл в список приложений

### Через Finder (iOS 16+):
1. Подключите устройство к Mac
2. Откройте Finder
3. Выберите устройство в боковой панели
4. Перетащите IPA в окно Finder

### Через сторонние инструменты:
- AltStore
- Sideloadly
- iOS App Signer

## Примечания

- Для установки на устройство нужен профиль provisioning
- Ad Hoc сборки работают только на зарегистрированных устройствах
- Development сборки требуют Xcode для установки
- App Store сборки проходят через App Store Connect
