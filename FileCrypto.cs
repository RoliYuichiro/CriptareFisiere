using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace CriptareFisiere
{
    internal static class FileCrypto
    {
        public static SymmetricAlgorithm CreateAlgorithm(string name)
        {
            switch (name)
            {
                case "DES": return new DESCryptoServiceProvider();
                case "TripleDES": return new TripleDESCryptoServiceProvider();
                case "AES": return new AesCryptoServiceProvider();
                case "Rijndael": return new RijndaelManaged();
                case "RC2": return new RC2CryptoServiceProvider();
                default: throw new ArgumentException("Algoritm necunoscut.");
            }
        }

        // Valorile sunt introduse ca octeti zecimali, separati prin spatii.
        public static byte[] ParseBytes(string text, string field)
        {
            string[] parts = text.Split(new[] { ' ', '\t', '\r', '\n', ',', ';' },
                StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
                throw new FormatException("Campul " + field + " este gol.");
            byte[] result = new byte[parts.Length];
            for (int i = 0; i < parts.Length; i++)
                if (!byte.TryParse(parts[i], NumberStyles.None, CultureInfo.InvariantCulture, out result[i]))
                    throw new FormatException(field + ": fiecare valoare trebuie sa fie intre 0 si 255.");
            return result;
        }

        public static string FormatBytes(byte[] bytes)
        {
            return string.Join(" ", bytes.Select(b => b.ToString(CultureInfo.InvariantCulture)));
        }

        public static void Transform(string inputPath, string outputPath, string algorithmName,
            CipherMode mode, PaddingMode padding, byte[] key, byte[] iv, bool encrypt, bool overwrite)
        {
            inputPath = Path.GetFullPath(inputPath);
            outputPath = Path.GetFullPath(outputPath);
            if (string.Equals(inputPath, outputPath, StringComparison.OrdinalIgnoreCase))
                throw new IOException("Fisierul de intrare si cel de iesire trebuie sa fie diferite.");
            if (!File.Exists(inputPath)) throw new FileNotFoundException("Fisierul de intrare nu exista.");
            string folder = Path.GetDirectoryName(outputPath);
            if (!Directory.Exists(folder)) throw new DirectoryNotFoundException("Directorul de iesire nu exista.");
            if (mode == CipherMode.OFB || mode == CipherMode.CTS)
                throw new NotSupportedException("Modul " + mode + " nu este implementat de furnizorii .NET folositi in acest proiect.");

            using (SymmetricAlgorithm algorithm = CreateAlgorithm(algorithmName))
            {
                if (!algorithm.ValidKeySize(key.Length * 8))
                    throw new CryptographicException("Lungime invalida pentru cheia " + algorithmName + ".");
                if (mode != CipherMode.ECB && iv.Length != algorithm.BlockSize / 8)
                    throw new CryptographicException("IV trebuie sa aiba " + algorithm.BlockSize / 8 + " octeti.");
                algorithm.Mode = mode;
                algorithm.Padding = padding;
                if (mode == CipherMode.CFB) algorithm.FeedbackSize = 8;
                algorithm.Key = key; // .NET verifica inclusiv cheile slabe DES/TripleDES.
                if (mode != CipherMode.ECB) algorithm.IV = iv;

                // Scriem intr-un fisier temporar; nu distrugem rezultatul existent la o eroare.
                string tempPath = Path.Combine(folder, ".criptare-" + Guid.NewGuid().ToString("N") + ".tmp");
                try
                {
                    using (ICryptoTransform transform = encrypt ? algorithm.CreateEncryptor() : algorithm.CreateDecryptor())
                    using (FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    using (FileStream output = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write))
                    using (CryptoStream crypto = new CryptoStream(output, transform, CryptoStreamMode.Write))
                    {
                        input.CopyTo(crypto);
                        crypto.FlushFinalBlock();
                    }
                    if (overwrite && File.Exists(outputPath)) File.Replace(tempPath, outputPath, null);
                    else File.Move(tempPath, outputPath);
                }
                finally
                {
                    if (File.Exists(tempPath)) File.Delete(tempPath);
                }
            }
        }
    }
}
