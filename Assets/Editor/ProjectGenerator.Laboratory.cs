using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

namespace CoreEscape
{
    public static partial class ProjectGenerator
    {
        private static void TuneEnemy(EnemyAI brain)
        {
            const float guardSpeed = 4.65f;
            Float(brain, "speed", guardSpeed);
            Float(brain, "detectionRadius", 14f);
            Integer(brain, "damage", 50);
            brain.GetComponent<NavMeshAgent>().speed = guardSpeed;
        }

        private static void DetailEnemy(Transform robot)
        {
            Transform pedestal = robot.Find("Base");
            pedestal.localPosition = new Vector3(0, 0.18f, 0);
            pedestal.localScale = new Vector3(0.79f, 0.14f, 0.77f);
            robot.Find("Body").localScale = new Vector3(0.65f, 0.44f, 0.58f);
            Transform head = robot.Find("Head");
            head.localPosition = new Vector3(0, 0.93f, 0.065f);
            head.localScale = new Vector3(0.51f, 0.28f, 0.41f);
            Transform visor = robot.Find("Visor");
            visor.localPosition = new Vector3(0, 0.955f, 0.316f);
            visor.localScale = new Vector3(0.38f, 0.065f, 0.023f);

            var shell = Node("ShellDetails", robot).transform;
            Block("VisorFrame", shell, new Vector3(0, 0.955f, 0.289f), new Vector3(0.44f, 0.12f, 0.05f), metal, false);
            Block("ShoulderBand", shell, new Vector3(0, 0.75f, 0.01f), new Vector3(0.69f, 0.09f, 0.55f), dark, false);
            Block("Armor", shell, new Vector3(0, 0.56f, 0.306f), new Vector3(0.53f, 0.24f, 0.09f), wall, false);
            Block("Bumper", shell, new Vector3(0, 0.345f, 0.272f), new Vector3(0.61f, 0.095f, 0.24f), metal, false);
            for (int i = 0; i < 3; i++)
                Block("Vent", shell, new Vector3(0, 0.53f + i * 0.045f, 0.357f), new Vector3(0.22f, 0.016f, 0.018f), dark, false);

            foreach (float side in new[] { -1f, 1f })
            {
                string suffix = side < 0 ? "Left" : "Right";
                var wheel = Shape(PrimitiveType.Cylinder, "Wheel" + suffix, shell, new Vector3(side * 0.32f, 0.205f, 0),
                    new Vector3(0.37f, 0.073f, 0.37f), dark, false);
                wheel.transform.localRotation = Quaternion.Euler(0, 0, 90);
                var hub = Shape(PrimitiveType.Cylinder, "Hub" + suffix, shell, new Vector3(side * 0.398f, 0.205f, 0),
                    new Vector3(0.17f, 0.012f, 0.17f), metal, false);
                hub.transform.localRotation = Quaternion.Euler(0, 0, 90);
                Block("WarningTab" + suffix, shell, new Vector3(side * 0.198f, 0.56f, 0.357f),
                    new Vector3(0.04f, 0.11f, 0.018f), trim, false);
            }
        }

        private static void MarkLaboratory(Transform laboratory)
        {
            var markings = Node("IndustrialMarkings", laboratory).transform;
            Mesh tape = MakeHazardTape();
            var colors = new[]
            {
                Paint("HazardYellow", "#D7A53E"),
                Paint("HazardCharcoal", "#1D2023")
            };
            Quaternion flat = Quaternion.Euler(90, 0, 0);

            PlaceTape("ExitThreshold", new Vector3(0, 0.009f, 11.55f), 3.1f, 0.47f, flat);
            PlaceTape("ExitJambLeft", new Vector3(-2.01f, 0.65f, 12.337f), 0.65f, 0.19f, Quaternion.identity);
            PlaceTape("ExitJambRight", new Vector3(2.01f, 0.65f, 12.337f), 0.65f, 0.19f, Quaternion.identity);
            PlaceTape("WestWorkbench", new Vector3(-10.4f, 0.009f, 1.68f), 1.65f, 0.3f, flat);
            PlaceTape("EastWorkbench", new Vector3(9.7f, 0.009f, -2.94f), 1.65f, 0.3f, flat);
            PlaceTape("WestDividerCorner", new Vector3(-2.5f, 0.009f, -4.97f), 1.2f, 0.25f, flat);

            for (int i = 0; i < 5; i++)
            {
                float z = -8f + i * 4f;
                Block("LaneLeft", markings, new Vector3(-1.19f, 0.005f, z), new Vector3(0.075f, 0.004f, 1.55f), trim, false);
                Block("LaneRight", markings, new Vector3(1.19f, 0.005f, z), new Vector3(0.075f, 0.004f, 1.55f), trim, false);
            }

            void PlaceTape(string name, Vector3 position, float width, float height, Quaternion orientation)
            {
                GameObject strip = Node(name, markings, position);
                strip.transform.localRotation = orientation;
                strip.transform.localScale = new Vector3(width, height, 1f);
                strip.AddComponent<MeshFilter>().sharedMesh = tape;
                var renderer = strip.AddComponent<MeshRenderer>();
                renderer.sharedMaterials = colors;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
            }
        }

        private static Mesh MakeHazardTape()
        {
            var vertices = new List<Vector3>();
            var yellow = new List<int>();
            var charcoal = new List<int>();
            const float half = 0.5f;
            const float band = 0.125f;
            const float slope = 0.09f;

            // Соседние полосы делят одну плоскость и не перекрывают друг друга.
            for (int i = -1; i < 8; i++)
            {
                float left = -half + i * band;
                int start = vertices.Count;
                vertices.Add(new Vector3(Mathf.Clamp(left, -half, half), -half, 0));
                vertices.Add(new Vector3(Mathf.Clamp(left + slope, -half, half), half, 0));
                vertices.Add(new Vector3(Mathf.Clamp(left + band + slope, -half, half), half, 0));
                vertices.Add(new Vector3(Mathf.Clamp(left + band, -half, half), -half, 0));
                var triangles = i % 2 == 0 ? yellow : charcoal;
                triangles.AddRange(new[] { start, start + 1, start + 2, start, start + 2, start + 3 });
            }

            var mesh = new Mesh { name = "Hazard Tape", subMeshCount = 2 };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(yellow, 0);
            mesh.SetTriangles(charcoal, 1);
            mesh.RecalculateNormals();
            return Asset(mesh, "Assets/Models/HazardTape.asset");
        }
    }
}
