using ChaosTower.Gameplay.Data;
using UnityEngine;

namespace ChaosTower.Gameplay.Pieces
{
    // One physical piece. No Update: systems drive it. OnCollisionEnter2D only records the first contact (contract 8).
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class Piece : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D body;
        [SerializeField] private Collider2D[] colliders;
        [SerializeField] private SpriteRenderer[] renderers;

        public PieceData Data { get; private set; }
        public PieceState State { get; private set; }
        public Rigidbody2D Body => body;

        // First contact after the drop and the relative speed of that hit (sound strength).
        public bool HasTouched { get; private set; }
        public float FirstImpactSpeed { get; private set; }

        // The card the piece was dealt on (coins depend on the card, not on the shape: awkward shapes come on safe cards).
        public PieceClass Card { get; private set; }

        // Coins for this piece were already counted (it may settle, move and settle again).
        public bool Scored { get; private set; }

        // Settled at least once: keeps counting for the tower height while a later hit makes it wobble.
        public bool HasSettled { get; private set; }

        // Seconds the piece has been below the settle thresholds without interruption (kept by PieceSystem).
        public float StillTime { get; private set; }

        // Top of the piece when it froze (frozen pieces never move, so the tower reads this instead of the colliders).
        public float FrozenTop { get; private set; }

        private Color[] _baseColors;

        // Local axis-aligned box of the visuals at rotation 0 (computed once in Bind; used to place the piece in hand).
        public Vector2 LocalCenter { get; private set; }
        public Vector2 LocalSize { get; private set; }

        // Once, when the pool creates the instance.
        public void Bind(PieceData data, PhysicsMaterial2D material)
        {
            Data = data;
            renderers ??= new SpriteRenderer[0];
            for (int i = 0; i < colliders.Length; i++)
                colliders[i].sharedMaterial = material;
            MeasureLocalBounds();
            _baseColors = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
                _baseColors[i] = renderers[i].color;
            ResetForPool();
        }

        // Size of the box after quarterTurns × 90° (odd turns swap width and height).
        public Vector2 RotatedSize(int quarterTurns) =>
            (quarterTurns & 1) == 0 ? LocalSize : new Vector2(LocalSize.y, LocalSize.x);

        // Distance from the pivot down to the bottom of the rotated box.
        public float BottomOffset(int quarterTurns)
        {
            Vector2 center = RotateQuarter(LocalCenter, quarterTurns);
            return RotatedSize(quarterTurns).y * 0.5f - center.y;
        }

        public static Vector2 RotateQuarter(Vector2 v, int quarterTurns)
        {
            switch (quarterTurns & 3)
            {
                case 1: return new Vector2(-v.y, v.x);
                case 2: return new Vector2(-v.x, -v.y);
                case 3: return new Vector2(v.y, -v.x);
                default: return v;
            }
        }

        // Skin: same shape, another sprite (colliders never change). Null keeps the prefab sprite.
        public void SetSprite(Sprite sprite)
        {
            if (sprite != null && renderers.Length > 0)
                renderers[0].sprite = sprite;
        }

        // The wobble highlight: a multiplier over the base colour while Tinted (never on frozen pieces).
        public bool Tinted { get; private set; }

        public void SetTint(Color tint)
        {
            Tinted = true;
            for (int i = 0; i < renderers.Length; i++)
                renderers[i].color = _baseColors[i] * tint;
        }

        public void ClearTint()
        {
            if (!Tinted)
                return;
            Tinted = false;
            for (int i = 0; i < renderers.Length; i++)
                renderers[i].color = _baseColors[i];
        }

        public void SetCard(PieceClass card) => Card = card;

        public void MarkScored() => Scored = true;

        public void BeginAiming(Vector2 position, float angle)
        {
            ResetState();
            State = PieceState.Aiming;
            body.simulated = false;
            SetPose(position, angle);
        }

        public void SetPose(Vector2 position, float angle) =>
            transform.SetPositionAndRotation(new Vector3(position.x, position.y, 0f), Quaternion.Euler(0f, 0f, angle));

