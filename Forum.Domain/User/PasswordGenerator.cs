using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Forum.Domain.User
{
    public class PasswordGenerator : IPasswordGenerator
    {
        private int PasswordLength;

        private RNGCryptoServiceProvider Provider;

        private static string CapitalLetters = "QWERTYUIOPASDFGHJKLZXCVBNM";
        private static string SmallLetters = "qwertyuiopasdfghjklzxcvbnm";
        private static string Digits = "0123456789";
        private static string SpecialCharacters = "!@#$%^&*()-_=+<,>.";
        private string AllChar = CapitalLetters + SmallLetters + Digits + SpecialCharacters;

        public PasswordGenerator(
            int passwordLength = 20
            )
        {
            this.PasswordLength = passwordLength;

            this.Provider = new RNGCryptoServiceProvider();
        }

        public string Generate()
        {
            StringBuilder sb = new StringBuilder();
            for(int i = 0; i < PasswordLength; i++)
            {
                sb = sb.Append(GenerateChar(AllChar));
            }

            return sb.ToString();
        }

        private char GenerateChar(string availableChars)
        {
            var byteArray = new byte[1];
            char c;
            do
            {
                this.Provider.GetBytes(byteArray);
                c = (char)byteArray[0];
            } while (!availableChars.Any(x => x == c));

            return c;
        }
    }
}
