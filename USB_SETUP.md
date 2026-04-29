# USB Подключение iPhone к ПК

## Способ 1: Через iTunes (проще)

1. Подключи iPhone к ПК через USB
2. Открой iTunes (или Finder на Mac)
3. Убедись что iPhone доверяет компьютеру

4. Скачай и установи **iproxy** (USB туннелинг):
   - Скачай: https://github.com/libimobiledevice/libimobiledevice/releases
   - Или через Chocolatey: `choco install libimobiledevice`

5. Запусти в командной строке:
```bash
iproxy 8888 8888
```

6. В iOS приложении введи IP: `127.0.0.1`
7. Нажми Start Streaming

## Способ 2: Через WiFi (проще всего)

1. Подключи iPhone и ПК к одной WiFi сети

2. Узнай IP адрес ПК:
   - Windows: `ipconfig` в cmd
   - Найди IPv4 адрес (например 192.168.1.100)

3. В iOS приложении:
   - Нажми на "Server: 192.168.1.100"
   - Введи IP адрес твоего ПК
   - Выбери WiFi
   - Нажми Start Streaming

4. На ПК запусти Desktop приложение

## Если не работает:

1. **Отключи файрвол** на ПК временно
2. **Проверь порт 8888** открыт:
   ```bash
   netstat -an | findstr 8888
   ```
3. **Перезапусти** оба приложения

## Быстрый тест WiFi:

1. На ПК запусти Desktop приложение
2. На iPhone введи IP ПК (смотри в настройках WiFi на ПК)
3. Start Streaming
4. Должно подключиться за 2-3 секунды
