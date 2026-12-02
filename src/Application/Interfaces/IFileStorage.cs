namespace Application.Interfaces;

public interface IFileStorage
{
    Task SaveAsync(Stream content, string path, CancellationToken cancellationToken = default);
}