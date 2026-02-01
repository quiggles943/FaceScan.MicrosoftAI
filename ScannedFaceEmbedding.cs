using FaceScan.Interfaces;
using Microsoft.Extensions.AI;

namespace FaceScan.MicrosoftAI
{
    public sealed class ScannedFaceEmbedding<T> : Embedding where T : IScannedFace
    {
        public T ScannedFace { get; set; }
        private ReadOnlyMemory<float> _vector;
        private int _dimensions;
        public ScannedFaceEmbedding(T scannedFace) : base()
        {
            ScannedFace = scannedFace;
            _vector = new ReadOnlyMemory<float>(ScannedFace.GetVectors().ToArray());
            _dimensions = _vector.Length;
        }
        

        public ReadOnlyMemory<float> Vector
        {
            get
            {
                return _vector;
            }
        }

        public override int Dimensions => _dimensions;
    }


}
