using Pbrt.Vector;

namespace Pbrt.Integrator;

public class MonteCarloIntegrator : IIntegrator
{
    private readonly int _samples;
    private readonly Random _random = new();

    public MonteCarloIntegrator(int samples)
    {
        _samples = samples;
    }

    /// Вычислить цвет для луча (Монте-Карло версия)
    private Vector3 RayColor(Ray.Ray ray, Scene.Scene scene, int depth)
    {
        // Ограничиваем глубину рекурсии
        if (depth <= 0)
            return Vector3.Zero;

        // Проверяем пересечение с объектами сцены
        if (scene.Hit(ray, 0.001, double.MaxValue, out var hitRecord))
        {
            // Используем материал для рассеивания
            var scatterRecord = hitRecord.Material.Scatter(ray, hitRecord);
            
            if (scatterRecord.IsScattered)
            {
                // Рекурсивно вычисляем цвет отраженного луча
                return scatterRecord.Attenuation * RayColor(scatterRecord.ScatteredRay, scene, depth - 1);
            }
            else
            {
                // Материал поглощает весь свет
                return Vector3.Zero;
            }
        }

        // Фон - градиент от белого к голубому
        Vector3 unitDirection = ray.Direction.Normalize();
        double t = 0.5 * (unitDirection.Y + 1.0);
        return (1.0 - t) * Vector3.One + t * new Vector3(0.5, 0.7, 1.0);
    }
    
    public Vector3[,] Render(Scene.Scene scene, Camera.Camera camera, int width, int height, int depth, 
        IProgress<double>? progress, 
        IProgress<Vector3[,]>? imageProgress, 
        CancellationToken cancellationToken)
    {
        var image = PreviewIntegrator.Render(scene, camera, width, height);
        imageProgress?.Report(image);

        
        long totalWork = (long)width * height * _samples;
        long processedWork = 0;

        for (int s = 0; s < _samples; s++)
        {
            for (int j = height - 1; j >= 0; j--)
            {
                cancellationToken.ThrowIfCancellationRequested();
                
                for (int i = 0; i < width; i++)
                {
                    double u = (i + _random.NextDouble()) / (width - 1);
                    double v = (j + _random.NextDouble()) / (height - 1);
            
                    var ray = camera.GetRay(u, v);
                    var color = RayColor(ray, scene, depth);
                
                    // Инкрементальное усреднение: новое_среднее = (старое_среднее * n + новое_значение) / (n + 1)
                    image[j, i] = (image[j, i] * s + color) / (s + 1);
                    processedWork++;
                }

                if (j % 256 == 0)
                {
                    progress?.Report((double)processedWork / totalWork);
                    imageProgress?.Report(image);
                }
                   
            }
            
        }

        return image;
    }
}