        public void Drop(Vector2 position, float angle)
        {
            SetPose(position, angle);
            body.bodyType = RigidbodyType2D.Dynamic;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.simulated = true;
            body.position = position;
            body.rotation = angle;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
            body.WakeUp();
            State = PieceState.Falling;
        }

        // First contact: continuous collision is only needed in free fall (no tunnelling through thin pieces); on a
        // stack it destabilises the contacts (D20), so it is switched off as soon as the piece touches anything.
        public void MarkLanded()
        {
            State = PieceState.Landed;
            body.collisionDetectionMode = CollisionDetectionMode2D.Discrete;
        }

        // Still long enough: counts for height.
        public void MarkSettled()
        {
            State = PieceState.Settled;
            HasSettled = true;
        }

        // A settled piece started moving again (pushed by a later piece).
        public void MarkUnsettled() => State = PieceState.Landed;

        public void MarkFallen() => State = PieceState.Fallen;

        // Below the chaos zone and still (D3): static body, darker sprite. Never moves again this run.
        public void Freeze(float brightness)
        {
            Tinted = false;
            State = PieceState.Frozen;
            FrozenTop = WorldBounds.max.y;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
            body.bodyType = RigidbodyType2D.Static;
            for (int i = 0; i < renderers.Length; i++)
            {
                Color c = _baseColors[i];
                renderers[i].color = new Color(c.r * brightness, c.g * brightness, c.b * brightness, c.a);
            }
        }

        public void UpdateStill(bool still, float deltaTime) => StillTime = still ? StillTime + deltaTime : 0f;

        // Called from BeforeStep while falling: thin pieces must not tunnel through each other.
        public void LimitFallSpeed(float maxSpeed)
        {
            Vector2 velocity = body.linearVelocity;
            if (velocity.y < -maxSpeed)
            {
                velocity.y = -maxSpeed;
                body.linearVelocity = velocity;
            }
        }

        public void ResetForPool()
        {
            Tinted = false;
            ResetState();
            State = PieceState.Pooled;
            body.simulated = false;
            body.bodyType = RigidbodyType2D.Dynamic;
            for (int i = 0; i < renderers.Length; i++)
                renderers[i].color = _baseColors[i];
        }

        // Axis-aligned world bounds of all colliders (no allocations).
        public Bounds WorldBounds
        {
            get
            {
                Bounds bounds = colliders[0].bounds;
                for (int i = 1; i < colliders.Length; i++)
                    bounds.Encapsulate(colliders[i].bounds);
                return bounds;
            }
        }

        // From sprite bounds and the visual children's local position / scale: works while the instance is inactive
        // (Renderer.bounds is empty then). Visual children are unrotated direct children.
        private void MeasureLocalBounds()
        {
            if (renderers == null || renderers.Length == 0)
            {
                LocalCenter = Vector2.zero;
                LocalSize = Vector2.zero;
                return;
            }
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
            Vector2 max = new Vector2(float.MinValue, float.MinValue);
            for (int i = 0; i < renderers.Length; i++)
            {
                Transform visual = renderers[i].transform;
                Bounds sprite = renderers[i].sprite.bounds;
                Vector2 scale = visual.localScale;
                Vector2 center = (Vector2)visual.localPosition + Vector2.Scale(sprite.center, scale);
                Vector2 half = Vector2.Scale(sprite.extents, new Vector2(Mathf.Abs(scale.x), Mathf.Abs(scale.y)));
                min = Vector2.Min(min, center - half);
                max = Vector2.Max(max, center + half);
            }
            LocalCenter = (min + max) * 0.5f;
            LocalSize = max - min;
        }

        private void ResetState()
        {
            HasTouched = false;
            FirstImpactSpeed = 0f;
            StillTime = 0f;
            Scored = false;
            HasSettled = false;
            Card = PieceClass.Safe;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (HasTouched || State != PieceState.Falling)
                return;
            HasTouched = true;
            FirstImpactSpeed = collision.relativeVelocity.magnitude;
        }
    }
}
