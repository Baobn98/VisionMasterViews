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
        private const string SharedSecret = "VisionViewers-Internal-License-Key-Secret-2026";
        private const string PayloadPrefix = "VisionViewers|offline-license|v2|";
        private const string Alphabet = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";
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
                var normalizedKey = NormalizeKey(key);
                if (normalizedKey.Length != 12) return false;

                var payload = Encoding.UTF8.GetBytes(PayloadPrefix + normalizedId);
                byte[] digest;
                using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SharedSecret)))
                    digest = hmac.ComputeHash(payload);

                var expected = EncodeKey(digest);
                var difference = 0;
                for (var i = 0; i < expected.Length; i++)
                    difference |= expected[i] ^ normalizedKey[i];
                return difference == 0;
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                return false;
            }
        }
        internal static bool Activate(string key, string machineId)
        {
            var normalizedKey = NormalizeKey(key);
            if (!IsLicensed(normalizedKey, machineId)) return false;
            AppSettingsService.SaveLicenseKey(normalizedKey);
            return true;
        }

        private static string NormalizeKey(string value) =>
            new string((value ?? string.Empty).Where(character => !char.IsWhiteSpace(character) && character != '-').ToArray()).ToUpperInvariant();

        private static string EncodeKey(byte[] digest)
        {
            var result = new StringBuilder(12);
            for (var group = 0; group < 12; group++)
            {
                var bit = group * 5;
                var byteIndex = bit / 8;
                var shift = bit % 8;
                var value = (digest[byteIndex] << 8) | digest[byteIndex + 1];
                result.Append(Alphabet[(value >> (11 - shift)) & 31]);
            }
            return result.ToString();
        }
    }
}
