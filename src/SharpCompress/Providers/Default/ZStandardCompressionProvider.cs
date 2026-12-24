using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SharpCompress.Common;
using ZStd = SharpCompress.Compressors.ZStandard;

namespace SharpCompress.Providers.Default;

/// <summary>
/// Provides ZStandard compression using SharpCompress's internal implementation.
/// </summary>
public sealed class ZStandardCompressionProvider : CompressionProviderBase
{
    public override CompressionType CompressionType => CompressionType.ZStandard;
    public override bool SupportsCompression => true;
    public override bool SupportsDecompression => true;

    public override Stream CreateCompressStream(Stream destination, int compressionLevel)
    {
        return new ZStd.CompressionStream(destination, compressionLevel);
    }

    public override Stream CreateDecompressStream(Stream source)
    {
        return new ZStd.DecompressionStream(source);
    }

    // Without a size, other data follows in the source, like the descriptor of a ZIP entry.
    public override Stream CreateDecompressStream(Stream source, CompressionContext context) =>
        new ZStd.DecompressionStream(source) { StopsAfterLastFrame = context.InputSize <= 0 };

    public override ValueTask<Stream> CreateDecompressStreamAsync(
        Stream source,
        CompressionContext context,
        CancellationToken cancellationToken = default
    )
    {
        cancellationToken.ThrowIfCancellationRequested();
        return new ValueTask<Stream>(CreateDecompressStream(source, context));
    }
}
