using System.Collections.Generic;
using UnityEngine;

namespace LlamAcademy.LlamaScape.Player
{
    public class CharacterSkeleton : MonoBehaviour
    {
        [SerializeField] private Transform RootBone;
        [SerializeField] private SkinnedMeshRenderer BodyRenderer;

        private readonly Dictionary<string, Transform> BonesByName = new();

        private void Awake()
        {
            foreach (Transform bone in RootBone.GetComponentsInChildren<Transform>(true))
            {
                BonesByName.TryAdd(bone.name, bone);
            }
        }

        /// <summary>
        /// Makes every skinned mesh in a spawned piece of equipment follow this character's skeleton,
        /// so the Animator moving the character's bones also moves the equipment.
        /// </summary>
        public void Bind(GameObject equippedInstance)
        {
            foreach (SkinnedMeshRenderer clothing in equippedInstance.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                Transform originalRootBone = clothing.rootBone;

                BindBones(clothing);
                CopyBlendShapeWeights(clothing);
                DestroyUnusedArmature(equippedInstance.transform, originalRootBone, clothing);
            }
        }

        /// <summary>
        /// Replaces each bone the clothing was skinned to with the bone of the same name on this character.
        /// </summary>
        private void BindBones(SkinnedMeshRenderer clothing)
        {
            Transform[] bones = new Transform[clothing.bones.Length];
            for (int i = 0; i < bones.Length; i++)
            {
                string boneName = clothing.bones[i].name;
                if (!BonesByName.TryGetValue(boneName, out bones[i]))
                {
                    Debug.LogError($"{clothing.name} needs bone {boneName}, which {name} doesn't have!");
                }
            }

            clothing.bones = bones;
            clothing.rootBone = RootBone;
        }

        /// <summary>
        /// Copies the body's blend shape weights onto the clothing by name, so the clothing matches the body shape.
        /// </summary>
        private void CopyBlendShapeWeights(SkinnedMeshRenderer clothing)
        {
            Mesh bodyMesh = BodyRenderer.sharedMesh;
            for (int i = 0; i < bodyMesh.blendShapeCount; i++)
            {
                int clothingIndex = clothing.sharedMesh.GetBlendShapeIndex(bodyMesh.GetBlendShapeName(i));
                if (clothingIndex >= 0)
                {
                    clothing.SetBlendShapeWeight(clothingIndex, BodyRenderer.GetBlendShapeWeight(i));
                }
            }
        }

        /// <summary>
        /// Destroys the unused skeleton copy that came with the clothing, without touching the clothing's renderer.
        /// Works for nested models too, like a cape inside a gambeson prefab.
        /// </summary>
        private void DestroyUnusedArmature(Transform equippedInstance, Transform originalRootBone, SkinnedMeshRenderer clothing)
        {
            if (originalRootBone == null) return;

            Transform armature = originalRootBone;
            while (armature.parent != null && armature.parent != equippedInstance && !clothing.transform.IsChildOf(armature.parent))
            {
                armature = armature.parent;
            }

            if (armature == equippedInstance || !armature.IsChildOf(equippedInstance) || clothing.transform.IsChildOf(armature))
            {
                Debug.LogWarning($"{clothing.name}'s original skeleton is not separate from its renderer inside {equippedInstance.name}, so it was not removed.");
                return;
            }

            Destroy(armature.gameObject);
        }
    }
}
