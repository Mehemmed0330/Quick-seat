using Application.Ports;
using Microsoft.AspNetCore.Http;
using Minio;
using Minio.DataModel.Args;
using File = Application.Ports.File;

namespace Infrastructure.FilePersisterAdapters.MinIO;

public class MinIOFilePersisterAdapter(IMinioClient client) : IFilePersisterPort
{
    public async Task<File> Get(string path, string token)
    {
        //TODO bucket yoxlamadan getirmeye baxmaq lazimdi eger bucket olmayanda null olaraq objecti getirirse onda bu asagidaki line-i silmek olar
        var bucketExists = await client.BucketExistsAsync(new BucketExistsArgs().WithBucket(path));
        if (!bucketExists)
            throw new ArgumentException("Bucket does not exist");

        File file = new();

        var statObjectArgs = new GetObjectArgs()
            .WithBucket(path)
            .WithObject(token)
            .WithCallbackStream(s => s.CopyTo(file.Stream));

        var @object = await client.GetObjectAsync(statObjectArgs);

        if (@object is null)
            throw new ArgumentException("File not found or deleted");

        file.Stream.Position = 0;
        file.ContentType = @object.ContentType;

        return file;
    }

    public async Task Save(string path, string fileName, IFormFile file)
    {
        await IfBucketDoesNotExistThenCreateIt(path);

        await using var stream = file.OpenReadStream();
        await client.PutObjectAsync(new PutObjectArgs()
            .WithBucket(path)
            .WithObject(fileName)
            .WithStreamData(stream)
            .WithObjectSize(file.Length)
            .WithContentType(file.ContentType));
    }

    private async Task IfBucketDoesNotExistThenCreateIt(string bucketName)
    {
        var exsit = await client.BucketExistsAsync(new BucketExistsArgs().WithBucket(bucketName));

        if (exsit) return;

        await client.MakeBucketAsync(new MakeBucketArgs().WithBucket(bucketName));
    }
}