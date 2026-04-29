# Как запушить на GitHub

## Шаг 1: Создай репозиторий на GitHub

1. Зайди на https://github.com/new
2. Repository name: `camerastream` (или любое другое имя)
3. Сделай его Public или Private
4. НЕ добавляй README, .gitignore, license (у нас уже есть)
5. Нажми "Create repository"

## Шаг 2: Запуш код

После создания репозитория выполни:

```bash
git push -u origin main
```

Если попросит логин/пароль:
- Username: `souzstudio`
- Password: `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`

## Шаг 3: Проверь GitHub Actions

1. Зайди на https://github.com/souzstudio/camerastream/actions
2. Увидишь 2 workflow:
   - Build iOS IPA
   - Build Desktop App
3. Они запустятся автоматически после push
4. Скачай артефакты после завершения

## Альтернатива: Использовать GitHub CLI

Если установлен `gh`:
```bash
gh repo create camerastream --public --source=. --remote=origin --push
```

## Если репозиторий уже существует

```bash
git remote set-url origin https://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@github.com/souzstudio/camerastream.git
git push -u origin main
```
