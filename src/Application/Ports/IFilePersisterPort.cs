using AttributeInjection.Attributes.ForAbstracts;
using Microsoft.AspNetCore.Http;

namespace Application.Ports;

[Scoped]
public interface IFilePersisterPort
{
    Task Save(string path, string fileName, IFormFile file);
    Task<File> Get(string path, string token);
}
//TODO to be changed to better place
public class File
{
    public string ContentType { get; set; }
    public MemoryStream Stream { get; set; } = new();
}