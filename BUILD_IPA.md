# Как собрать IPA файл

## Вариант 1: GitHub Actions (Рекомендуется)

1. Создай репозиторий на GitHub
2. Запуш код:
```bash
git init
git add .
git commit -m "Initial commit"
git branch -M main
git remote add origin https://github.com/YOUR_USERNAME/YOUR_REPO.git
git push -u origin main
```

3. Зайди в GitHub → Actions → Build iOS IPA
4. Нажми "Run workflow"
5. Скачай артефакт `CameraStream-IPA-Simulator`

**Примечание:** Это будет симулятор билд. Для реального устройства нужен Apple Developer аккаунт.

## Вариант 2: Облачные сервисы

### Codemagic (Бесплатно 500 минут/месяц)
1. Зарегистрируйся на https://codemagic.io
2. Подключи GitHub репозиторий
3. Выбери iOS проект
4. Настрой workflow
5. Запусти сборку

### Bitrise (Бесплатно)
1. Зарегистрируйся на https://bitrise.io
2. Добавь проект из GitHub
3. Выбери iOS workflow
4. Запусти сборку

## Вариант 3: Удаленный Mac

Если есть доступ к Mac (друг, работа, аренда):

```bash
# На Mac
git clone YOUR_REPO_URL
cd YOUR_REPO/iOS
xcodebuild -project CameraStream.xcodeproj \
  -scheme CameraStream \
  -configuration Release \
  -archivePath build/CameraStream.xcarchive \
  archive
```

## Вариант 4: Hackintosh / Виртуальная машина

⚠️ Нарушает лицензию Apple, используй на свой риск

1. Установи macOS в VirtualBox/VMware
2. Установи Xcode
3. Собери проект

## Для реального устройства нужно:

1. **Apple Developer Account** ($99/год)
   - https://developer.apple.com

2. **Provisioning Profile**
   - Создай в Apple Developer Portal
   - Добавь в Xcode

3. **Code Signing Certificate**
   - Создай в Keychain Access на Mac
   - Загрузи в Apple Developer Portal

4. **Обнови ExportOptions.plist**
```xml
<key>teamID</key>
<string>YOUR_TEAM_ID</string>
```

## Быстрый тест без Mac

Используй **Expo** или **React Native** для кросс-платформенной разработки:
- Expo Go app для тестирования
- EAS Build для сборки IPA в облаке

## Рекомендация

Для твоего случая лучше всего:
1. Запушить в GitHub
2. Использовать GitHub Actions (уже настроен)
3. Скачать симулятор билд для тестирования
4. Когда будет готов к релизу - купить Apple Developer и собрать для реального устройства
