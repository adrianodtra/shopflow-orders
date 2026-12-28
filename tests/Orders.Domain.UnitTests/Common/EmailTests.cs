using Orders.Domain.Common;

namespace Orders.Domain.UnitTests.Common;

public class EmailTests
{
    [Theory]
    [InlineData("ana@example.com")]
    [InlineData("ana.silva+loja@mail.example.com.br")]
    [InlineData("o'brien@example.com")]
    public void Create_WhenValid_KeepsTheValue(string value) => Email.Create(value).Value.Value.ShouldBe(value);

    [Fact]
    public void Equals_WhenOnlyCaseDiffers_ReturnsTrue() =>
        Email.Create("Ana@Example.COM").Value.ShouldBe(Email.Create("ana@example.com").Value);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("ana")]
    [InlineData("@example.com")]
    [InlineData("ana@")]
    [InlineData("ana@example")]
    [InlineData("ana@.com")]
    [InlineData("ana@example.")]
    [InlineData("ana@example..com")]
    [InlineData("ana@loja@example.com")]
    public void Create_WhenFormatIsWrong_ReturnsError(string? value) =>
        Email.Create(value).Error.ShouldBe(EmailErrors.Invalid);

    [Theory]
    [InlineData(" ana@example.com")]
    [InlineData("ana silva@example.com")]
    [InlineData("ana@example.com\r\nBcc:outro@example.com")]
    [InlineData("ana\0@example.com")]
    public void Create_WhenThereIsSpaceOrControlCharacter_ReturnsError(string value) =>
        Email.Create(value).Error.ShouldBe(EmailErrors.Invalid);

    [Fact]
    public void Create_WhenLengthIsAtTheLimit_Succeeds() => Email.Create(WithLength(254)).IsSuccess.ShouldBeTrue();

    [Fact]
    public void Create_WhenTooLong_ReturnsError() =>
        Email.Create(WithLength(255)).Error.ShouldBe(EmailErrors.Invalid);

    private static string WithLength(int length)
    {
        const string domain = "@example.com";

        return new string('a', length - domain.Length) + domain;
    }
}
