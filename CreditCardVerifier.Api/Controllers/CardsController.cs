using CreditCardVerifier.Api.Contracts;
using CreditCardVerifier.Application.Cards.RegisterCard;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace CreditCardVerifier.Api.Controllers;

[ApiController]
[Route("cards")]
public sealed class CardsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IValidator<RegisterCardCommand> _validator;

    public CardsController(IMediator mediator, IValidator<RegisterCardCommand> validator)
    {
        _mediator = mediator;
        _validator = validator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(RegisterCardResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Register([FromBody] RegisterCardRequest request, CancellationToken cancellationToken)
    {
        var command = new RegisterCardCommand(
            request.CardNumber,
            request.FullName,
            request.BirthDate);

        var validation = await _validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
        {
            foreach (var error in validation.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            return ValidationProblem(ModelState);
        }

        try
        {
            var result = await _mediator.Send(command, cancellationToken);

            var response = new RegisterCardResponse(
                result.Id,
                result.Brand.ToString(),
                result.CreatedAt);

            return Created($"/cards/{result.Id}", response);
        }
        catch (ValidationException ex)
        {
            ModelState.AddModelError("CardNumber", ex.Message);
            return ValidationProblem(ModelState);
        }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException)
        {
            return Problem(
                title: "Database error",
                detail: "Erro ao acessar o banco de dados. Verifique se o SQL Server está rodando.",
                statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    }
}
