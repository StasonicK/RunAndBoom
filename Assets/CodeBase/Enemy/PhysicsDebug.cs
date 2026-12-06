using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace CodeBase.Enemy
{
    public class PhysicsDebug : MonoBehaviour
    {
        // Debug drawing only shows in the editor: compiled out of builds.
        [Conditional("UNITY_EDITOR")]
        public static void DrawDebug(Vector3 worldPos, float radius, float seconds)
        {
            Debug.DrawRay(worldPos, radius * Vector3.up, Color.red, seconds);
            Debug.DrawRay(worldPos, radius * Vector3.down, Color.red, seconds);
            Debug.DrawRay(worldPos, radius * Vector3.left, Color.red, seconds);
            Debug.DrawRay(worldPos, radius * Vector3.right, Color.red, seconds);
            Debug.DrawRay(worldPos, radius * Vector3.forward, Color.red, seconds);
            Debug.DrawRay(worldPos, radius * Vector3.back, Color.red, seconds);
        }
    }
}