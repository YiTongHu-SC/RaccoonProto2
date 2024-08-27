using System.Collections.Generic;
using UnityEngine;

namespace Raccoon.Grid
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class HexMesh : MonoBehaviour
    {
        public Color DefaultColor;
        private MeshCollider _meshCollider;
        private Mesh _hexMesh;
        private List<Vector3> _vertices;
        private List<int> _triangles;
        private List<Color> _colors;

        private void Awake()
        {
            GetComponent<MeshFilter>().mesh = _hexMesh = new Mesh();
            _meshCollider = gameObject.AddComponent<MeshCollider>();
            _meshCollider.convex = true;
            _hexMesh.name = "Hex Mesh";
            _vertices = new List<Vector3>();
            _triangles = new List<int>();
            _colors = new List<Color>();
        }

        /// <summary>
        ///  矩形边界划分
        /// </summary>
        /// <param name="bounds"></param>
        public void Triangulate(List<Vector2Int> bounds)
        {
            _hexMesh.Clear();
            _vertices.Clear();
            _triangles.Clear();
            _colors.Clear();
            //
            var p0 = new Vector3(bounds[0].x, bounds[0].y, 0);
            var p1 = new Vector3(bounds[1].x, bounds[0].y, 0);
            var p2 = new Vector3(bounds[1].x, bounds[1].y, 0);
            var p3 = new Vector3(bounds[0].x, bounds[1].y, 0);
            AddTriangle(p0, p1, p3);
            AddTriangleColor(DefaultColor);
            AddTriangle(p1, p2, p3);
            AddTriangleColor(DefaultColor);
            _hexMesh.vertices = _vertices.ToArray();
            _hexMesh.colors = _colors.ToArray();
            _hexMesh.triangles = _triangles.ToArray();
            _hexMesh.RecalculateNormals();
            _meshCollider.sharedMesh = _hexMesh;
        }

        public void Triangulate(List<HexCell> cells)
        {
            _hexMesh.Clear();
            _vertices.Clear();
            _triangles.Clear();
            _colors.Clear();
            foreach (var t in cells)
            {
                Triangulate(t);
            }

            _hexMesh.vertices = _vertices.ToArray();
            _hexMesh.colors = _colors.ToArray();
            _hexMesh.triangles = _triangles.ToArray();
            _hexMesh.RecalculateNormals();
            _meshCollider.sharedMesh = _hexMesh;
        }

        private void Triangulate(HexCell cell)
        {
            Vector3 center = cell.transform.localPosition;
            for (int i = 0; i < 6; i++)
            {
                AddTriangle(
                    center,
                    center + HexMetrics.Corners[i],
                    center + HexMetrics.Corners[i + 1]
                );
                AddTriangleColor(cell.TestColor);
            }
        }

        private void AddTriangle(Vector3 v1, Vector3 v2, Vector3 v3)
        {
            int vertexIndex = _vertices.Count;
            _vertices.Add(v1);
            _vertices.Add(v2);
            _vertices.Add(v3);
            _triangles.Add(vertexIndex);
            _triangles.Add(vertexIndex + 1);
            _triangles.Add(vertexIndex + 2);
        }

        private void AddTriangleColor(Color color)
        {
            _colors.Add(color);
            _colors.Add(color);
            _colors.Add(color);
        }
    }
}