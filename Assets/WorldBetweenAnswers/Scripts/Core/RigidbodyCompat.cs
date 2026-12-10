using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// Unity 6 renamed Rigidbody.velocity to linearVelocity and PhysicMaterial to PhysicsMaterial.
    /// These helpers keep the project compiling on Unity 6 and on 2022.3 LTS.
    /// </summary>
    public static class RigidbodyCompat
    {
        public static Vector3 GetVelocity(this Rigidbody body)
        {
#if UNITY_6000_0_OR_NEWER
            return body.linearVelocity;
#else
            return body.velocity;
#endif
        }

        public static void SetVelocity(this Rigidbody body, Vector3 velocity)
        {
#if UNITY_6000_0_OR_NEWER
            body.linearVelocity = velocity;
#else
            body.velocity = velocity;
#endif
        }

        /// <summary>Zero friction so the player slides along walls instead of sticking to them mid-jump.</summary>
        public static void MakeFrictionless(Collider collider)
        {
#if UNITY_6000_0_OR_NEWER
            collider.material = new PhysicsMaterial("Frictionless")
            {
                staticFriction = 0f,
                dynamicFriction = 0f,
                frictionCombine = PhysicsMaterialCombine.Minimum,
                bounceCombine = PhysicsMaterialCombine.Minimum
            };
#else
            collider.material = new PhysicMaterial("Frictionless")
            {
                staticFriction = 0f,
                dynamicFriction = 0f,
                frictionCombine = PhysicMaterialCombine.Minimum,
                bounceCombine = PhysicMaterialCombine.Minimum
            };
#endif
        }
    }
}
