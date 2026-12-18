using System;
using UnityEngine;

namespace LlamAcademy.LlamaScape.UI
{
    /// <summary>
    /// Stand-in for Unity.Loading.Loadable&lt;T&gt; that holds a direct reference, so assets ship in the player build
    /// on every platform. Mirrors Loadable's Load() so switching back to content directories is a field type change.
    /// </summary>
    [Serializable]
    public struct DirectLoadable<T> where T : UnityEngine.Object
    {
        [SerializeField] private T Asset;

        public T Load() => Asset;
    }
}
