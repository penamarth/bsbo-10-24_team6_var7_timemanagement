namespace Taskly.Domain.Tasks;

public class Attachment
{
    public Guid Id { get; }
    public string FileName { get; }
    public string Path { get; }

    public Attachment(string filePath)
    {
        Id = Guid.NewGuid();
        Path = filePath;
        FileName = System.IO.Path.GetFileName(filePath);
    }

    public override string ToString() => FileName;
}
