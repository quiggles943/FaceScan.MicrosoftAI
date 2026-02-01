using FaceScan.Interfaces;
using Microsoft.Extensions.AI;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace FaceScan.MicrosoftAI.Generator
{
    public class FaceScanEmbeddingGeneratorFromImage(IFaceScanFactory faceScanFactory) : FaceScanEmbeddingGenerator<Image<Rgb24>, ScannedFaceEmbedding<IScannedFaceWithClassifiers>>(faceScanFactory)
    {
        public override async Task<GeneratedEmbeddings<ScannedFaceEmbedding<IScannedFaceWithClassifiers>>> GenerateAsync(IEnumerable<Image<Rgb24>> values, EmbeddingGenerationOptions? options = null, CancellationToken cancellationToken = default)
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
