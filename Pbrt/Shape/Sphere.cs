using Pbrt.Vector;

namespace Pbrt.Shape;

public class Sphere: IShape
{
    public Vector3 Center { get; }
    public double Radius { get; }
    
    public Material.IMaterial Material { get; }

    public Sphere(Vector3 center, double radius, Material.IMaterial material)
    {
        Center = center;
        Radius = radius;
        Material = material;
    }

    public bool Hit(Ray.Ray ray, double tMin, double tMax, out HitRecord hitRecord)
    {
        hitRecord = new HitRecord();
        
        // Вектор от центра сферы к началу луча
        Vector3 oc = ray.Origin - Center;
        
        // Коэффициенты квадратного уравнения at² + bt + c = 0
        double a = Vector3.Dot(ray.Direction, ray.Direction);
        double b = 2.0 * Vector3.Dot(oc, ray.Direction);
        double c = Vector3.Dot(oc, oc) - Radius * Radius;
        
        // Дискриминант
        double discriminant = b * b - 4 * a * c;

        if (discriminant < 0) return false; //Нет пересечения

        // Находим ближайшее пересечение
        double sqrtD = Math.Sqrt(discriminant);
        double root = (-b - sqrtD) / (2.0 * a);

        if (root < tMin || root > tMax)
        {
            root = (-b + sqrtD) / (2.0 * a);
            if (root < tMin || root > tMax) return false;
        }
        
        
        // Заполняем информацию о пересечении
        hitRecord.Distance = root;
        hitRecord.Point = ray.At(root);
        hitRecord.Normal = (hitRecord.Point - Center) / Radius; // Нормализованная нормаль
        hitRecord.FrontFace = Vector3.Dot(ray.Direction, hitRecord.Normal) < 0;
        hitRecord.Material = Material;
        return true;
    }
}