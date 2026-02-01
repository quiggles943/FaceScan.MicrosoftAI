using FaceScan.Interfaces;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace FaceScan.MicrosoftAI.Generator
{
    public abstract class FaceScanEmbeddingGenerator<TInput, TEmbedding> : IEmbeddingGenerator<TInput, TEmbedding> where TEmbedding : Embedding
    {
        ILogger Logger { get; set; } = new NullLogger<FaceScanEmbeddingGeneratorFromStream>();
        protected IFaceScanFactory FaceScanFactory { get; set; }
        protected IFaceScanGenerator FaceScanGenerator { get; set; }

        public FaceScanEmbeddingGenerator(IFaceScanFactory faceScanFactory)
        {
            FaceScanFactory = faceScanFactory;
            FaceScanGenerator = FaceScanFactory.CreateFaceScanGenerator();
        }

        public virtual void Dispose() {
            FaceScanGenerator?.Dispose();
        }
        public abstract Task<GeneratedEmbeddings<TEmbedding>> GenerateAsync(IEnumerable<TInput> values, EmbeddingGenerationOptions? options = null, CancellationToken cancellationToken = default);
        public abstract object? GetService(Type serviceType, object? serviceKey = null);

        /// <summary>
        /// Generates a collection of face embeddings from the specified scanned face results.
        /// </summary>
        /// <param name="results">An enumerable collection of scanned face results with associated classifiers. Null entries in the collection
        /// are ignored.</param>
        /// <returns>A collection of generated face embeddings corresponding to the scanned face results. The collection
        /// is empty if no valid results are provided.</returns>
        public GeneratedEmbeddings<ScannedFaceEmbedding<IScannedFaceWithClassifiers>> ProcessEmbeddings(IEnumerable<IScannedFaceWithClassifiers?> results)
        {
            GeneratedEmbeddings<ScannedFaceEmbedding<IScannedFaceWithClassifiers>> generatedEmbeddings = new GeneratedEmbeddings<ScannedFaceEmbedding<IScannedFaceWithClassifiers>>();
            foreach (IScannedFaceWithClassifiers? result in results)
            {
                // Process each face scan result to generate embeddings
                if (result != null)
                {
                    var embedding = new ScannedFaceEmbedding<IScannedFaceWithClassifiers>(result);
                    generatedEmbeddings.Add(embedding);
                }
            }
            return generatedEmbeddings;
        }
    }
}
