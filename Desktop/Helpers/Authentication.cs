using System.Security.Cryptography;

namespace Desktop.Helpers
{
    public partial class Authentication : ObservableObject
    {
        [ObservableProperty]
        public partial string CodeString { get; private set; }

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

            result.CodeString = string.Join("", result._code!);

            return result;
        }

        public bool Verify(byte[] checking)
        {
            return checking.Length == 4 && checking.AsSpan().SequenceEqual(_code!);
        }
    }
}
