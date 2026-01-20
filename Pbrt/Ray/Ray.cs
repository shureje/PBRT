using Pbrt.Vector;

namespace Pbrt.Ray;

public class Ray
{
    public Vector3 Origin { get; } //Начало луча
    public Vector3 Direction { get; } //Направление луча
    
    public Ray(Vector3 origin, Vector3 direction)
    {
        Origin = origin;
        Direction = direction.Normalize();// Всегда нормализуем направление
    }
    
    /// Получить точку на луче на расстоянии t от начала
    public Vector3 At(double t) => Origin + t * Direction;
}