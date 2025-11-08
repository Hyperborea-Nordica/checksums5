Imports System
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text

Module Program
    ''' <summary>
    ''' Главная точка входа для приложения.
    ''' </summary>
    Sub Main(args As String())
        ' Обработка аргументов командной строки
        If args.Length = 0 Then
            ShowUsage()
            Return
        End If

        Dim algorithm As String = "SHA256"
        Dim filePath As String = Nothing
        Dim outputFormat As String = "hex" ' hex или base64

        ' Парсинг аргументов
        Dim i As Integer = 0
        While i < args.Length
            Select Case args(i).ToLower()
                Case "-a", "--algorithm"
                    If i + 1 < args.Length Then
                        algorithm = args(i + 1).ToUpper()
                        i += 1
                    Else
                        Console.WriteLine("Ошибка: не указан алгоритм после -a")
                        ShowUsage()
                        Return
                    End If
                Case "-f", "--format"
                    If i + 1 < args.Length Then
                        outputFormat = args(i + 1).ToLower()
                        i += 1
                    Else
                        Console.WriteLine("Ошибка: не указан формат после -f")
                        ShowUsage()
                        Return
                    End If
                Case "-h", "--help"
                    ShowUsage()
                    Return
                Case Else
                    If filePath Is Nothing Then
                        filePath = args(i)
                    Else
                        Console.WriteLine($"Предупреждение: игнорирую дополнительный аргумент: {args(i)}")
                    End If
            End Select
            i += 1
        End While

        ' Проверка наличия пути к файлу
        If filePath Is Nothing Then
            Console.WriteLine("Ошибка: не указан путь к файлу")
            ShowUsage()
            Return
        End If

        ' Проверка существования файла
        If Not File.Exists(filePath) Then
            Console.WriteLine($"Ошибка: файл не найден: {filePath}")
            Return
        End If

        ' Вычисление контрольной суммы
        Try
            Dim calculator As New ChecksumCalculator()
            Dim checksum As String = calculator.ComputeChecksum(filePath, algorithm, outputFormat)
            
            If checksum IsNot Nothing Then
                Console.WriteLine($"{algorithm}: {checksum}")
            Else
                Console.WriteLine($"Ошибка: неизвестный алгоритм '{algorithm}'")
                ShowSupportedAlgorithms()
            End If
        Catch ex As Exception
            Console.WriteLine($"Ошибка при вычислении контрольной суммы: {ex.Message}")
        End Try
    End Sub

    ''' <summary>
    ''' Выводит справку по использованию программы.
    ''' </summary>
    Sub ShowUsage()
        Console.WriteLine("Использование: Checksums5.exe [опции] <путь_к_файлу>")
        Console.WriteLine()
        Console.WriteLine("Опции:")
        Console.WriteLine("  -a, --algorithm <алгоритм>  Алгоритм хеширования (MD5, SHA1, SHA256, SHA384, SHA512)")
        Console.WriteLine("                             По умолчанию: SHA256")
        Console.WriteLine("  -f, --format <формат>       Формат вывода (hex, base64)")
        Console.WriteLine("                             По умолчанию: hex")
        Console.WriteLine("  -h, --help                  Показать эту справку")
        Console.WriteLine()
        Console.WriteLine("Примеры:")
        Console.WriteLine("  Checksums5.exe file.txt")
        Console.WriteLine("  Checksums5.exe -a MD5 file.txt")
        Console.WriteLine("  Checksums5.exe -a SHA512 -f base64 file.txt")
        Console.WriteLine()
        ShowSupportedAlgorithms()
    End Sub

    ''' <summary>
    ''' Выводит список поддерживаемых алгоритмов.
    ''' </summary>
    Sub ShowSupportedAlgorithms()
        Console.WriteLine("Поддерживаемые алгоритмы:")
        Console.WriteLine("  MD5     - Message Digest 5 (128 бит, устарел)")
        Console.WriteLine("  SHA1    - Secure Hash Algorithm 1 (160 бит, устарел)")
        Console.WriteLine("  SHA256  - Secure Hash Algorithm 256 (256 бит, рекомендуется)")
        Console.WriteLine("  SHA384  - Secure Hash Algorithm 384 (384 бит)")
        Console.WriteLine("  SHA512  - Secure Hash Algorithm 512 (512 бит)")
    End Sub
End Module

''' <summary>
''' Класс для вычисления контрольных сумм файлов.
''' </summary>
Public Class ChecksumCalculator
    ''' <summary>
    ''' Вычисляет контрольную сумму файла с использованием указанного алгоритма.
    ''' </summary>
    ''' <param name="filePath">Путь к файлу</param>
    ''' <param name="algorithm">Название алгоритма (MD5, SHA1, SHA256, SHA384, SHA512)</param>
    ''' <param name="outputFormat">Формат вывода (hex или base64)</param>
    ''' <returns>Контрольная сумма в указанном формате или Nothing в случае ошибки</returns>
    Public Function ComputeChecksum(filePath As String, algorithm As String, outputFormat As String) As String
        Try
            Dim hashAlgorithm As HashAlgorithm = GetHashAlgorithm(algorithm)
            If hashAlgorithm Is Nothing Then
                Return Nothing
            End If

            Using hashAlgorithm
                Using fileStream As FileStream = File.OpenRead(filePath)
                    Dim hashBytes As Byte() = hashAlgorithm.ComputeHash(fileStream)
                    
                    Select Case outputFormat.ToLower()
                        Case "hex"
                            Return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant()
                        Case "base64"
                            Return Convert.ToBase64String(hashBytes)
                        Case Else
                            ' По умолчанию hex
                            Return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant()
                    End Select
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception($"Ошибка при вычислении контрольной суммы: {ex.Message}", ex)
        End Try
    End Function

    ''' <summary>
    ''' Создает экземпляр HashAlgorithm для указанного алгоритма.
    ''' </summary>
    ''' <param name="algorithm">Название алгоритма</param>
    ''' <returns>Экземпляр HashAlgorithm или Nothing, если алгоритм не поддерживается</returns>
    Private Function GetHashAlgorithm(algorithm As String) As HashAlgorithm
        Select Case algorithm.ToUpper()
            Case "MD5"
                Return MD5.Create()
            Case "SHA1"
                Return SHA1.Create()
            Case "SHA256"
                Return SHA256.Create()
            Case "SHA384"
                Return SHA384.Create()
            Case "SHA512"
                Return SHA512.Create()
            Case Else
                Return Nothing
        End Select
    End Function
End Class

