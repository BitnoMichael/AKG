using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Numerics;

namespace AKG
{
    public class ObjParser
    {
        public List<Vector4> Vertices { get; } = new List<Vector4>();
        public List<List<int>> Faces { get; } = new List<List<int>>();

        public void Parse(string filename)
        {
            Vertices.Clear();
            Faces.Clear();

            foreach (string line in File.ReadLines(filename))
            {
                if (string.IsNullOrWhiteSpace(line) || line[0] == '#')
                    continue;

                string[] parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 0) continue;

                switch (parts[0])
                {
                    case "v":
                        // v x y z [w]
                        float x = float.Parse(parts[1], CultureInfo.InvariantCulture);
                        float y = float.Parse(parts[2], CultureInfo.InvariantCulture);
                        float z = float.Parse(parts[3], CultureInfo.InvariantCulture);
                        float w = parts.Length > 4 ? float.Parse(parts[4], CultureInfo.InvariantCulture) : 1.0f;
                        Vertices.Add(new Vector4(x, y, z, w));
                        break;

                    case "f":
                        var faceIndices = new List<int>();
                        for (int i = 1; i < parts.Length; i++)
                        {
                            string token = parts[i];
                            // Форматы: f v1 v2 v3  или f v1/vt1 v2/vt2 ... или f v1//vn1 ...
                            int slashIndex = token.IndexOf('/');
                            if (slashIndex == -1)
                            {
                                // только индекс вершины
                                faceIndices.Add(int.Parse(token));
                            }
                            else
                            {
                                // берём часть до первого '/'
                                string vIndexStr = token.Substring(0, slashIndex);
                                faceIndices.Add(int.Parse(vIndexStr));
                            }
                        }
                        if (faceIndices.Count >= 3)
                            Faces.Add(faceIndices);
                        break;
                }
            }
        }
    }
}