#!/bin/bash

# Настройки
SOLUTION="Forgelum.Pathfinder.sln"         # Путь к вашему .sln файлу
PUBLISH_DIR="publish"
CONFIGURATION="Release"

# Очистка и создание каталога публикации
rm -rf "$PUBLISH_DIR"
mkdir -p "$PUBLISH_DIR"

# Извлечение путей к .csproj из .sln
PROJECTS=$(dotnet sln "$SOLUTION" list | grep '\.csproj$')

# Обработка каждого проекта
for PROJECT in $PROJECTS; do
  echo "▶ Сборка NuGet-пакета для $PROJECT..."
  dotnet build "$PROJECT"
  dotnet pack "$PROJECT" \
    -c "$CONFIGURATION" \
    -o "$PUBLISH_DIR" \
    -p:IncludeSymbols=true \
    -p:SymbolPackageFormat=snupkg \
    -p:GeneratePackageOnBuild=false

  if [ $? -ne 0 ]; then
    echo "❌ Ошибка при сборке $PROJECT"
    exit 1
  fi
done

echo ""
echo "✅ Все пакеты собраны в каталоге '$PUBLISH_DIR'"
