using Microsoft.Extensions.Configuration;
using Microsoft.Win32;
using System.Security.Cryptography;
using System.Text;

namespace SecMan.Model.Common
{
    public static class RegistryHelper
    {
        public static string RetrieveAndDecryptPassword(IConfigurationRoot configuration)
        {
            string? password = configuration["DBPassword"];

            if (password == null)
            {
                try
                {
                    string? registryPath = configuration["RegistryValues:DatabaseValues:RegistryPath"];
                    string? registryKey = configuration["RegistryValues:DatabaseValues:RegistryKey"];

                    using RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32);
                    {
                        using (RegistryKey? key = baseKey.OpenSubKey(registryPath))
                        {
                            if (key != null)
                            {
                                string? encryptedPasswordBase64 = key.GetValue(registryKey) as string;

                                if (!string.IsNullOrEmpty(encryptedPasswordBase64))
                                {
                                    byte[] encryptedData = Convert.FromBase64String(encryptedPasswordBase64);
                                    byte[] decryptedData = ProtectedData.Unprotect(
                                    encryptedData,
                                    null, // Optional entropy, must match encryption step
                                    DataProtectionScope.LocalMachine);

                                    string decryptedPassword = Encoding.UTF8.GetString(decryptedData);

                                    return decryptedPassword;
                                }
                                else
                                {
                                    throw new FormatException("DB password is not a valid non-empty string");
                                }
                            }
                            else
                            {
                                throw new InvalidOperationException($"Registry key for DB password not found.");
                            }
                        }
                    }
                }
                catch
                {
                    throw new UnauthorizedAccessException("Access to the registry key is denied. You may need administrative privileges.");
                }
            }
            else
            {
                return password;
            }
        }
    }
}
