using UnityEngine;

namespace honeyliquid.SDFObjects {
    /// <summary>
    /// Wire drawing shared by the collider components.
    /// </summary>
    public static class ColliderGizmos {
        private const int CircleSteps = 32;

        public static readonly Color Color = new(0.35f, 1f, 0.55f, 0.9f);

        /// <summary>
        /// Draws an outline spun around the Y axis of the given matrix.
        /// </summary>
        public static void DrawProfile(Matrix4x4 matrix, ColliderProfile profile) {
            Matrix4x4 previous = Gizmos.matrix;
            Gizmos.matrix = matrix;

            int count = profile.Closed ? profile.Points.Length : profile.Points.Length - 1;
            for (int quarter = 0; quarter < 4; quarter++) {
                float angle = quarter * 0.5f * Mathf.PI;
                Vector3 direction = new(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                for (int i = 0; i < count; i++) {
                    Vector2 from = profile.Points[i];
                    Vector2 to = profile.Points[(i + 1) % profile.Points.Length];
                    Gizmos.DrawLine((direction * from.x) + (Vector3.up * from.y), (direction * to.x) + (Vector3.up * to.y));
                }
            }

            foreach (int ring in profile.Rings) {
                Vector2 point = profile.Points[ring];
                DrawCircle(Vector3.up * point.y, point.x);
            }

            Gizmos.matrix = previous;
        }

        /// <summary>
        /// Draws a capsule between two world points, with its own radius at each end.
        /// </summary>
        public static void DrawCapsule(Vector3 start, Vector3 end, float startRadius, float endRadius) {
            Gizmos.DrawWireSphere(start, startRadius);
            Gizmos.DrawWireSphere(end, endRadius);

            Vector3 axis = end - start;
            if (axis.sqrMagnitude < 1e-10f) {
                return;
            }

            Vector3 side = Vector3.Cross(axis, (Mathf.Abs(axis.normalized.y) < 0.9f) ? Vector3.up : Vector3.right).normalized;
            Vector3 other = Vector3.Cross(axis, side).normalized;
            foreach (Vector3 offset in new[] { side, -side, other, -other }) {
                Gizmos.DrawLine(start + (offset * startRadius), end + (offset * endRadius));
            }
        }

        private static void DrawCircle(Vector3 centre, float radius) {
            Vector3 previous = centre + (Vector3.right * radius);
            for (int i = 1; i <= CircleSteps; i++) {
                float angle = (i * 2f * Mathf.PI) / CircleSteps;
                Vector3 next = centre + (new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius);
                Gizmos.DrawLine(previous, next);
                previous = next;
            }
        }
    }
}