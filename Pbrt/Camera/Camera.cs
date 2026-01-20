using Pbrt.Vector;

namespace Pbrt.Camera;

public class Camera
{
    private readonly Vector3 _origin;
    private readonly Vector3 _lowerLeftCorner;
    private readonly Vector3 _horizontal;
    private readonly Vector3 _vertical;

    public Camera(
        Vector3 lookFrom, 
        Vector3 lookAt, 
        Vector3 up, 
        double fov, 
        double aspectRatio)
    {
        double theta = fov * Math.PI / 180;
        double halfHeight = Math.Tan(theta / 2);
        double halfWidth = aspectRatio * halfHeight;
        
        _origin = lookFrom;
        Vector3 w = (lookFrom - lookAt).Normalize(); // "Назад" от камеры
        Vector3 u = Vector3.Cross(w, up).Normalize(); // "Вправо" от камеры  
        Vector3 v = Vector3.Cross(u, w);  // "Вверх" от камеры

        _lowerLeftCorner = _origin - u * halfWidth - halfHeight * v - w; //Опорная точка от которой строится экран камеры
        _horizontal = 2 * halfWidth * u; // Вектор "полная ширина экрана"
        _vertical = 2 * halfHeight * v; // Вектор "полная высота экрана"
    }

    public Ray.Ray GetRay(double s, double t)
    {
        Vector3 direction = _lowerLeftCorner + s * _horizontal + t * _vertical - _origin;
        return new Ray.Ray(_origin, direction);
    }
}