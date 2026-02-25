using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using PaintDotNet;

namespace PaintDotNetXnb;

[SuppressMessage("Interoperability", "CA1416:Validate platform compatibility")]
public class XnbFileType() : FileType("XNB", new FileTypeOptions { LoadExtensions = [".xnb"] })
{
    private static readonly Game Game = new();

    static XnbFileType()
    {
        new GraphicsDeviceManager(Game).ApplyChanges();
    }

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = nameof(GetContentReaderFromXnb))]
    private static extern ContentReader GetContentReaderFromXnb(
        ContentManager contentManager,
        string originalAssetName,
        Stream stream,
        BinaryReader xnbReader,
        Action<IDisposable>? recordDisposableObject);

    // ReSharper disable once UnusedTypeParameter
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = nameof(ReadAsset))]
    private static extern object ReadAsset<T>(ContentReader contentReader);

    protected override Document OnLoad(Stream stream)
    {
        var assetName = Guid.NewGuid().ToString();
        using var xnbReader = new BinaryReader(stream);
        using var reader = GetContentReaderFromXnb(Game.Content, assetName, stream, xnbReader, null);
        var texture = (Texture2D) ReadAsset<Texture2D>(reader);

        using var pngStream = new MemoryStream();
        texture.SaveAsPng(pngStream, texture.Width, texture.Height);

        var image = Image.FromStream(pngStream);



        return Document.FromImage(image);
    }

}