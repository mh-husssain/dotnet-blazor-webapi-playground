using webapi.Application.Security;

namespace webapi.Tests;

public class PasswordHasherTests
{
    private readonly PasswordHasher _hasher = new();

    [Fact]
    public void Verify_AcceptsTheOriginalPassword()
    {
        var stored = _hasher.Hash("correct horse battery staple");

        Assert.True(_hasher.Verify("correct horse battery staple", stored));
    }

    [Fact]
    public void Verify_RejectsADifferentPassword()
    {
        var stored = _hasher.Hash("correct horse battery staple");

        Assert.False(_hasher.Verify("Correct horse battery staple", stored));
    }

    [Fact]
    public void Hash_UsesAFreshSaltEachTime()
    {
        Assert.NotEqual(_hasher.Hash("same-password"), _hasher.Hash("same-password"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("no-separator")]
    [InlineData("too.many.parts")]
    [InlineData("not base64!.also not base64!")]
    public void Verify_ReturnsFalseForMalformedStoredHash(string stored)
    {
        Assert.False(_hasher.Verify("password", stored));
    }
}
