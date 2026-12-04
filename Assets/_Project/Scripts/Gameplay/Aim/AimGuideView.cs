using UnityEngine;

namespace ChaosTower.Gameplay.Aim
{
    // Aim help: a vertical guide from the piece in hand down to where it would land, and a translucent ghost of its
    // box there. One BoxCast per frame (returns a struct, no allocation). Wind does not shift the ghost: reading the
    // wind is the player's job.
    public sealed class AimGuideView : MonoBehaviour
    {
        private const float CastDistance = 200f;
        private const float CastShrink = 0.96f;

        [SerializeField] private SpriteRenderer guide;
        [SerializeField] private SpriteRenderer ghost;

        private int _mask;

        public void Init(int landingMask)
        {
            _mask = landingMask;
            Hide();
        }

        public void Show(Vector2 center, Vector2 size)
        {
            RaycastHit2D hit = Physics2D.BoxCast(center, size * CastShrink, 0f, Vector2.down, CastDistance, _mask);
            float bottom = center.y - size.y * 0.5f;
            float landingBottom = hit.collider != null ? bottom - hit.distance : bottom - CastDistance;

            float length = Mathf.Max(0f, bottom - landingBottom);
            guide.transform.SetPositionAndRotation(new Vector3(center.x, bottom - length * 0.5f, 0f), Quaternion.identity);
            guide.transform.localScale = new Vector3(guide.transform.localScale.x, length, 1f);

            ghost.transform.SetPositionAndRotation(new Vector3(center.x, landingBottom + size.y * 0.5f, 0f), Quaternion.identity);
            ghost.transform.localScale = new Vector3(size.x, size.y, 1f);

            guide.enabled = true;
            ghost.enabled = hit.collider != null;
        }

        public void Hide()
        {
            guide.enabled = false;
            ghost.enabled = false;
        }
    }
}
