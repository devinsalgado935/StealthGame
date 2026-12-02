using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class FOV : MonoBehaviour
{
    public float distance = 10f;
    public float angle = 30f;
    public float height = 0.1f;
    public int rayCount = 50;

    private Mesh mesh;

    void Start()
    {
        mesh = new Mesh();
        mesh.name = "Vision Cone";
        GetComponent<MeshFilter>().mesh = mesh;
    }

    void Update()
    {
        DrawVisionCone();
    }

    void DrawVisionCone()
    {
        int playerLayer = 1 << LayerMask.NameToLayer("Player");

        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();

        Vector3 origin = transform.position + Vector3.up * height;

        // Center of the fan
        vertices.Add(transform.InverseTransformPoint(origin));

        for (int i = 0; i <= rayCount; i++)
        {
            float currentAngle = Mathf.Lerp(-angle / 2f, angle / 2f, i / (float)rayCount);

            Vector3 direction =
                Quaternion.Euler(0, currentAngle, 0) * transform.forward;

            RaycastHit hit;

            Vector3 endPoint;

            if (Physics.Raycast(origin, direction, out hit, distance))
            {
                endPoint = hit.point;

                if (((1 << hit.collider.gameObject.layer) & playerLayer) != 0)
                {
                    Debug.Log("Player Found");
                    SceneManager.LoadScene("Finished");
                }
            }
            else
            {
                endPoint = origin + direction * distance;
            }

            vertices.Add(transform.InverseTransformPoint(endPoint));
        }

        for (int i = 1; i < vertices.Count - 1; i++)
        {
            triangles.Add(0);
            triangles.Add(i);
            triangles.Add(i + 1);
        }

        mesh.Clear();
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.RecalculateNormals();
    }
}
