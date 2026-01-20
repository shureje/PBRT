using Pbrt.Vector;

namespace Pbrt.Integrator;

public class PreviewIntegrator
{
    private static readonly Vector3 Gray = new(0.12, 0.12, 0.12);
    
    public static Vector3 RayColor(Ray.Ray ray, Scene.Scene scene)
    {
        if (scene.Hit(ray, 0.001, double.MaxValue, out var hitRecord))
        {
            return hitRecord.Material.Scatter(ray, hitRecord).Attenuation;
        }
        return Gray;
    }
    
    public static Vector3[,] Render(Scene.Scene scene, Camera.Camera camera, int width, int height)
    {
        var image = new Vector3[height, width];
        
        for (int j = height - 1; j >= 0; j--)
        {
            for (int i = 0; i < width; i++)
            {
                double u = (double)i / (width - 1);
                double v = (double)j / (height - 1);
                var ray = camera.GetRay(u, v);
                image[j, i] = RayColor(ray, scene);
            }
        }
        
        return image;
    }
}