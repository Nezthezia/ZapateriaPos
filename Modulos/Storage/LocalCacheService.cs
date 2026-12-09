using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;

namespace Modulos.Storage
{
    public class LocalCacheService
    {
        private static readonly byte[] K = {
        0x4A, 0x91, 0x2F, 0x88, 0x13, 0xC4, 0x77, 0x5B,
        0x9E, 0x02, 0x6D, 0xB3, 0xF1, 0x39, 0x8A, 0x1C,
        0x55, 0xE7, 0x20, 0x94, 0x61, 0xD8, 0x0F, 0x43,
        0xB9, 0x72, 0x1E, 0xA5, 0x83, 0x3C, 0x6F, 0x2A
        };
        private readonly Guid id;

        private readonly string _filePath;

        public LocalCacheService()
        {
            string dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ZapateriaPos", "Cache"
        );
            Directory.CreateDirectory(dir);
            _filePath = Path.Combine(dir, "localCache.dat");

            id = GetOrCreate();
        }

        public string GetId()
        {
            return id.ToString();
        }

        private void Write(Guid value)
        {
            byte[] guidBytes = value.ToByteArray(); // Un GUID ocupa exactamente 16 bytes
            byte[] aesEncrypted;

            using (Aes aes = Aes.Create())
            {
                aes.Key = K;
                aes.GenerateIV(); // Vector de inicialización aleatorio cada vez

                using var ms = new MemoryStream();
                ms.Write(aes.IV, 0, aes.IV.Length); // Guardamos el IV al inicio
                using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(guidBytes, 0, guidBytes.Length);
                }
                aesEncrypted = ms.ToArray();
            }

            // Segunda capa: cifrado vinculado al usuario de Windows
            byte[] finalBytes = ProtectedData.Protect(aesEncrypted, null, DataProtectionScope.CurrentUser);
            File.WriteAllBytes(_filePath, finalBytes);
        }

        private Guid? Read()
        {
            if (!File.Exists(_filePath)) return null;

            try
            {
                byte[] fileBytes = File.ReadAllBytes(_filePath);
                byte[] aesEncrypted = ProtectedData.Unprotect(fileBytes, null, DataProtectionScope.CurrentUser);

                using Aes aes = Aes.Create();
                aes.Key = K;

                byte[] iv = new byte[16];
                Array.Copy(aesEncrypted, 0, iv, 0, 16);
                aes.IV = iv;

                using var ms = new MemoryStream(aesEncrypted, 16, aesEncrypted.Length - 16);
                using var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
                byte[] guidBytes = new byte[16];
                cs.ReadExactly(guidBytes, 0, 16);

                return new Guid(guidBytes);
            }
            catch
            {
                return null; // Si el usuario modificó el archivo, falla limpiamente
            }
        }

        private Guid GetOrCreate()
        {
            // 1. Intenta leer el GUID existente
            Guid? existing = Read();
            if (existing.HasValue && existing.Value != Guid.Empty)
            {
                return existing.Value;
            }

            // 2. Si no existe (usuario nuevo), genera uno y lo guarda cifrado
            Guid newGuid = Guid.NewGuid();
            Write(newGuid);
            return newGuid;
        }
    }
}
