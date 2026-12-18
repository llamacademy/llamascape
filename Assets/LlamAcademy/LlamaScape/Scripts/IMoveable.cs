using UnityEngine;

namespace LlamAcademy.LlamaScape
{
    public interface IMoveable
    {
        public Vector3 WorldPosition { get; }
        public bool IsTileBlocking { get; }
    }
}
