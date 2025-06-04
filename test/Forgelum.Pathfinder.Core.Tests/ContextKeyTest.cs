using Forgelum.Pathfinder.Core.Components;

namespace Forgelum.Pathfinder.Core.Tests;

public class ContextKeyTest
{
    [Fact]
    public void DefaultValue_Set()
    {
        ContextKey key = new();

        string keyString = key;

        Assert.False(key.IsEmpty);
        Assert.NotNull(keyString);

        Assert.NotEqual(keyString, string.Empty);
    }

    [Fact]
    public void CorrectValue_Set()
    {
        string value = Guid.NewGuid().ToString("N");
        
        ContextKey key = value;
        string keyString = key;

        Assert.False(key.IsEmpty);
        Assert.NotNull(keyString);
        Assert.NotEmpty(keyString);

        Assert.Equal(keyString, value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("      ")]
    public void IncorrectValue_Set(string? value)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
        {
            ContextKey key = value;
        });
    }
}
