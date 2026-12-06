using UnityEngine;

namespace CodeBase.UI.Windows.Common
{
    // Drives the animated UI outline shaders. The time is a global shader value set once per frame,
    // however many outlines are on screen. Before, every outline wrote it into the shared material
    // asset each frame, which also kept marking the .mat files as changed in the editor.
    public class UIOutlineMover : MonoBehaviour
    {
        private static readonly int CurrentTimeId = Shader.PropertyToID("_CurrentTime");
        private static int _lastFrame = -1;

        private void Update()
        {
            int frame = Time.frameCount;

            if (frame == _lastFrame)
                return;

            _lastFrame = frame;
            Shader.SetGlobalFloat(CurrentTimeId, Time.unscaledTime);
        }
    }
}