using UnityEngine;

namespace Ennejma.EditorTools
{
    public static class MirrorPreview
    {
        public static readonly CaptureTool.Pose[] Poses =
        {
            new CaptureTool.Pose("face", new Vector3(-41.42f, 5.82f, 83.15f), new Vector3(0f, 0f, 0f)),
            new CaptureTool.Pose("trois_quart", new Vector3(-40.75f, 5.77f, 83.0f), new Vector3(0f, -26f, 0f)),
            new CaptureTool.Pose("detail", new Vector3(-41.42f, 5.95f, 83.55f), new Vector3(0f, 0f, 0f)),
        };

        public static void Capture()
        {
            CaptureTool.Capture(Scene03_EtageBuilder.ScenePath, "miroir_v2", Poses);
        }
    }
}
