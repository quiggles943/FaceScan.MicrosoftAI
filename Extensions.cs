using FaceScan.Interfaces;
using Microsoft.Extensions.AI;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace FaceScan.MicrosoftAI
{
    public static class Extensions
    {
        /// <summary>
        /// Creates an embedding generator for performing face recognition using streams as input.
        /// </summary>
        /// <param name="faceScanFactory"></param>
        /// <returns></returns>
        public static IEmbeddingGenerator<Stream, ScannedFaceEmbedding<IScannedFaceWithClassifiers>> CreateEmbeddingGeneratorForStream(this IFaceScanFactory faceScanFactory)
        {
            return new FaceScanEmbeddingGeneratorFromStream(faceScanFactory);
        }
        /// <summary>
        /// Creates an embedding generator for performing face recognition using images as input.
        /// </summary>
        /// <param name="faceScanFactory"></param>
        /// <returns></returns>
        public static IEmbeddingGenerator<Image<Rgb24>, ScannedFaceEmbedding<IScannedFaceWithClassifiers>> CreateEmbeddingGeneratorForImage(this IFaceScanFactory faceScanFactory)
        {
            return new FaceScanEmbeddingGeneratorFromImage(faceScanFactory);
        }
    }
}
