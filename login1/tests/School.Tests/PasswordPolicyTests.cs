using School.Shared.Security;
using Xunit;

namespace School.Tests
{
    public class PasswordPolicyTests
    {
        [Fact]
        public void StrongPassword_Passes() => Assert.True(PasswordPolicy.IsValid("Nouakchott#2026"));

        [Theory]
        [InlineData("short1A!")]
        [InlineData("alllowercase1!")]
        [InlineData("ALLUPPERCASE1!")]
        [InlineData("NoDigitsHere!!")]
        [InlineData("NoSymbolHere123")]
        [InlineData("admin123")]
        public void WeakPasswords_Fail(string pwd) => Assert.False(PasswordPolicy.IsValid(pwd));

        [Fact]
        public void Errors_AreLocalized()
        {
            var ar = PasswordPolicy.Validate("weak", "ar");
            var fr = PasswordPolicy.Validate("weak", "fr");
            Assert.NotEmpty(ar);
            Assert.NotEmpty(fr);
            Assert.Contains(ar, e => e.Contains("كلمة المرور"));
            Assert.Contains(fr, e => e.Contains("mot de passe"));
        }
    }
}
