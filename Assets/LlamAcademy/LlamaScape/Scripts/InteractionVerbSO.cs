using UnityEngine;

namespace LlamAcademy.LlamaScape
{
    /// <summary>
    /// Identifies what a <see cref="UI.ContextAction"/> means, independent of its display text. Skills declare which
    /// verbs they handle, so the chosen menu entry decides which skill responds. Matched by reference, so every
    /// interactable and skill offering the same verb must point at the same asset.
    /// </summary>
    [CreateAssetMenu(fileName = "Interaction Verb", menuName = "Interactions/Verb")]
    public class InteractionVerbSO : ScriptableObject
    {
    }
}
