using SettlementPlatform.Infrastructure.Security;
using Xunit;

namespace SettlementPlatform.Tests.Security;

public class Pbkdf2PasswordHasherTests
{
    private readonly Pbkdf2PasswordHasher _hasher = new();

    [Fact]
    public void Hash_ThenVerify_Succeeds()
    {
        var (hash, salt) = _hasher.Hash("Password123!");
        Assert.True(_hasher.Verify("Password123!", hash, salt));
    }

    [Fact]
    public void Verify_WrongPassword_Fails()
    {
        var (hash, salt) = _hasher.Hash("Password123!");
        Assert.False(_hasher.Verify("wrong-password", hash, salt));
    }

    [Fact]
    public void Hash_ProducesUniqueSalts()
    {
        var (hash1, salt1) = _hasher.Hash("samepassword");
        var (hash2, salt2) = _hasher.Hash("samepassword");
        Assert.NotEqual(salt1, salt2);
        Assert.NotEqual(hash1, hash2);
    }

    [Fact]
    public void Verify_MalformedHash_ReturnsFalseInsteadOfThrowing()
    {
        Assert.False(_hasher.Verify("whatever", "not-base64!!", "also-bad!!"));
    }
}
