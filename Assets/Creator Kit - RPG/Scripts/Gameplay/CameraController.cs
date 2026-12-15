using UnityEngine;

namespace RPGM.Gameplay
{
    public class CameraController : MonoBehaviour
    {
        public Transform focus;
        public float smoothTime = 2;
        public Vector2 screenOffset = Vector2.zero;

        float cameraZ;

        void Awake()
        {
            cameraZ = transform.position.z;
            if (focus != null)
            {
                transform.position = new Vector3(
                    focus.position.x + screenOffset.x,
                    focus.position.y + screenOffset.y,
                    cameraZ
                );
            }
        }

        void LateUpdate()
        {
            if (focus == null) return;

            Vector3 target = new Vector3(
                focus.position.x + screenOffset.x,
                focus.position.y + screenOffset.y,
                cameraZ
            );

            transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime * smoothTime);
        }
    }
}