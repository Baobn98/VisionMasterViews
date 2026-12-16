using System;
using System.Security.Cryptography;
using System.Text;

namespace GetLicense
{
    internal static class LicenseKeyIssuer
    {
        private const string SharedSecret = "VisionViewers-Internal-License-Key-Secret-2026";
        private const string PayloadPrefix = "VisionViewers|offline-license|v2|";
        private const string Alphabet = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";
        private const string InvalidUuid = "FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF";

        internal static string Create(string value)
        {
            Guid machineId;
            if (!Guid.TryParse(value?.Trim(), out machineId) || machineId == Guid.Empty ||
                machineId.ToString("D").Equals(InvalidUuid, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Enter a valid SMBIOS UUID.", nameof(value));

            var payload = Encoding.UTF8.GetBytes(PayloadPrefix + machineId.ToString("D").ToUpperInvariant());
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SharedSecret)))
                return EncodeKey(hmac.ComputeHash(payload));
        }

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
