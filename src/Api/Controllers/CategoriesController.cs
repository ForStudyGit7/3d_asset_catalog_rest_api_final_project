using Api.Dtos;
using Api.Errors;
using Application.Categories.Commands;
using Application.Interfaces;
using Domain.Ids;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CategoriesController(
    ISender sender,
    ICategoryQueries categoryQueries) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var category = await categoryQueries.GetByIdAsync(new CategoryId(id), cancellationToken);

        return category.Match<IActionResult>(
            c => Ok(CategoryDto.FromDomainModel(c)),
            () => NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Category not found",
                Detail = $"Category with id '{id}' was not found."
            }));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCategoryDto dto,
        CancellationToken cancellationToken)
    {
        var command = new CreateCategoryCommand(dto.Name);
        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            category => CreatedAtAction(
                nameof(GetById),
                new { id = category.Id.Value },
                CategoryDto.FromDomainModel(category)),
            error => error.ToActionResult());
    }
}