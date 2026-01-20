using Pbrt.Shape;

namespace Pbrt.Scene;

public class Scene
{
    private readonly List<IShape> _objects = new();
    
    public void Add(IShape shape) => _objects.Add(shape);

    public bool Hit(Ray.Ray ray, double tMin, double tMax, out HitRecord hitRecord)
    {
        hitRecord = new HitRecord();
        bool hitAnything = false;
        double closestSoFar = tMax;

        foreach (var obj in _objects)
        {
            if (obj.Hit(ray, tMin, closestSoFar, out var tempRecord))
            {
                hitAnything = true;
                closestSoFar = tempRecord.Distance;
                hitRecord = tempRecord;
            }
        }

        return hitAnything;
    }
}