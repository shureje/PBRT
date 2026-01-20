namespace Pbrt.Vector
{
    public struct Vector3
    {
        public double X, Y, Z;

        public Vector3(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        //Основные операции
        public static Vector3 operator +(Vector3 a, Vector3 b)
        {
            return new Vector3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }

        public static Vector3 operator -(Vector3 a, Vector3 b)
        {
            return new Vector3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }

        public static Vector3 operator *(Vector3 a, double b)
        {
            return new Vector3(a.X * b, a.Y * b, a.Z * b);
        }
        
        public static Vector3 operator *(Vector3 a, Vector3 b)
        {
            return new Vector3(a.X * b.X, a.Y * b.Y, a.Z * b.Z);
        }

        public static Vector3 operator *(double t, Vector3 b)
        {
            return new Vector3(t * b.X, t * b.Y, t * b.Z);
        }

        public static Vector3 operator /(Vector3 a, double b)
        {
            return new Vector3(a.X / b, a.Y / b, a.Z / b);
        }


        //Скалярное произведение
        public static double Dot(Vector3 a, Vector3 b)
        {
            return a.X * b.X + a.Y * b.Y + a.Z * b.Z;
        }

        //Векторное произведение
        public static Vector3 Cross(Vector3 a, Vector3 b)
        {
            return new Vector3(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);
        }

        //Длина вектора
        public double Length => Math.Sqrt(X * X + Y * Y + Z * Z);

        //Нормализация 
        public Vector3 Normalize() => this * (1 / Length);

        //Константы
        public static Vector3 Zero => new(0, 0, 0);
        public static Vector3 One => new(1, 1, 1);

        //Случайные векторы
        private static readonly Random _random = new Random();

        // Случайный единичный вектор на сфере
        public static Vector3 RandomUnitVector()
        {
            var a = _random.NextDouble() * 2 * Math.PI;
            var z = _random.NextDouble() * 2 - 1;
            var r = Math.Sqrt(1 - z * z);
            return new Vector3(r * Math.Cos(a), r * Math.Sin(a), z);
        }

        // Случайный вектор внутри единичной сферы
        public static Vector3 RandomInUnitSphere()
        {
            Vector3 p;
            do
            {
                p = 2.0 * new Vector3(_random.NextDouble(), _random.NextDouble(), _random.NextDouble()) - One;
            } while (p.Length >= 1.0);

            return p;
        }

        // Проверка на близость к нулю
        public bool IsNearZero()
        {
            const double epsilon = 1e-8;
            return Math.Abs(X) < epsilon && Math.Abs(Y) < epsilon && Math.Abs(Z) < epsilon;
        }
    }
}

