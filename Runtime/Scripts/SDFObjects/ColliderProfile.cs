using System.Collections.Generic;

using UnityEngine;

namespace honeyliquid.SDFObjects {
    /// <summary>
    /// The outline of a collider that is a solid of revolution: a line of (radius, height) points that is spun around the Y axis.
    /// Gizmos and visual meshes are both made from it, so what is drawn is what the solver collides with.
    /// </summary>
    public readonly struct ColliderProfile {
        private const int ArcSteps = 12;

        /// <summary>
        /// Outline points, x is the distance from the axis and y the height. They run anticlockwise around the solid.
        /// </summary>
        public readonly Vector2[] Points;

        /// <summary>
        /// True when the last point joins back to the first.
        /// </summary>
        public readonly bool Closed;

        /// <summary>
        /// Indices of the points worth drawing a full circle through in a wire gizmo.
        /// </summary>
        public readonly int[] Rings;

        public ColliderProfile(Vector2[] points, bool closed, int[] rings) {
            Points = points;
            Closed = closed;
            Rings = rings;
        }

        /// <summary>
        /// The native Bowl shape: the lower half of a hollow sphere, opening towards +Y.
        /// </summary>
        public static ColliderProfile Bowl(float outerRadius, float innerRadius) {
            List<Vector2> points = new();
            AddArc(points, Vector2.zero, outerRadius, -90f, 0f);
            AddArc(points, Vector2.zero, innerRadius, 0f, -90f);
            return new ColliderProfile(points.ToArray(), false, new[] { ArcSteps, ArcSteps + 1 });
        }

        public static ColliderProfile Capsule(float radius, float halfHeight) {
            float straight = Mathf.Max(halfHeight - radius, 0f);
            List<Vector2> points = new();
            AddArc(points, new Vector2(0f, -straight), radius, -90f, 0f);
            AddArc(points, new Vector2(0f, straight), radius, 0f, 90f);
            return new ColliderProfile(points.ToArray(), false, new[] { ArcSteps, ArcSteps + 1 });
        }

        public static ColliderProfile Cylinder(float radius, float halfHeight) {
            Vector2[] points = {
                new(0f, -halfHeight),
                new(radius, -halfHeight),
                new(radius, halfHeight),
                new(0f, halfHeight)
            };
            return new ColliderProfile(points, false, new[] { 1, 2 });
        }

        public static ColliderProfile Tube(float radius, float halfHeight, float wall, bool closedBottom) {
            float inner = Mathf.Max(radius - wall, 0f);
            if (closedBottom) {
                Vector2[] cup = {
                    new(0f, -halfHeight),
                    new(radius, -halfHeight),
                    new(radius, halfHeight),
                    new(inner, halfHeight),
                    new(inner, wall - halfHeight),
                    new(0f, wall - halfHeight)
                };
                return new ColliderProfile(cup, false, new[] { 1, 2, 3, 4 });
            }

            Vector2[] pipe = {
                new(radius, -halfHeight),
                new(radius, halfHeight),
                new(inner, halfHeight),
                new(inner, -halfHeight)
            };
            return new ColliderProfile(pipe, true, new[] { 0, 1, 2, 3 });
        }

        public static ColliderProfile Torus(float radius, float ringRadius) {
            Vector2[] points = new Vector2[ArcSteps];
            for (int i = 0; i < ArcSteps; i++) {
                float angle = (((i * 360f) / ArcSteps) - 90f) * Mathf.Deg2Rad;
                points[i] = new Vector2(radius + (Mathf.Cos(angle) * ringRadius), Mathf.Sin(angle) * ringRadius);
            }

            return new ColliderProfile(points, true, new[] { 0, ArcSteps / 4, ArcSteps / 2, (3 * ArcSteps) / 4 });
        }

        /// <summary>
        /// Builds a mesh by spinning the outline around the Y axis.
        /// </summary>
        /// <param name="segments">How many slices the full turn is cut into.</param>
        public Mesh BuildMesh(int segments = 48) {
            List<Vector3> vertices = new();
            List<Vector3> normals = new();
            List<int> triangles = new();
            int count = Closed ? Points.Length : Points.Length - 1;

            for (int i = 0; i < count; i++) {
                Vector2 from = Points[i];
                Vector2 to = Points[(i + 1) % Points.Length];
                Vector2 along = to - from;
                if (along.sqrMagnitude < 1e-12f) {
                    continue;
                }

                // The outline runs anticlockwise, so the outside is on its right
                Vector2 outward = new Vector2(along.y, -along.x).normalized;
                int first = vertices.Count;

                for (int s = 0; s <= segments; s++) {
                    float angle = (s * 2f * Mathf.PI) / segments;
                    float cos = Mathf.Cos(angle);
                    float sin = Mathf.Sin(angle);
                    Vector3 normal = new(outward.x * cos, outward.y, outward.x * sin);
                    vertices.Add(new Vector3(from.x * cos, from.y, from.x * sin));
                    vertices.Add(new Vector3(to.x * cos, to.y, to.x * sin));
                    normals.Add(normal);
                    normals.Add(normal);
                }

                for (int s = 0; s < segments; s++) {
                    int a = first + (s * 2);
                    int b = a + 1;
                    int c = a + 2;
                    int d = a + 3;
                    AddTriangle(triangles, vertices, normals, a, b, c);
                    AddTriangle(triangles, vertices, normals, c, b, d);
                }
            }

            Mesh mesh = new() { name = "Honey Liquid Collider Visual" };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AddArc(List<Vector2> points, Vector2 centre, float radius, float fromDegrees, float toDegrees) {
            for (int i = 0; i <= ArcSteps; i++) {
                float angle = Mathf.Lerp(fromDegrees, toDegrees, (float)i / ArcSteps) * Mathf.Deg2Rad;
                points.Add(centre + (new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius));
            }
        }

        private static void AddTriangle(List<int> triangles, List<Vector3> vertices, List<Vector3> normals, int a, int b, int c) {
            Vector3 face = Vector3.Cross(vertices[b] - vertices[a], vertices[c] - vertices[a]);
            if (face.sqrMagnitude < 1e-14f) {
                // A triangle that touches the axis with two of its corners has no area
                return;
            }

            triangles.Add(a);
            if (Vector3.Dot(face, normals[a]) >= 0f) {
                triangles.Add(b);
                triangles.Add(c);
            }
            else {
                triangles.Add(c);
                triangles.Add(b);
            }
        }
    }
}