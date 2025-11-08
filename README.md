# Checksums5 - Консольная утилита для подсчёта контрольных сумм

Консольная утилита на VB.NET для Visual Studio 2015, предназначенная для вычисления контрольных сумм файлов.

## Поддерживаемые алгоритмы

Утилита поддерживает следующие алгоритмы хеширования (доступны в .NET Framework без дополнительных библиотек):

- **MD5** - Message Digest 5 (128 бит, устарел, не рекомендуется для новых проектов)
- **SHA1** - Secure Hash Algorithm 1 (160 бит, устарел)
- **SHA256** - Secure Hash Algorithm 256 (256 бит, **рекомендуется**)
- **SHA384** - Secure Hash Algorithm 384 (384 бит)
- **SHA512** - Secure Hash Algorithm 512 (512 бит)

## Требования

- Visual Studio 2015 или выше
- .NET Framework 4.5 или выше
- MSBuild 14.0 или выше

## Сборка проекта

### Через Visual Studio 2015:

1. Откройте файл `Checksums5.sln` в Visual Studio 2015
2. Выберите конфигурацию сборки (Debug или Release)
3. Нажмите `Build` → `Build Solution` (или `Ctrl+Shift+B`)

### Через командную строку (MSBuild):

```cmd
"C:\Program Files (x86)\MSBuild\14.0\Bin\MSBuild.exe" Checksums5.sln /p:Configuration=Release
```

Или если MSBuild находится в PATH:

```cmd
msbuild Checksums5.sln /p:Configuration=Release
```

Собранный исполняемый файл будет находиться в папке `Checksums5\bin\Release\` или `Checksums5\bin\Debug\`.

## Использование

### Базовое использование:

```cmd
Checksums5.exe файл.txt
```

Использует алгоритм SHA256 по умолчанию и выводит результат в формате hex.

### С указанием алгоритма:

```cmd
Checksums5.exe -a MD5 файл.txt
Checksums5.exe -a SHA512 файл.txt
```

### С указанием формата вывода:

```cmd
Checksums5.exe -a SHA256 -f base64 файл.txt
Checksums5.exe -a MD5 -f hex файл.txt
```

### Просмотр справки:

```cmd
Checksums5.exe --help
Checksums5.exe -h
```

## Параметры командной строки

- `-a, --algorithm <алгоритм>` - Алгоритм хеширования (MD5, SHA1, SHA256, SHA384, SHA512). По умолчанию: SHA256
- `-f, --format <формат>` - Формат вывода (hex, base64). По умолчанию: hex
- `-h, --help` - Показать справку

## Примеры вывода

### Формат hex (по умолчанию):
```
SHA256: 5d41402abc4b2a76b9719d911017c59228ea7a3f4a05b5fbd8b9c8e8a0e1e5d5
```

### Формат base64:
```
SHA256: XUEgKrxLK6drlxndEQF8WSKO6no/SgW1+9i5yOiODh5d
```

## Примечания

- Все алгоритмы используют встроенные классы из `System.Security.Cryptography`
- Для больших файлов вычисление может занять некоторое время
- Алгоритмы MD5 и SHA1 считаются устаревшими и не рекомендуется использовать их для новых проектов
- Рекомендуется использовать SHA256 или SHA512 для обеспечения безопасности

