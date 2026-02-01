using FaceScan.Interfaces;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace FaceScan.MicrosoftAI.Generator
{
    public class FaceScanEmbeddingGeneratorFromStream(IFaceScanFactory faceScanFactory) : FaceScanEmbeddingGenerator<Stream, ScannedFaceEmbedding<IScannedFaceWithClassifiers>>(faceScanFactory)
    {
        public override async Task<GeneratedEmbeddings<ScannedFaceEmbedding<IScannedFaceWithClassifiers>>> GenerateAsync(IEnumerable<Stream> values, EmbeddingGenerationOptions? options = null, CancellationToken cancellationToken = default)
        {
            GeneratedEmbeddings<ScannedFaceEmbedding<IScannedFaceWithClassifiers>> generatedEmbeddings = new GeneratedEmbeddings<ScannedFaceEmbedding<IScannedFaceWithClassifiers>>();
            foreach(var image in values)
            {
                var results = await FaceScanGenerator.PerformFaceScanWithClassifiers(image, cancellationToken);
                generatedEmbeddings = ProcessEmbeddings(results);
            }
            return generatedEmbeddings;
        }

        public override object? GetService(Type serviceType, object? serviceKey = null)
        {
            throw new NotImplementedException();
        }
    }
}
