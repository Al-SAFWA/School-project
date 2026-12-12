using School.Shared.Security;
using Xunit;

namespace School.Tests
{
    public class PasswordHasherTests
    {
        [Fact]
        public void Hash_IsSaltedAndVerifiable()
        {
            var h1 = PasswordHasher.Hash("Str0ng!Passw0rd");
            var h2 = PasswordHasher.Hash("Str0ng!Passw0rd");

            Assert.NotEqual(h1, h2);                       // Salt عشوائي لكل مرة
            Assert.True(PasswordHasher.Verify("Str0ng!Passw0rd", h1));
            Assert.True(PasswordHasher.Verify("Str0ng!Passw0rd", h2));
            Assert.False(PasswordHasher.Verify("wrong", h1));
        }

        [Theory]
        [InlineData("")]
        [InlineData("PBKDF2$210000$bad")]
        [InlineData("MD5$1$a$b")]
        public void Verify_RejectsMalformedHashes(string stored)
        {
            Assert.False(PasswordHasher.Verify("anything", stored));
        }

        [Fact]
        public void SeededAdminHash_Verifies()
        {
            const string seed = "PBKDF2$210000$nypxDFTjGL1EB2qVMcgOcg==$TCUY38jLF2IqNIrpDn6ZaMQjz9eACj0J+35G5FZEK70=";
            Assert.True(PasswordHasher.Verify("ChangeMe!2026", seed));
            Assert.False(PasswordHasher.Verify("changeme!2026", seed));
        }
    }
}
