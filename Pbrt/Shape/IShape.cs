using Pbrt.Material;
using Pbrt.Vector;

namespace Pbrt.Shape;

public class HitRecord
{
    public Vector3 Point { get; set; } // Точка пересечения
    public Vector3 Normal { get; set; } // Нормаль в точке пересечения
    public double Distance { get; set; } // Расстояние от начала луча (t)
    public bool FrontFace { get; set; } // Попали ли мы в переднюю грань
    public Material.IMaterial Material { get; set; } // Материал, на который попали
}

public interface IShape
{
    bool Hit(Ray.Ray ray, double tMin, double tMax, out HitRecord hitRecord);
}