using System;
using System.Linq;
using System.Management;
using System.Security.Cryptography;
using System.Text;
using VisionViewers.SqlLite;

namespace VisionViewers.Services
{
    internal static class LicenseService
    {
        private const string PublicKeyXml = @"<RSAKeyValue><Modulus>xqWLrZqO7iRTRT4YCKRVAwQW91QBqnhagwDlDfgMCfySHl14AU2AhS+drjqQi9ITC89e2PQUfTfZn0Ep65K+dpAl/ybGgpkYVrgNsL1boKRKwIUdUbiW4di9ssh0yaRlBJhFU849jX0m2rdp757AD6rZapr2BS+LJk7mboUwp9ae0yDBDbBPF9JZWyMT0HUL7jw/w260opd7dlPrY8bZCQ/3AoeUqigpSE8Q4bI4U5CcyAwr3qFCzUlyX3LxduLYyBElv9MgOR2O6xGwBflm5ohWBEkpCL9/VlhqDJZKCmKO+MJU6wfMj1aGIMFPTyue/hcZMX2tWx+7aFnL+eyaSQ==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
        private const string PayloadPrefix = "VisionViewers|offline-license|v1|";
        private static readonly Guid InvalidUuid = new Guid("FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF");

        internal static string GetMachineId()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT UUID FROM Win32_ComputerSystemProduct"))
                using (var results = searcher.Get())
                {
                    foreach (ManagementObject item in results)
                    {
                        using (item)
                        {
                            var value = Convert.ToString(item["UUID"]);
                            return NormalizeMachineId(value);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Could not read this computer's SMBIOS UUID.", ex);
            }

            throw new InvalidOperationException("This computer did not provide an SMBIOS UUID.");
        }

        internal static string NormalizeMachineId(string value)
        {
            Guid machineId;
            if (!Guid.TryParse(value?.Trim(), out machineId) || machineId == Guid.Empty || machineId == InvalidUuid)
                throw new ArgumentException("Enter a valid SMBIOS UUID.", nameof(value));
            return machineId.ToString("D").ToUpperInvariant();
        }

        internal static bool IsLicensed(string key, string machineId)
        {
            try
            {
                var normalizedId = NormalizeMachineId(machineId);
                var signature = Convert.FromBase64String(RemoveWhitespace(key));
                using (var rsa = new RSACryptoServiceProvider())
                {
                    rsa.PersistKeyInCsp = false;
                    rsa.FromXmlString(PublicKeyXml);
                    return rsa.VerifyData(Encoding.UTF8.GetBytes(PayloadPrefix + normalizedId),
                        CryptoConfig.MapNameToOID("SHA256"), signature);
                }
            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is CryptographicException || ex is InvalidOperationException)
            {
                return false;
            }
        }

        internal static bool Activate(string key, string machineId)
        {
            var normalizedKey = RemoveWhitespace(key);
            if (!IsLicensed(normalizedKey, machineId)) return false;
            AppSettingsService.SaveLicenseKey(normalizedKey);
            return true;
        }

        private static string RemoveWhitespace(string value) =>
            new string((value ?? string.Empty).Where(character => !char.IsWhiteSpace(character)).ToArray());
    }
}