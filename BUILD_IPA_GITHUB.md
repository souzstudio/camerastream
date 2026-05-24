# Как собрать IPA через GitHub Actions

## Быстрый старт

1. **Запушь код на GitHub**
   ```bash
   git add -A
   git commit -m "Update app"
   git push origin main
   ```

2. **Открой GitHub Actions**
   - Иди на https://github.com/souzstudio/camerastream
   - Кликни на вкладку **Actions** вверху
   - Увидишь список запущенных билдов

3. **Дождись окончания билда**
   - Билд занимает ~5-10 минут
   - Зеленая галочка ✓ = успешно
   - Красный крестик ✗ = ошибка

4. **Скачай IPA файл**
   - Кликни на успешный билд
   - Внизу страницы будет секция **Artifacts**
   - Скачай `CameraStream-IPA` (это zip архив)
   - Распакуй - внутри будет `CameraStream.ipa`

## Установка IPA на iPhone

### Способ 1: Sideloadly (самый простой)
1. Скачай Sideloadly: https://sideloadly.io/
2. Подключи iPhone к компьютеру
3. Открой Sideloadly
4. Перетащи IPA файл в окно
5. Введи свой Apple ID
6. Нажми Start
7. Готово!

### Способ 2: AltStore
1. Установи AltStore: https://altstore.io/
2. Подключи iPhone к компьютеру
3. Открой AltStore на iPhone
4. Нажми + и выбери IPA файл
5. Готово!

### Способ 3: Xcode (если есть Mac)
1. Открой Xcode
2. Window → Devices and Simulators
3. Выбери свой iPhone
4. Перетащи IPA в список приложений
5. Готово!

## Если билд упал с ошибкой

### Ошибка: "No space left on device"
- Это временная проблема GitHub
- Просто запусти билд заново:
  - Actions → выбери упавший билд → Re-run jobs

### Ошибка: "Certificate expired"
- Нужно обновить сертификат разработчика
- Или использовать бесплатный Apple ID (работает 7 дней)

### Ошибка: "Build failed"
- Открой билд и посмотри логи
- Обычно это ошибка в коде
- Исправь и запушь снова

## Автоматический билд

Билд запускается автоматически при каждом push в main ветку.

Если хочешь запустить вручную:
1. Actions → Build iOS App
2. Run workflow → Run workflow

## Что делает GitHub Actions

1. Поднимает macOS виртуалку
2. Устанавливает Xcode
3. Собирает iOS приложение
4. Создает IPA файл (unsigned - без подписи)
5. Загружает IPA как артефакт

## Срок хранения IPA

- GitHub хранит артефакты **90 дней**
- После этого они удаляются
- Скачай IPA и сохрани локально

## Полезные команды

```bash
# Посмотреть статус последнего билда
git log --oneline -1

# Запушить изменения и запустить билд
git add -A && git commit -m "Update" && git push

# Посмотреть все билды
# Открой: https://github.com/souzstudio/camerastream/actions
```

## Troubleshooting

**Q: Билд долго висит на "Waiting"**
A: GitHub может быть перегружен. Подожди 5-10 минут.

**Q: Не могу найти артефакт**
A: Артефакты появляются только после успешного билда (зеленая галочка).

**Q: IPA не устанавливается на iPhone**
A: Используй Sideloadly или AltStore - они автоматически подпишут приложение твоим Apple ID.

**Q: Приложение вылетает при запуске**
A: Проверь что ты доверился сертификату: Settings → General → VPN & Device Management → Trust.

## Ссылки

- GitHub Actions: https://github.com/souzstudio/camerastream/actions
- Sideloadly: https://sideloadly.io/
- AltStore: https://altstore.io/
