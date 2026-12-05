using Api.Dtos;
using Api.Errors;
using Application.Assets.Commands;
using Application.Interfaces;
using Application.PreviewImages.Commands;
using Domain.Ids;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AssetsController(
    ISender sender,
    IAssetQueries assetQueries) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var assets = await assetQueries.GetAllAsync(cancellationToken);
        var response = assets.Select(AssetDto.FromDomainModel).ToList();

        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var asset = await assetQueries.GetByIdAsync(new AssetId(id), cancellationToken);

        return asset.Match<IActionResult>(
            a => Ok(AssetDto.FromDomainModel(a)),
            () => NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Asset not found",
                Detail = $"Asset with id '{id}' was not found."
            }));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateAssetDto dto,
        CancellationToken cancellationToken)
    {
        var command = new CreateAssetCommand(
            dto.Title,
            dto.Description,
            dto.CategoryIds,
            dto.Specs?.ToDomainModel());

        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            asset => CreatedAtAction(
                nameof(GetById),
                new { id = asset.Id.Value },
                AssetDto.FromDomainModel(asset)),
            error => error.ToActionResult());
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateAssetDto dto,
        CancellationToken cancellationToken)
    {
        var command = new UpdateAssetCommand(
            id,
            dto.Title,
            dto.Description,
            dto.CategoryIds,
            dto.Specs?.ToDomainModel());

        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            asset => Ok(AssetDto.FromDomainModel(asset)),
            error => error.ToActionResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteAssetCommand(id);
        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            asset => Ok(AssetDto.FromDomainModel(asset)),
            error => error.ToActionResult());
    }

    [HttpPost("{id:guid}/preview-images")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadPreviewImage(
        Guid id,
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid file",
                Detail = "Preview image file is required and cannot be empty."
            });
        }

        await using var stream = file.OpenReadStream();
        var command = new UploadPreviewImageCommand(id, file.FileName, stream);
        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            image => Ok(PreviewImageDto.FromDomainModel(image)),
            error => error.ToActionResult());
    }
}