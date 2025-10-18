using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice2
{
    internal class Point3D : Point2D
    {
        private float z = 0.0f;

        // Constructor không tham số
        public Point3D() : base() { }

        // Constructor có tham số
        public Point3D(float x, float y, float z) : base(x, y)
        {
            this.z = z;
        }

        // Getter - Setter cho z
        public float GetZ() => z;
        public void SetZ(float z) => this.z = z;

        // SetXYZ
        public void SetXYZ(float x, float y, float z)
        {
            SetXY(x, y);
            this.z = z;
        }

        // GetXYZ trả về mảng float gồm 3 phần tử
        public float[] GetXYZ()
        {
            return new float[] { x, y, z };
        }

        // ToString override
        public override string ToString()
        {
            return $"({x},{y},{z})";
        }
    }
}
