namespace Practice2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Point2D
            Point2D p1 = new Point2D();
            Point2D p2 = new Point2D(3.5f, 4.2f);

            Console.WriteLine("Point2D mac dinh: " + p1);
            Console.WriteLine("Point2D khoi tao: " + p2);

            p1.SetXY(1.5f, 2.5f);
            Console.WriteLine("Sau khi setXY: " + p1);

            float[] xy = p2.GetXY();
            Console.WriteLine($"Toa do p2: x = {xy[0]}, y = {xy[1]}");

            // Point3D
            Point3D p3 = new Point3D();
            Point3D p4 = new Point3D(2.1f, 3.4f, 5.6f);

            Console.WriteLine("Point3D mac dinh: " + p3);
            Console.WriteLine("Point3D khoi tao: " + p4);

            p3.SetXYZ(1.1f, 2.2f, 3.3f);
            Console.WriteLine("Sau khi SetXYZ: " + p3);

            float[] xyz = p4.GetXYZ();
            Console.WriteLine($"Toa do p4: x = {xyz[0]}, y = {xyz[1]}, z = {xyz[2]}");
        }
    }
}
