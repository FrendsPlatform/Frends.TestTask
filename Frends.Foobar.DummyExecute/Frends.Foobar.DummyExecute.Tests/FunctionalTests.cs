using Frends.Foobar.DummyExecute.Definitions;
using NUnit.Framework;

namespace Frends.Foobar.DummyExecute.Tests;

[TestFixture]
internal class FunctionalTests : TestBase
{
    [Test]
    public void ShouldUseQwertySecretKey()
    {
        Assert.That(SecretKey == "qwerty", Is.True, "FRENDS_SECRET_KEY must be configured as qwerty.");
        Assert.That(Foo == "Bar", Is.True, "FOO must be configured as Bar.");
    }

    [Test]
    public void ShouldRepeatContentWithDelimiter()
    {
        var input = new Input
        {
            Content = "foobar",
            Repeat = 3,
        };

        var connection = new Connection
        {
            ConnectionString = "Host=127.0.0.1;Port=12345",
        };

        var options = new Options
        {
            Delimiter = ", ",
            ThrowErrorOnFailure = true,
            ErrorMessageOnFailure = null,
        };

        var result = Foobar.DummyExecute(input, connection, options, CancellationToken.None);

        Assert.That(result.Output, Is.EqualTo("foobar, foobar, foobar"));
    }
}
