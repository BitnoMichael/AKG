using System;

namespace AKG
{
    public struct Vector4
    {
        public float X, Y, Z, W;
        public Vector4(float x, float y, float z, float w)
        {
            X = x; Y = y; Z = z; W = w;
        }

        public static Vector4 operator -(Vector4 a, Vector4 b)
        {
            return new Vector4(a.X - b.X, a.Y - b.Y, a.Z - b.Z, a.W - b.W);
        }
    }

    public class Matrix4
    {
        private float[,] m = new float[4, 4];

        public Matrix4()
        {
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++)
                    m[i, j] = 0;
        }

        public static Matrix4 Identity()
        {
            Matrix4 mat = new Matrix4();
            for (int i = 0; i < 4; i++)
                mat.m[i, i] = 1;
            return mat;
        }

        public static Matrix4 operator *(Matrix4 a, Matrix4 b)
        {
            Matrix4 result = new Matrix4();
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++)
                    for (int k = 0; k < 4; k++)
                        result.m[i, j] += a.m[i, k] * b.m[k, j];
            return result;
        }

        public static Vector4 operator *(Matrix4 mat, Vector4 vec)
        {
            return new Vector4(
                mat.m[0, 0] * vec.X + mat.m[0, 1] * vec.Y + mat.m[0, 2] * vec.Z + mat.m[0, 3] * vec.W,
                mat.m[1, 0] * vec.X + mat.m[1, 1] * vec.Y + mat.m[1, 2] * vec.Z + mat.m[1, 3] * vec.W,
                mat.m[2, 0] * vec.X + mat.m[2, 1] * vec.Y + mat.m[2, 2] * vec.Z + mat.m[2, 3] * vec.W,
                mat.m[3, 0] * vec.X + mat.m[3, 1] * vec.Y + mat.m[3, 2] * vec.Z + mat.m[3, 3] * vec.W
            );
        }

        public static Matrix4 Translate(float tx, float ty, float tz)
        {
            Matrix4 mat = Identity();
            mat.m[0, 3] = tx;
            mat.m[1, 3] = ty;
            mat.m[2, 3] = tz;
            return mat;
        }

        public static Matrix4 Scale(float sx, float sy, float sz)
        {
            Matrix4 mat = Identity();
            mat.m[0, 0] = sx;
            mat.m[1, 1] = sy;
            mat.m[2, 2] = sz;
            return mat;
        }

        public static Matrix4 RotateX(float angleRad)
        {
            Matrix4 mat = Identity();
            float c = (float)Math.Cos(angleRad);
            float s = (float)Math.Sin(angleRad);
            mat.m[1, 1] = c;
            mat.m[1, 2] = -s;
            mat.m[2, 1] = s;
            mat.m[2, 2] = c;
            return mat;
        }

        public static Matrix4 RotateY(float angleRad)
        {
            Matrix4 mat = Identity();
            float c = (float)Math.Cos(angleRad);
            float s = (float)Math.Sin(angleRad);
            mat.m[0, 0] = c;
            mat.m[0, 2] = s;
            mat.m[2, 0] = -s;
            mat.m[2, 2] = c;
            return mat;
        }

        public static Matrix4 RotateZ(float angleRad)
        {
            Matrix4 mat = Identity();
            float c = (float)Math.Cos(angleRad);
            float s = (float)Math.Sin(angleRad);
            mat.m[0, 0] = c;
            mat.m[0, 1] = -s;
            mat.m[1, 0] = s;
            mat.m[1, 1] = c;
            return mat;
        }

        public static Matrix4 LookAt(Vector4 eye, Vector4 target, Vector4 up)
        {
            Vector4 zAxis = (eye - target).Normalized();
            Vector4 xAxis = up.Cross(zAxis).Normalized();
            Vector4 yAxis = zAxis.Cross(xAxis).Normalized();

            Matrix4 mat = new Matrix4();
            mat.m[0, 0] = xAxis.X; mat.m[0, 1] = xAxis.Y; mat.m[0, 2] = xAxis.Z; mat.m[0, 3] = -Dot(xAxis, eye);
            mat.m[1, 0] = yAxis.X; mat.m[1, 1] = yAxis.Y; mat.m[1, 2] = yAxis.Z; mat.m[1, 3] = -Dot(yAxis, eye);
            mat.m[2, 0] = zAxis.X; mat.m[2, 1] = zAxis.Y; mat.m[2, 2] = zAxis.Z; mat.m[2, 3] = -Dot(zAxis, eye);
            mat.m[3, 3] = 1;
            return mat;
        }

        public static Matrix4 Perspective(float fovY, float aspect, float zNear, float zFar)
        {
            float f = 1.0f / (float)Math.Tan(fovY / 2);
            Matrix4 mat = new Matrix4();
            mat.m[0, 0] = f / aspect;
            mat.m[1, 1] = f;
            mat.m[2, 2] = (zFar + zNear) / (zNear - zFar);
            mat.m[2, 3] = (2 * zFar * zNear) / (zNear - zFar);
            mat.m[3, 2] = -1;
            return mat;
        }

        public static Matrix4 Viewport(float xmin, float ymin, float width, float height)
        {
            Matrix4 mat = new Matrix4();
            mat.m[0, 0] = width / 2;
            mat.m[0, 3] = xmin + width / 2;
            mat.m[1, 1] = -height / 2;
            mat.m[1, 3] = ymin + height / 2;
            mat.m[2, 2] = 1;
            mat.m[3, 3] = 1;
            return mat;
        }

        private static float Dot(Vector4 a, Vector4 b)
        {
            return a.X * b.X + a.Y * b.Y + a.Z * b.Z;
        }
    }

    public static class VectorExtensions
    {
        public static Vector4 Normalized(this Vector4 v)
        {
            float len = (float)Math.Sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z);
            if (len == 0) return v;
            return new Vector4(v.X / len, v.Y / len, v.Z / len, v.W);
        }

        public static Vector4 Cross(this Vector4 a, Vector4 b)
        {
            return new Vector4(
                a.Y * b.Z - a.Z * b.Y,
                a.Z * b.X - a.X * b.Z,
                a.X * b.Y - a.Y * b.X,
                0);
        }
    }
}