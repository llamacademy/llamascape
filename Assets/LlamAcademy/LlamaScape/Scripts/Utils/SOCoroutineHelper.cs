using System;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Utils
{
    public class SOCoroutineHelper : MonoBehaviour
    {
        public static SOCoroutineHelper Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null)
            {
                Debug.LogError("More than 1 SOCoroutineHelper in the scene. Destroying the second one!");
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }
    }
}
