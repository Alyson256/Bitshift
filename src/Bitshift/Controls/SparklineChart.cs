using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Media;

namespace Bitshift.Controls
{
    /// <summary>
    /// Lightweight hardware-accelerated WPF sparkline chart rendered directly via <see cref="StreamGeometry"/>.
    /// </summary>
    public sealed class SparklineChart : FrameworkElement
    {
        public static readonly DependencyProperty ValuesProperty = DependencyProperty.Register(
            nameof(Values),
            typeof(IEnumerable<double>),
            typeof(SparklineChart),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnValuesChanged));

        public static readonly DependencyProperty StrokeBrushProperty = DependencyProperty.Register(
            nameof(StrokeBrush),
            typeof(Brush),
            typeof(SparklineChart),
            new FrameworkPropertyMetadata(Brushes.DodgerBlue, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty FillBrushProperty = DependencyProperty.Register(
            nameof(FillBrush),
            typeof(Brush),
            typeof(SparklineChart),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty StrokeThicknessProperty = DependencyProperty.Register(
            nameof(StrokeThickness),
            typeof(double),
            typeof(SparklineChart),
            new FrameworkPropertyMetadata(1.8, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty MinValueProperty = DependencyProperty.Register(
            nameof(MinValue),
            typeof(double),
            typeof(SparklineChart),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty MaxValueProperty = DependencyProperty.Register(
            nameof(MaxValue),
            typeof(double),
            typeof(SparklineChart),
            new FrameworkPropertyMetadata(100.0, FrameworkPropertyMetadataOptions.AffectsRender));

        private INotifyCollectionChanged? _subscribedCollection;
        private readonly List<double> _pointBuffer = new(64);

        public IEnumerable<double>? Values
        {
            get => (IEnumerable<double>?)GetValue(ValuesProperty);
            set => SetValue(ValuesProperty, value);
        }

        public Brush StrokeBrush
        {
            get => (Brush)GetValue(StrokeBrushProperty);
            set => SetValue(StrokeBrushProperty, value);
        }

        public Brush? FillBrush
        {
            get => (Brush?)GetValue(FillBrushProperty);
            set => SetValue(FillBrushProperty, value);
        }

        public double StrokeThickness
        {
            get => (double)GetValue(StrokeThicknessProperty);
            set => SetValue(StrokeThicknessProperty, value);
        }

        public double MinValue
        {
            get => (double)GetValue(MinValueProperty);
            set => SetValue(MinValueProperty, value);
        }

        public double MaxValue
        {
            get => (double)GetValue(MaxValueProperty);
            set => SetValue(MaxValueProperty, value);
        }

        public SparklineChart()
        {
            ClipToBounds = true;
            IsHitTestVisible = false;
            Unloaded += OnUnloaded;
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            SubscribeCollection(Values);
            InvalidateVisual();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            UnsubscribeCollection();
        }

        private static void OnValuesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var chart = (SparklineChart)d;
            chart.SubscribeCollection(e.NewValue as IEnumerable<double>);
            chart.InvalidateVisual();
        }

        private void SubscribeCollection(IEnumerable<double>? source)
        {
            UnsubscribeCollection();
            if (source is INotifyCollectionChanged notify)
            {
                _subscribedCollection = notify;
                _subscribedCollection.CollectionChanged += OnCollectionChanged;
            }
        }

        private void UnsubscribeCollection()
        {
            if (_subscribedCollection != null)
            {
                _subscribedCollection.CollectionChanged -= OnCollectionChanged;
                _subscribedCollection = null;
            }
        }

        private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            base.OnRender(drawingContext);

            double width = ActualWidth;
            double height = ActualHeight;
            if (width <= 1 || height <= 1) return;

            _pointBuffer.Clear();
            if (Values != null)
            {
                foreach (double val in Values)
                {
                    _pointBuffer.Add(double.IsNaN(val) || double.IsInfinity(val) ? 0.0 : val);
                }
            }

            if (_pointBuffer.Count == 0) return;

            double min = MinValue;
            double range = Math.Max(0.0001, MaxValue - min);
            double paddingTop = StrokeThickness;
            double drawableHeight = Math.Max(1.0, height - paddingTop - 1.0);

            double MapY(double value)
            {
                double normalized = Math.Clamp((value - min) / range, 0.0, 1.0);
                return paddingTop + drawableHeight * (1.0 - normalized);
            }

            int count = _pointBuffer.Count;
            double stepX = count > 1 ? width / (count - 1) : width;

            // Build stroke geometry
            var strokeGeo = new StreamGeometry();
            using (var ctx = strokeGeo.Open())
            {
                double firstY = MapY(_pointBuffer[0]);
                ctx.BeginFigure(new Point(0, firstY), false, false);

                if (count == 1)
                {
                    ctx.LineTo(new Point(width, firstY), true, true);
                }
                else
                {
                    for (int i = 1; i < count; i++)
                    {
                        ctx.LineTo(new Point(i * stepX, MapY(_pointBuffer[i])), true, true);
                    }
                }
            }
            strokeGeo.Freeze();

            // Build area fill geometry
            if (FillBrush != null)
            {
                var fillGeo = new StreamGeometry();
                using (var ctx = fillGeo.Open())
                {
                    double firstY = MapY(_pointBuffer[0]);
                    ctx.BeginFigure(new Point(0, height), true, true);
                    ctx.LineTo(new Point(0, firstY), false, false);

                    if (count == 1)
                    {
                        ctx.LineTo(new Point(width, firstY), false, false);
                    }
                    else
                    {
                        for (int i = 1; i < count; i++)
                        {
                            ctx.LineTo(new Point(i * stepX, MapY(_pointBuffer[i])), false, false);
                        }
                    }

                    ctx.LineTo(new Point(width, height), false, false);
                }
                fillGeo.Freeze();
                drawingContext.DrawGeometry(FillBrush, null, fillGeo);
            }

            var pen = new Pen(StrokeBrush, StrokeThickness)
            {
                StartLineCap = PenLineCap.Round,
                EndLineCap = PenLineCap.Round,
                LineJoin = PenLineJoin.Round
            };
            pen.Freeze();

            drawingContext.DrawGeometry(null, pen, strokeGeo);
        }
    }
}
