using System.Security.Cryptography;

namespace Desktop.Helpers
{
    public class Authentication
    {
        private byte[]? _code;

        public static Authentication Create()
        {
            Authentication result = new()
            {
                _code = new byte[4]
            };

            for (int i = 0; i < result._code.Length; i++)
            {
                result._code[i] = (byte)RandomNumberGenerator.GetInt32(0, 10);
            }

            return result;
        }

        public string GetCode()
        {
            return string.Join("", _code!);
        }

        public bool Verify(byte[] checking)
        {
            return checking.Length == 4 && checking.AsSpan().SequenceEqual(_code!);
        }
    }
}
