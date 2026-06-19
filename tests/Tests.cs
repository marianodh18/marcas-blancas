using Xunit;

public class Tests
{
    [Fact]
    public void PrecioDebeSerMayorACero()
    {
        decimal precio = 10;

        Assert.True(precio > 0);
    }
}