using Pbrt.Shape;
using Pbrt.Vector;

namespace Pbrt.Material;
public class ScatterRecord
{
    public Vector3 Attenuation { get; set; }  // Цвет поглощения/отражения
    public Ray.Ray ScatteredRay { get; set; } // Отраженный луч
    public bool IsScattered { get; set; }     // Произошло ли рассеивание
}

public interface IMaterial
{
    ScatterRecord Scatter(Ray.Ray incomingRay, HitRecord hitRecord);
}