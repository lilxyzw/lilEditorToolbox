using System.Linq;
using UnityEditor;
using UnityEngine;

namespace jp.lilxyzw.editortoolbox
{
    [Tooltip("Displays the polygon count of the object.")]
    internal class PolygonCounter : IHierarchyExtensionComponent
    {
        public int Priority => 300;
        private const float WIDTH = 56f;

        public void OnGUI(ref Rect currentRect, GameObject gameObject, EntityId entityId, Rect fullRect)
        {
            int tris = 0;
            if (EditorToolboxSettings.instance.hierarchyIncludeChildObjectPolygons)
            {
                tris += gameObject.GetComponentsInChildren<SkinnedMeshRenderer>().Where(c => c.sharedMesh).Sum(c => c.sharedMesh.triangles.Length);
                tris += gameObject.GetComponentsInChildren<MeshFilter>().Where(c => c.sharedMesh).Sum(c => c.sharedMesh.triangles.Length);
            }
            else
            {
                tris += gameObject.GetComponent<SkinnedMeshRenderer>() is SkinnedMeshRenderer s && s && s.sharedMesh ? s.sharedMesh.triangles.Length : 0;
                tris += gameObject.GetComponent<MeshFilter>() is MeshFilter f && f && f.sharedMesh ? f.sharedMesh.triangles.Length : 0;
            }
            if (tris > 0)
            {
                currentRect.x -= WIDTH;
                currentRect.width = WIDTH;
                EditorGUI.LabelField(currentRect, $"△{tris/3}");
            }
        }
    }
}
