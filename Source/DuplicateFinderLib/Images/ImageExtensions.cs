using ImageMagick;

namespace DuplicateFinderLib.Images;

internal static class ImageExtensions
{
    private static readonly Percentage ColourFuzz = new(5);

    private static readonly MagickColor White = new(255, 255, 255);

    private static readonly Vector[] Vectors = CreateVectors();

    private static Vector[] CreateVectors()
    {
        int[] increments = [-1, 0, 1];

        return (from dy in increments
                from dx in increments
                select dx == 0 && dy == 0 ? null : new Vector(dx, dy))
            .Where(v => v != null)
            .ToArray();
    }

    extension(MagickImage image)
    {
        public HashSet<(int x, int y)> GetWhiteRegions(IPixelCollection<byte>? imagePixels = null)
        {
            var pixels = imagePixels ?? image.GetPixels();
            var rightEdgeX = pixels.Max(p => p.X);
            var bottomEdgeY = pixels.Max(p => p.Y);
            var bottomRightCorner = new Point(rightEdgeX, bottomEdgeY);

            var whiteRegions = new HashSet<(int x, int y)>();
            for (var y = 0; y <= bottomRightCorner.Y; y++)
            {
                for (var x = 0; x <= bottomRightCorner.X; x++)
                {
                    if (whiteRegions.Contains((x, y)))
                    {
                        continue;
                    }

                    var whiteRegion = image.GetWhiteRegion((x, y), whiteRegions, bottomRightCorner, imagePixels);
                    if (whiteRegion != null)
                    {
                        whiteRegions.UnionWith(whiteRegion);
                    }
                }
            }

            return whiteRegions;
        }

        private HashSet<(int x, int y)>? GetWhiteRegion(
            (int x, int y) startAt,
            HashSet<(int x, int y)> knownWhiteRegions,
            Point bottomRightCorner,
            IPixelCollection<byte>? imagePixels = null)
        {
            var pixels = imagePixels ?? image.GetPixels();

            var startPoint = new Point(startAt.x, startAt.y);
            if (!startPoint.IsInImage(bottomRightCorner) || !IsWhite(startPoint))
            {
                return null;
            }

            var region = new Region(startPoint);
            var lastBoundary = new Boundary(startPoint);

            while (true)
            {
                var boundary = new Boundary();

                foreach (var boundaryPoint in lastBoundary.Points)
                {
                    var neighbours = Vectors
                        .Select(v => boundaryPoint.Add(v))
                        .Where(p => p.IsInImage(bottomRightCorner) &&
                                    !knownWhiteRegions.Contains((boundaryPoint.X, boundaryPoint.Y)) &&
                                    !boundary.Contains(p) && !region.Contains(p))
                        .ToList();

                    foreach (var neighbour in neighbours)
                    {
                        if (!IsWhite(neighbour))
                        {
                            continue;
                        }

                        boundary.Add(neighbour);
                        boundary.Add(neighbour.GetEdgeTypes(bottomRightCorner));
                    }
                }

                if (boundary.Points.Count == 0)
                {
                    break;
                }

                region.Add(boundary);
                lastBoundary = boundary;
            }

            if (!region.IsSignificant())
            {
                return null;
            }

            return region.Points
                .Select(p => (p.X, p.Y))
                .ToHashSet();

            bool IsWhite(Point point)
            {
                var pixel = pixels.GetPixel(point.X, point.Y);
                var color = pixel.ToColor();
                return color?.FuzzyEquals(White, ColourFuzz) == true;
            }
        }
    }


    private enum EdgeType
    {
        Top,
        Bottom,
        Left,
        Right
    }

    private record Point(int X, int Y)
    {
        public bool IsInImage(Point bottomRightCorner)
        {
            return X >= 0 && X <= bottomRightCorner.X && Y >= 0 && Y <= bottomRightCorner.Y;
        }

        public Point Add(Vector vector)
        {
            return new Point(X + vector.DeltaX, Y + vector.DeltaY);
        }

        public HashSet<EdgeType> GetEdgeTypes(Point bottomRightCorner)
        {
            var result = new HashSet<EdgeType>();

            if (X == 0)
            {
                result.Add(EdgeType.Left);
            }
            else if (X == bottomRightCorner.X)
            {
                result.Add(EdgeType.Right);
            }

            if (Y == 0)
            {
                result.Add(EdgeType.Top);
            }
            else if (Y == bottomRightCorner.Y)
            {
                result.Add(EdgeType.Bottom);
            }

            return result;
        }
    }

    private record Vector
    {
        public Vector(int dx, int dy)
        {
            DeltaX = dx switch
            {
                0 when dy == 0 => throw new ArgumentException("Vector cannot be zero."),
                0 or 1 or -1 => dx,
                _ => throw new ArgumentException("Invalid vector values.")
            };

            DeltaY = dy switch
            {
                0 or 1 or -1 => dy,
                _ => throw new ArgumentException("Invalid vector values.")
            };
        }

        public int DeltaX { get; }
        public int DeltaY { get; }
    }

    private record Boundary
    {
        private readonly HashSet<EdgeType> _edges = [];

        private readonly HashSet<Point> _points = [];

        public Boundary()
        {
        }

        public Boundary(Point startPoint)
        {
            Add(startPoint);
        }

        public IReadOnlyCollection<EdgeType> Edges => _edges;

        public IReadOnlyCollection<Point> Points => _points;

        public void Add(Point point)
        {
            _points.Add(point);
        }

        protected void Add(EdgeType edge)
        {
            _edges.Add(edge);
        }

        public bool Contains(Point point)
        {
            return Points.Contains(point);
        }

        public void Add(IReadOnlyCollection<EdgeType> edgeTypes)
        {
            foreach (var edgeType in edgeTypes)
            {
                Add(edgeType);
            }
        }
    }

    private record Region : Boundary
    {
        public Region(Point startPoint)
            : base(startPoint)
        {
        }

        public void Add(Boundary boundary)
        {
            foreach (var pixel in boundary.Points)
            {
                Add(pixel);
            }

            foreach (var edge in boundary.Edges)
            {
                Add(edge);
            }
        }

        public bool IsSignificant()
        {
            return Edges.Count switch
            {
                0 => false,
                1 => Points.Count > 9,
                _ => true
            };
        }
    }
}