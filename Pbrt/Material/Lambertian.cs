using Pbrt.Shape;
using Pbrt.Vector;

namespace Pbrt.Material;

public class Lambertian: IMaterial
{
    public Vector3 Albedo { get;}
    
    public Lambertian(Vector3 albedo)
    {
        Albedo = albedo;
    }

    public ScatterRecord Scatter(Ray.Ray incomingRay, HitRecord hitRecord)
    {
        var scatterDirection = hitRecord.Normal + Vector3.RandomUnitVector();

        if (scatterDirection.IsNearZero()) scatterDirection = hitRecord.Normal;

        return new ScatterRecord
        {
            IsScattered = true,
            Attenuation = Albedo,
            ScatteredRay = new Ray.Ray(hitRecord.Point, scatterDirection)
        };
    }
}