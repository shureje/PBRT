using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Pbrt.Integrator;
using System.Windows.Controls;
using Pbrt.Shape;
using Pbrt.Vector;

namespace Pbrt.UI
{
    public partial class MainWindow : Window
    {
        private WriteableBitmap? _renderBitmap;
        private CancellationTokenSource? _cancellationTokenSource;

        public MainWindow()
        {
            InitializeComponent();
            SetDarkTheme();
            FovSlider.ValueChanged += (s, e) => FovText.Text = $"{(int)FovSlider.Value}°";
        }
        
        private void SetDarkTheme()
        {
            var resources = Application.Current.Resources;
    
            resources["BackgroundBrush"] = new SolidColorBrush(Color.FromRgb(0x18, 0x18, 0x18));
            resources["PanelBrush"] = new SolidColorBrush(Color.FromRgb(0x25, 0x25, 0x25));
            resources["AccentBrush"] = new SolidColorBrush(Color.FromRgb(0x00, 0x7A, 0xFF));
            resources["TextBrush"] = new SolidColorBrush(Color.FromRgb(0xE0, 0xE0, 0xE0));
            resources["BorderBrush"] = new SolidColorBrush(Color.FromRgb(0x40, 0x40, 0x40));
            resources["StatusBrush"] = new SolidColorBrush(Color.FromRgb(0x1A, 0x1A, 0x1A));
            resources["ButtonHoverBrush"] = new SolidColorBrush(Color.FromRgb(0x00, 0x66, 0xCC));
            resources["InputBrush"] = new SolidColorBrush(Color.FromRgb(0x30, 0x30, 0x30));
        }




        private async void RenderButton_Click(object sender, RoutedEventArgs e)
        {
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
                return;
            }
            
            await RenderSceneAsync();
        }
        
        private int GetDepth()
        {
            return DepthComboBox.SelectedIndex switch
            {
                0 => 3,
                1 => 6,
                2 => 9,
                3 => 12,
                _ => 6
            };
        }
        
