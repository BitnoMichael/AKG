using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace AKG
{
    public partial class MainWindow : Window
    {
        private WriteableBitmap _bitmap;
        private const int BITMAP_WIDTH = 800;
        private const int BITMAP_HEIGHT = 600;
        private byte[] _pixelBuffer;
        private bool _bufferDirty;

        public MainWindow()
        {
            InitializeComponent();
            InitializeBitmap();
        }

        private void InitializeBitmap()
        {
            _bitmap = new WriteableBitmap(BITMAP_WIDTH, BITMAP_HEIGHT, 96, 96, PixelFormats.Bgra32, null);
            MainImage.Source = _bitmap;
            _pixelBuffer = new byte[BITMAP_HEIGHT * _bitmap.BackBufferStride];
            ClearBitmap();
        }

        private void ClearBitmap()
        {
            for (int i = 0; i < _pixelBuffer.Length; i += 4)
            {
                _pixelBuffer[i] = 255;
                _pixelBuffer[i + 1] = 255;
                _pixelBuffer[i + 2] = 255;
                _pixelBuffer[i + 3] = 255;
            }
            _bitmap.WritePixels(new Int32Rect(0, 0, BITMAP_WIDTH, BITMAP_HEIGHT),
                               _pixelBuffer, _bitmap.BackBufferStride, 0);
            _bufferDirty = false;
        }

        private void SetPixel(int x, int y, Color color)
        {
            if (x < 0 || x >= BITMAP_WIDTH || y < 0 || y >= BITMAP_HEIGHT)
                return;
            int stride = _bitmap.BackBufferStride;
            int index = y * stride + x * 4;
            _pixelBuffer[index] = color.B;
            _pixelBuffer[index + 1] = color.G;
            _pixelBuffer[index + 2] = color.R;
            _pixelBuffer[index + 3] = color.A;
            _bufferDirty = true;
        }

        private void FlushPixels()
        {
            if (_bufferDirty)
            {
                _bitmap.WritePixels(new Int32Rect(0, 0, BITMAP_WIDTH, BITMAP_HEIGHT),
                                   _pixelBuffer, _bitmap.BackBufferStride, 0);
                _bufferDirty = false;
            }
        }

        private void OpenFileBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "OBJ files (*.obj)|*.obj|All files (*.*)|*.*",
                Title = "Выберите OBJ файл"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    ClearBitmap();
                    DrawModel(openFileDialog.FileName);
                    FlushPixels();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при обработке файла: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DrawModel(string filename)
        {
            ObjParser parser = new ObjParser();
            parser.Parse(filename);

            if (parser.Vertices.Count == 0) return;

            float minX = float.MaxValue, minY = float.MaxValue, minZ = float.MaxValue;
            float maxX = float.MinValue, maxY = float.MinValue, maxZ = float.MinValue;

            foreach (var v in parser.Vertices)
            {
                if (v.X < minX) minX = v.X;
                if (v.Y < minY) minY = v.Y;
                if (v.Z < minZ) minZ = v.Z;
                if (v.X > maxX) maxX = v.X;
                if (v.Y > maxY) maxY = v.Y;
                if (v.Z > maxZ) maxZ = v.Z;
            }

            float centerX = (minX + maxX) / 2;
            float centerY = (minY + maxY) / 2;
            float centerZ = (minZ + maxZ) / 2;

            float sizeX = maxX - minX;
            float sizeY = maxY - minY;
            float sizeZ = maxZ - minZ;
            float maxSize = Math.Max(sizeX, Math.Max(sizeY, sizeZ));
            float scale = maxSize > 0 ? 4.5f / maxSize : 1.0f;

            Matrix4 modelMatrix = Matrix4.Scale(scale, scale, scale) * Matrix4.Translate(-centerX, -centerY, -centerZ);

            Vector4 eye = new Vector4(0, 0, 5, 1);
            Vector4 target = new Vector4(0, 0, 0, 1);
            Vector4 up = new Vector4(0, 1, 0, 0);
            Matrix4 viewMatrix = Matrix4.LookAt(eye, target, up);
            float fov = 60 * (float)Math.PI / 180;
            float aspect = (float)BITMAP_WIDTH / BITMAP_HEIGHT;
            float near = 0.1f;
            float far = 100f;
            Matrix4 projMatrix = Matrix4.Perspective(fov, aspect, near, far);
            Matrix4 viewportMatrix = Matrix4.Viewport(0, 0, BITMAP_WIDTH, BITMAP_HEIGHT);
            Matrix4 mvp = viewportMatrix * projMatrix * viewMatrix * modelMatrix;

            List<Vector4> vertices = parser.Vertices;
            List<Vector4> transformed = new List<Vector4>(vertices.Count);
            foreach (var v in vertices)
            {
                Vector4 clip = mvp * v;
                if (clip.W != 0)
                {
                    clip.X /= clip.W;
                    clip.Y /= clip.W;
                    clip.Z /= clip.W;
                }
                transformed.Add(clip);
            }

            foreach (var face in parser.Faces)
            {
                for (int i = 0; i < face.Count; i++)
                {
                    int i1 = face[i];
                    int i2 = face[(i + 1) % face.Count];
                    Vector4 p1 = transformed[i1 - 1];
                    Vector4 p2 = transformed[i2 - 1];
                    int x1 = (int)p1.X;
                    int y1 = (int)p1.Y;
                    int x2 = (int)p2.X;
                    int y2 = (int)p2.Y;
                    Bresenham.DrawLine(x1, y1, x2, y2, (x, y) => SetPixel(x, y, Colors.Black));
                }
            }
        }
    }
}