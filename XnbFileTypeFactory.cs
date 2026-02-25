using PaintDotNet;

namespace PaintDotNetXnb;

public class XnbFileTypeFactory : IFileTypeFactory
{
    public FileType[] GetFileTypeInstances() => [new XnbFileType()];
}