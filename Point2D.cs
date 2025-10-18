using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice2
{
    internal class Point2D
    {
        protected float x = 0.0f;
        protected float y = 0.0f;

        // Constructor không tham số
        public Point2D() { }

        // Constructor có tham số
        public Point2D(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        // Getter - Setter
        public float GetX() => x;
        public void SetX(float x) => this.x = x;

        public float GetY() => y;
        public void SetY(float y) => this.y = y;

        // SetXY
        public void SetXY(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        // GetXY trả về mảng float gồm 2 phần tử
        public float[] GetXY()
        {
            return new float[] { x, y };
        }

        // ToString
        public override string ToString()
        {
            return $"({x},{y})";
        }
    }
}
