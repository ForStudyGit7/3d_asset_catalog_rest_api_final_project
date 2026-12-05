using Application.Errors;
using Microsoft.AspNetCore.Mvc;

namespace Api.Errors;

public static class ErrorMappings
{
    public static ObjectResult ToActionResult(this CategoryErrors error) => error switch
    {
        CategoryErrors.AlreadyExists e => CreateProblem(
            StatusCodes.Status409Conflict,
            "Category already exists",
            $"Category with name '{e.Name}' already exists."),

        CategoryErrors.NotFound e => CreateProblem(
            StatusCodes.Status404NotFound,
            "Category not found",
            $"Category with id '{e.Id.Value}' was not found."),

        CategoryErrors.Unhandled => CreateProblem(
            StatusCodes.Status500InternalServerError,
            "Internal server error",
            "An unexpected error occurred while processing the category request."),

        _ => CreateProblem(
            StatusCodes.Status500InternalServerError,
            "Internal server error",
            "An unexpected error occurred.")
    };

    public static ObjectResult ToActionResult(this AssetErrors error) => error switch
    {
        AssetErrors.AlreadyExists e => CreateProblem(
            StatusCodes.Status409Conflict,
            "Asset already exists",
            $"Asset with title '{e.Title}' already exists."),

        AssetErrors.NotFound e => CreateProblem(
            StatusCodes.Status404NotFound,
            "Asset not found",
            $"Asset with id '{e.Id.Value}' was not found."),

        AssetErrors.GroupsNotFound e => CreateProblem(
            StatusCodes.Status404NotFound,
            "Categories not found",
            $"Categories not found: {string.Join(", ", e.MissingIds.Select(id => id.Value))}."),

        AssetErrors.Unhandled => CreateProblem(
            StatusCodes.Status500InternalServerError,
            "Internal server error",
            "An unexpected error occurred while processing the asset request."),

        _ => CreateProblem(
            StatusCodes.Status500InternalServerError,
            "Internal server error",
            "An unexpected error occurred.")
    };

    public static ObjectResult ToActionResult(this PreviewImageErrors error) => error switch
    {
        PreviewImageErrors.AssetNotFound e => CreateProblem(
            StatusCodes.Status404NotFound,
            "Asset not found",
            $"Asset with id '{e.AssetId.Value}' was not found."),

        PreviewImageErrors.Unhandled => CreateProblem(
            StatusCodes.Status500InternalServerError,
            "Internal server error",
            "An unexpected error occurred while uploading the preview image."),

        _ => CreateProblem(
            StatusCodes.Status500InternalServerError,
            "Internal server error",
            "An unexpected error occurred.")
    };

    private static ObjectResult CreateProblem(int statusCode, string title, string detail)
    {
        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail
        };

        return new ObjectResult(problemDetails)
        {
            StatusCode = statusCode
        };
    }
}