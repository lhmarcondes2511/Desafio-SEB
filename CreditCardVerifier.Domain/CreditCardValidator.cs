using System.Text;

namespace CreditCardVerifier.Domain;

public static class CreditCardValidator
{
    public static CreditCardValidationResult Validate(string cardNumber)
    {
        var normalized = Normalize(cardNumber);
        if (normalized is null)
        {
            return new CreditCardValidationResult(false, CreditCardBrand.Unknown, string.Empty, "Número do cartão inválido - use apenas números, espaços ou hífens.");
        }

        var brand = DetectBrand(normalized);
        if (brand == CreditCardBrand.Unknown)
        {
            return new CreditCardValidationResult(false, CreditCardBrand.Unknown, normalized, "Bandeira do cartão não suportada.");
        }

        if (!IsLengthValidForBrand(normalized.Length, brand))
        {
            return new CreditCardValidationResult(false, brand, normalized, "Tamanho do cartão inválido para esta bandeira.");
        }

        if (!IsLuhnValid(normalized))
        {
            return new CreditCardValidationResult(false, brand, normalized, "Cartão inválido (falhou validação Luhn).");
        }

        return new CreditCardValidationResult(true, brand, normalized, null);
    }

    private static string? Normalize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return null;
        }

        var sb = new StringBuilder(input.Length);
        foreach (var ch in input)
        {
            if (char.IsDigit(ch))
            {
                sb.Append(ch);
                continue;
            }

            if (ch == ' ' || ch == '-')
            {
                continue;
            }

            return null;
        }

        return sb.ToString();
    }

    private static bool IsLengthValidForBrand(int length, CreditCardBrand brand)
    {
        return brand switch
        {
            CreditCardBrand.Amex => length == 15,
            CreditCardBrand.Discover => length == 16,
            CreditCardBrand.MasterCard => length == 16,
            CreditCardBrand.Visa => length is 13 or 16,
            _ => false
        };
    }

    public static CreditCardBrand DetectBrand(string normalizedDigits)
    {
        if (string.IsNullOrWhiteSpace(normalizedDigits))
        {
            return CreditCardBrand.Unknown;
        }

        if (normalizedDigits.Length == 15 && (normalizedDigits.StartsWith("34") || normalizedDigits.StartsWith("37")))
        {
            return CreditCardBrand.Amex;
        }

        if (normalizedDigits.Length == 16 && normalizedDigits.StartsWith("6011"))
        {
            return CreditCardBrand.Discover;
        }

        if (normalizedDigits.Length == 16 && normalizedDigits.Length >= 2)
        {
            var prefix2 = normalizedDigits[..2];
            if (prefix2 is "51" or "52" or "53" or "54" or "55")
            {
                return CreditCardBrand.MasterCard;
            }
        }

        if ((normalizedDigits.Length == 13 || normalizedDigits.Length == 16) && normalizedDigits.StartsWith('4'))
        {
            return CreditCardBrand.Visa;
        }

        return CreditCardBrand.Unknown;
    }

    public static bool IsLuhnValid(string normalizedDigits)
    {
        if (string.IsNullOrWhiteSpace(normalizedDigits))
        {
            return false;
        }

        var sum = 0;
        var doubleNext = false;

    
        for (var i = normalizedDigits.Length - 1; i >= 0; i--)
        {
            var ch = normalizedDigits[i];
            if (!char.IsDigit(ch))
            {
                return false;
            }

            var digit = ch - '0';
            if (doubleNext)
            {
                digit *= 2;
                if (digit > 9)
                {
                    digit -= 9;
                }
            }

            sum += digit;
            doubleNext = !doubleNext;
        }

        return sum % 10 == 0;
    }
}
