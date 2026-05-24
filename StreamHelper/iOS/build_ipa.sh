#!/bin/bash

# Скрипт для сборки IPA

set -e

PROJECT_DIR="$(cd "$(dirname "$0")" && pwd)"
BUILD_DIR="$PROJECT_DIR/build"
ARCHIVE_PATH="$BUILD_DIR/StreamHelper.xcarchive"
EXPORT_PATH="$BUILD_DIR"

echo "🚀 Начинаем сборку StreamHelper..."

# Очистка предыдущих сборок
if [ -d "$BUILD_DIR" ]; then
    echo "🧹 Очистка предыдущих сборок..."
    rm -rf "$BUILD_DIR"
fi

mkdir -p "$BUILD_DIR"

# Создание архива
echo "📦 Создание архива..."
xcodebuild -project StreamHelper.xcodeproj \
    -scheme StreamHelper \
    -configuration Release \
    -archivePath "$ARCHIVE_PATH" \
    -destination 'generic/platform=iOS' \
    archive \
    CODE_SIGN_IDENTITY="" \
    CODE_SIGNING_REQUIRED=NO \
    CODE_SIGNING_ALLOWED=NO

# Экспорт IPA
echo "📤 Экспорт IPA..."
xcodebuild -exportArchive \
    -archivePath "$ARCHIVE_PATH" \
    -exportPath "$EXPORT_PATH" \
    -exportOptionsPlist ExportOptions.plist

echo "✅ Сборка завершена!"
echo "📍 IPA файл: $EXPORT_PATH/StreamHelper.ipa"
