using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Pr4
{
    /// <summary>
    /// Клас для шифрування та розшифрування даних за алгоритмом DES
    /// з підтримкою всіх режимів шифрування
    /// </summary>
    public class DESCryptography
    {
        /// <summary>
        /// Шифрує дані з файлу та зберігає результат у новий файл
        /// </summary>
        /// <param name="inputFile">Шлях до вхідного файлу</param>
        /// <param name="outputFile">Шлях до вихідного зашифрованого файлу</param>
        /// <param name="key">Ключ шифрування (8 байт для DES)</param>
        /// <param name="iv">Вектор ініціалізації (8 байт для DES)</param>
        /// <param name="mode">Режим шифрування</param>
        /// <returns>Повідомлення про результат операції</returns>
        public static string EncryptFile(string inputFile, string outputFile, string key, string iv, CipherMode mode)
        {
            try
            {
                // Перевірка довжини ключа та IV
                if (key.Length != 8)
                {
                    return "Помилка: Ключ повинен містити рівно 8 символів для DES";
                }

                if (iv.Length != 8)
                {
                    return "Помилка: Вектор ініціалізації повинен містити рівно 8 символів для DES";
                }

                // Створення криптопровайдера DES
                using (DESCryptoServiceProvider cryptic = new DESCryptoServiceProvider())
                {
                    cryptic.Key = ASCIIEncoding.ASCII.GetBytes(key);
                    cryptic.IV = ASCIIEncoding.ASCII.GetBytes(iv);
                    cryptic.Mode = mode;
                    cryptic.Padding = PaddingMode.PKCS7;

                    // Відкриття файлового потоку для запису
                    using (FileStream fsOut = new FileStream(outputFile, FileMode.Create, FileAccess.Write))
                    {
                        // Створення криптопотоку для запису
                        using (CryptoStream crStream = new CryptoStream(fsOut, cryptic.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            // Читання даних з вхідного файлу та запис у криптопотік
                            using (FileStream fsIn = new FileStream(inputFile, FileMode.Open, FileAccess.Read))
                            {
                                byte[] buffer = new byte[4096];
                                int bytesRead;
                                while ((bytesRead = fsIn.Read(buffer, 0, buffer.Length)) > 0)
                                {
                                    crStream.Write(buffer, 0, bytesRead);
                                }
                            }
                        }
                    }
                }

                return $"Файл успішно зашифровано! Режим: {mode}";
            }
            catch (Exception ex)
            {
                return $"Помилка при шифруванні: {ex.Message}";
            }
        }

        /// <summary>
        /// Розшифровує дані з файлу та зберігає результат у новий файл
        /// </summary>
        /// <param name="inputFile">Шлях до зашифрованого файлу</param>
        /// <param name="outputFile">Шлях до вихідного розшифрованого файлу</param>
        /// <param name="key">Ключ шифрування (8 байт для DES)</param>
        /// <param name="iv">Вектор ініціалізації (8 байт для DES)</param>
        /// <param name="mode">Режим шифрування</param>
        /// <returns>Повідомлення про результат операції</returns>
        public static string DecryptFile(string inputFile, string outputFile, string key, string iv, CipherMode mode)
        {
            try
            {
                // Перевірка довжини ключа та IV
                if (key.Length != 8)
                {
                    return "Помилка: Ключ повинен містити рівно 8 символів для DES";
                }

                if (iv.Length != 8)
                {
                    return "Помилка: Вектор ініціалізації повинен містити рівно 8 символів для DES";
                }

                // Створення криптопровайдера DES
                using (DESCryptoServiceProvider cryptic = new DESCryptoServiceProvider())
                {
                    cryptic.Key = ASCIIEncoding.ASCII.GetBytes(key);
                    cryptic.IV = ASCIIEncoding.ASCII.GetBytes(iv);
                    cryptic.Mode = mode;
                    cryptic.Padding = PaddingMode.PKCS7;

                    // Відкриття файлового потоку для читання
                    using (FileStream fsIn = new FileStream(inputFile, FileMode.Open, FileAccess.Read))
                    {
                        // Створення криптопотоку для читання
                        using (CryptoStream crStream = new CryptoStream(fsIn, cryptic.CreateDecryptor(), CryptoStreamMode.Read))
                        {
                            // Запис розшифрованих даних у вихідний файл
                            using (FileStream fsOut = new FileStream(outputFile, FileMode.Create, FileAccess.Write))
                            {
                                byte[] buffer = new byte[4096];
                                int bytesRead;
                                while ((bytesRead = crStream.Read(buffer, 0, buffer.Length)) > 0)
                                {
                                    fsOut.Write(buffer, 0, bytesRead);
                                }
                            }
                        }
                    }
                }

                return $"Файл успішно розшифровано! Режим: {mode}";
            }
            catch (Exception ex)
            {
                return $"Помилка при розшифруванні: {ex.Message}";
            }
        }

        /// <summary>
        /// Шифрує текстовий рядок та повертає зашифровані дані у вигляді байтів
        /// </summary>
        public static byte[] EncryptString(string plainText, string key, string iv, CipherMode mode)
        {
            if (key.Length != 8 || iv.Length != 8)
            {
                throw new ArgumentException("Ключ та IV повинні містити рівно 8 символів");
            }

            using (DESCryptoServiceProvider cryptic = new DESCryptoServiceProvider())
            {
                cryptic.Key = ASCIIEncoding.ASCII.GetBytes(key);
                cryptic.IV = ASCIIEncoding.ASCII.GetBytes(iv);
                cryptic.Mode = mode;
                cryptic.Padding = PaddingMode.PKCS7;

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream crStream = new CryptoStream(ms, cryptic.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        byte[] data = ASCIIEncoding.ASCII.GetBytes(plainText);
                        crStream.Write(data, 0, data.Length);
                    }
                    return ms.ToArray();
                }
            }
        }

        /// <summary>
        /// Розшифровує байти та повертає текстовий рядок
        /// </summary>
        public static string DecryptString(byte[] cipherText, string key, string iv, CipherMode mode)
        {
            if (key.Length != 8 || iv.Length != 8)
            {
                throw new ArgumentException("Ключ та IV повинні містити рівно 8 символів");
            }

            using (DESCryptoServiceProvider cryptic = new DESCryptoServiceProvider())
            {
                cryptic.Key = ASCIIEncoding.ASCII.GetBytes(key);
                cryptic.IV = ASCIIEncoding.ASCII.GetBytes(iv);
                cryptic.Mode = mode;
                cryptic.Padding = PaddingMode.PKCS7;

                using (MemoryStream ms = new MemoryStream(cipherText))
                {
                    using (CryptoStream crStream = new CryptoStream(ms, cryptic.CreateDecryptor(), CryptoStreamMode.Read))
                    {
                        using (StreamReader reader = new StreamReader(crStream))
                        {
                            return reader.ReadToEnd();
                        }
                    }
                }
            }
        }
    }
}

