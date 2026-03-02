using CreditCardVerifier.Domain;

namespace CreditCardVerifier.Tests;

public class CreditCardValidatorTests
{
    [Fact]
    public void Visa_4111111111111111_Should_Be_Valid()
    {
        var result = CreditCardValidator.Validate("4111111111111111");

        result.IsValid.Should().BeTrue();
        result.Brand.Should().Be(CreditCardBrand.Visa);
        result.NormalizedCardNumber.Should().Be("4111111111111111");
        result.Error.Should().BeNull();
    }

    [Fact]
    public void Visa_4111111111111_Should_Be_Invalid()
    {
        var result = CreditCardValidator.Validate("4111111111111");

        result.IsValid.Should().BeFalse();
        result.Brand.Should().Be(CreditCardBrand.Visa);
        result.Error.Should().Be("Cartão inválido (falhou validação Luhn).");
    }

    [Fact]
    public void Visa_4012888888881881_Should_Be_Valid()
    {
        var result = CreditCardValidator.Validate("4012888888881881");

        result.IsValid.Should().BeTrue();
        result.Brand.Should().Be(CreditCardBrand.Visa);
        result.NormalizedCardNumber.Should().Be("4012888888881881");
        result.Error.Should().BeNull();
    }

    [Fact]
    public void Amex_378282246310005_Should_Be_Valid()
    {
        var result = CreditCardValidator.Validate("378282246310005");

        result.IsValid.Should().BeTrue();
        result.Brand.Should().Be(CreditCardBrand.Amex);
        result.NormalizedCardNumber.Should().Be("378282246310005");
        result.Error.Should().BeNull();
    }

    [Fact]
    public void Discover_6011111111111117_Should_Be_Valid()
    {
        var result = CreditCardValidator.Validate("6011111111111117");

        result.IsValid.Should().BeTrue();
        result.Brand.Should().Be(CreditCardBrand.Discover);
        result.NormalizedCardNumber.Should().Be("6011111111111117");
        result.Error.Should().BeNull();
    }

    [Fact]
    public void MasterCard_5105105105105100_Should_Be_Valid()
    {
        var result = CreditCardValidator.Validate("5105105105105100");

        result.IsValid.Should().BeTrue();
        result.Brand.Should().Be(CreditCardBrand.MasterCard);
        result.NormalizedCardNumber.Should().Be("5105105105105100");
        result.Error.Should().BeNull();
    }

    [Fact]
    public void MasterCard_5105105105105106_Should_Be_Invalid()
    {
        var result = CreditCardValidator.Validate("5105105105105106");

        result.IsValid.Should().BeFalse();
        result.Brand.Should().Be(CreditCardBrand.MasterCard);
        result.Error.Should().Be("Cartão inválido (falhou validação Luhn).");
    }

    [Fact]
    public void Unknown_9111111111111111_Should_Be_Invalid()
    {
        var result = CreditCardValidator.Validate("9111111111111111");

        result.IsValid.Should().BeFalse();
        result.Brand.Should().Be(CreditCardBrand.Unknown);
        result.Error.Should().Be("Bandeira do cartão não suportada.");
    }

    [Theory]
    [InlineData("4111 1111 1111 1111", "4111111111111111")]
    [InlineData("4111-1111-1111-1111", "4111111111111111")]
    [InlineData("4111  1111  1111  1111", "4111111111111111")]
    public void Card_Number_Should_Be_Normalized(string input, string expectedNormalized)
    {
        var result = CreditCardValidator.Validate(input);

        result.IsValid.Should().BeTrue();
        result.NormalizedCardNumber.Should().Be(expectedNormalized);
        result.Brand.Should().Be(CreditCardBrand.Visa);
    }

    [Theory]
    [InlineData("411111111111111a")]
    [InlineData("4111#1111#1111#1111")]
    [InlineData("")]
    [InlineData(null)]
    public void Invalid_Characters_Should_Be_Rejected(string? cardNumber)
    {
        var result = CreditCardValidator.Validate(cardNumber!);

        result.IsValid.Should().BeFalse();
        result.Error.Should().Be("Número do cartão inválido - use apenas números, espaços ou hífens.");
    }
}
