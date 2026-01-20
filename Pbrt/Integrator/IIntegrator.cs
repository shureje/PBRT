using Pbrt.Vector;

namespace Pbrt.Integrator;

public interface IIntegrator
{
    Vector3[,] Render(Scene.Scene scene, Camera.Camera camera, int width, int height, int depth, 
        IProgress<double>? progress, 
        IProgress<Vector3[,]>? imageProgress,
        CancellationToken cancellationToken);
}