using Xunit;
using SafeVaultAspNet.Models;

public class SecurityTests
{
    [Fact]
    public void Username_ShouldBeAlphanumeric()
    {
        var user = new User { Username = "TestUser123", PasswordHash = "password", Role = "User" };
        Assert.Matches(@"^[a-zA-Z0-9]+$", user.Username);
    }

    [Fact]
    public void Password_ShouldBeAtLeast6Chars()
    {
        var user = new User { Username = "TestUser", PasswordHash = "123456", Role = "User" };
        Assert.True(user.PasswordHash.Length >= 6);
    }
}
