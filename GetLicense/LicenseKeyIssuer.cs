using System;
using System.Security.Cryptography;
using System.Text;

namespace GetLicense
{
    internal static class LicenseKeyIssuer
    {
        private const string PrivateKeyXml = @"<RSAKeyValue><Modulus>xqWLrZqO7iRTRT4YCKRVAwQW91QBqnhagwDlDfgMCfySHl14AU2AhS+drjqQi9ITC89e2PQUfTfZn0Ep65K+dpAl/ybGgpkYVrgNsL1boKRKwIUdUbiW4di9ssh0yaRlBJhFU849jX0m2rdp757AD6rZapr2BS+LJk7mboUwp9ae0yDBDbBPF9JZWyMT0HUL7jw/w260opd7dlPrY8bZCQ/3AoeUqigpSE8Q4bI4U5CcyAwr3qFCzUlyX3LxduLYyBElv9MgOR2O6xGwBflm5ohWBEkpCL9/VlhqDJZKCmKO+MJU6wfMj1aGIMFPTyue/hcZMX2tWx+7aFnL+eyaSQ==</Modulus><Exponent>AQAB</Exponent><P>3EMjvfNBefLCAHnt/uspY1wvqO/lD942B0S1+FpsxNu4qbepYNfyR2uX1hubzvbLTL1boqTE0AuP0mWXjXN87uHBT1Umwkk0G+ASnqvJ6YBhrfASwMpUOb1Cz5abP24TcZn7g0lLBKiy2mSqxsDJoxV1KzYqhJJ+rXznHDh4Dcc=</P><Q>5uCTZUDXXDb9x5jPVFpPRJ4TDhBCTx9sLGYwf/5gjLA+UOshO6vkNko3B6DbHJLWIT9d6IZXEjmMy3FE1l2gr0aJIpdYIyRKdmfHLC3uR66+7TlmGwqKj4DXxFYmV3G9vRM8dEOjMxl5D47D5D8tdFjNQJYRYV118445voVQV28=</Q><DP>KkQ395tWVTBgSfcb1G8L4iUugByIuCLL+1kUEjRH6v6+0NKNjifiNhJPcKabn3t8R52OmAdGPSX600TrcBlZP/3SOob8iQvDFBZLfGc6t7QLCnWnI5ev0eSfjXY5FFLrKEGEIg1Od/ZnW8E1hC46gzD66u/Z+NajuGbfcmrjnsE=</DP><DQ>CWfw2Vkw7PLYl/8jwz4CqLr/77y91tdi4tQu+af1awXrJATQT8wK+iM/5rGo+5sH2kbonoaKmZV6pPcyZMFfwIRRJfWgg54A4p4LwUMFyCnYYXXLMSLWzk3jfH4+BaX+outbtSjkRzqscfPRC0V/ppPPmOgEQUE7gvayZ46q3UU=</DQ><InverseQ>Sup6c8hpWUJdE0LuvPXHLcJCwjtDz+CGGfY9Vf3/15NyYOW8rQqElvSQUiJvgdI5dwoeIe23hCUIrdl0Vi3qXeqJBqtLM/OlSCuCuMQfZtLzlG75rJ0M6e8isM6LsxPP2EWgxjR21aEy9Y8eCRYYGOFCZx2ii0QoVV5mJCH8fkI=</InverseQ><D>gQFHmcGzKwLaNTCjKRGXx/Ki+5JJ1qx8k3FET/MT1nR5bFDlO2tamKQYseqErtkJ13SfsyOoHr3jjaIjGELfgF4S3wYOiwfjn4W+FlaTJ9sqVKbeKJFJI3i/kVjPR5iEphxBgbCBlt59GjNdD+m37zTUJ4BlX27F3mYFDidfNs9ssBlWEtZlCa9zPGIgTeKlAu++Gpu8Cfnk2z7EJI9ypxJP69jsCu6lDupEzNwa/VVgvVh21r86tpTunZmwecSBUvwXEpoz6MLibRlCsp/Sw74QwkPer18ywsF9yoQ2quFoeQZtpkvUr/0JGgH+hRWnKAhFZ2n1mSqP35S4TYdyFQ==</D></RSAKeyValue>";
        private const string PayloadPrefix = "VisionViewers|offline-license|v1|";
        private static readonly Guid InvalidUuid = new Guid("FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF");

        internal static string Create(string value)
        {
            Guid machineId;
            if (!Guid.TryParse(value?.Trim(), out machineId) || machineId == Guid.Empty || machineId == InvalidUuid)
                throw new ArgumentException("Enter a valid SMBIOS UUID.", nameof(value));

            var payload = Encoding.UTF8.GetBytes(PayloadPrefix + machineId.ToString("D").ToUpperInvariant());
            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.PersistKeyInCsp = false;
                rsa.FromXmlString(PrivateKeyXml);
                return Convert.ToBase64String(rsa.SignData(payload, CryptoConfig.MapNameToOID("SHA256")));
            }
        }
    }
}