        private void IntegratorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SamplesPanel != null)
                SamplesPanel.Visibility = IntegratorComboBox.SelectedIndex == 1 ? Visibility.Visible : Visibility.Collapsed;
        }

        private int GetSamples()
        {
            return SamplesComboBox.SelectedIndex switch
            {
                0 => 1,
                1 => 8,
                2 => 16,
                3 => 32,
                4 => 64,
                5 => 128,
                6 => 256,
                7 => 512,
                8 => 1024,
                9 => 2048,
                _ => 1
            };
        }

        private IIntegrator GetIntegrator()
        {
            return IntegratorComboBox.SelectedIndex switch
            {
                0 => new MonteCarloIntegrator(GetSamples()),
                _ => new MonteCarloIntegrator(GetSamples()),
            };
        }
        
        private Scene.Scene CreateScene()
        {
            var scene = new Scene.Scene();
    
            var redMaterial = new Material.Lambertian(new Vector3(0.7, 0.3, 0.3));
            var groundMaterial = new Material.Lambertian(new Vector3(0.5, 0.5, 0.5));
            var blueMaterial = new Material.Lambertian(new Vector3(0.3, 0.3, 0.7));
    
            switch (SceneComboBox.SelectedIndex)
            {
                case 0: // Одна сфера
                    scene.Add(new Sphere(new Vector3(0, 0, -2), 0.5, redMaterial));
                    scene.Add(new Sphere(new Vector3(0, -100.5, -1), 100, groundMaterial));
                    break;
            
                case 1: // Две сферы
                    scene.Add(new Sphere(new Vector3(-0.6, 0, -2), 0.5, redMaterial));
                    scene.Add(new Sphere(new Vector3(0.6, 0, -2), 0.5, blueMaterial));
                    scene.Add(new Sphere(new Vector3(0, -100.5, -1), 100, groundMaterial));
                    break;
            
                case 2: // Три сферы
                    scene.Add(new Sphere(new Vector3(-1, 0, -2), 0.5, redMaterial));
                    scene.Add(new Sphere(new Vector3(0, 0, -2), 0.5, groundMaterial));
                    scene.Add(new Sphere(new Vector3(1, 0, -2), 0.5, blueMaterial));
                    scene.Add(new Sphere(new Vector3(0, -100.5, -1), 100, groundMaterial));
                    break;
            }
    
            return scene;
        }
        
        private string FormatTime(long milliseconds)
        {
            if (milliseconds < 1000)
                return $"{milliseconds} мс";
    
            if (milliseconds < 60000)
                return $"{milliseconds / 1000.0:F1} сек";
    
            if (milliseconds < 3600000)
                return $"{milliseconds / 60000.0:F1} мин";
    
            return $"{milliseconds / 3600000.0:F1} ч";
        }



        private async Task RenderSceneAsync()
        {
            _cancellationTokenSource = new CancellationTokenSource();
            RenderButton.Content = "⏹ Стоп";
            
            TopProgressBar.Visibility = Visibility.Visible;
            TopProgressBar.IsIndeterminate = false;
            TopProgressBar.Value = 0;
            PlaceholderText.Visibility = Visibility.Collapsed;
            
            //Очистить старые значения 
            RenderTimeText.Text = "Время: -";
            ResolutionText.Text = "Разрешение: -";
            
            var stopwatch = Stopwatch.StartNew();

            try
            {
                var (width, height) = GetResolution();
                var fov = FovSlider.Value;
                ResolutionText.Text = $"Разрешение: {width}×{height}";

                var scene = CreateScene();
                
                var camera = new Camera.Camera(
                    new Vector3(0, 0, 0),
                    new Vector3(0, 0, -1),
                    new Vector3(0, 1, 0),
                    fov,
                    (double)width / height
                );

                var progress = new Progress<double>(value =>
                {
                    TopProgressBar.Value = value * 100;
                    StatusText.Text = $"Рендеринг: {value:P1}";
                });
                
                var imageProgress = new Progress<Vector3[,]>(img =>
                {
                    DisplayImage(img, width, height);
                });
                
                var depth = GetDepth();
                var integrator = GetIntegrator();
                var image = await Task.Run(() => integrator.Render(scene, camera, width, height, depth, 
                    progress, imageProgress, _cancellationTokenSource.Token));

                DisplayImage(image, width, height);
                
                stopwatch.Stop();
                StatusText.Text = "Рендер завершен";
                RenderTimeText.Text = $"Время: {FormatTime(stopwatch.ElapsedMilliseconds)}";
            }
            catch (OperationCanceledException)
            {
                StatusText.Text = "Рендер отменен";
            }
            finally
            {
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
                RenderButton.Content = "▶ Рендер";
                TopProgressBar.Visibility = Visibility.Collapsed;
                TopProgressBar.Value = 0;
            }
        }


        private (int width, int height) GetResolution()
        {
            return ResolutionComboBox.SelectedIndex switch
            {
                0 => (200, 112),
                1 => (400, 225),
                2 => (800, 450),
                3 => (1920, 1080),
                _ => (400, 225)
            };
        }

        private void DisplayImage(Vector3[,] image, int width, int height)
        {
            if (_renderBitmap == null || _renderBitmap.PixelWidth != width || _renderBitmap.PixelHeight != height)
            {
                _renderBitmap = new WriteableBitmap(width, height, 96, 96, PixelFormats.Rgb24, null);
                RenderImage.Source = _renderBitmap;
            }
            
            var pixels = new byte[width * height * 3];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    var color = image[height - 1 - y, x];
                    int index = (y * width + x) * 3;

                    pixels[index] = (byte)(255 * Math.Sqrt(Math.Clamp(color.X, 0, 1)));
                    pixels[index + 1] = (byte)(255 * Math.Sqrt(Math.Clamp(color.Y, 0, 1)));
                    pixels[index + 2] = (byte)(255 * Math.Sqrt(Math.Clamp(color.Z, 0, 1)));
                }
            }

            _renderBitmap.WritePixels(new Int32Rect(0, 0, width, height), pixels, width * 3, 0);
        }
    }
}
