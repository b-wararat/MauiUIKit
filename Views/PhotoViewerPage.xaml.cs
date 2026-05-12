namespace MauiUIKit.Views;

public partial class PhotoViewerPage : ContentPage
{
    private List<ImageSource> _imageSources;

    private double _currentScale = 1;
    private bool _isPanEnabled = true;
    private double _panX;
    private double _panY;
    private double _startScale = 1;
    private Image _currentImage;

    private double _swipeStartX = 0;
    private bool _isSwipeNavigation = false;
    private const double SwipeThreshold = 80;

    public PhotoViewerPage(string filePath)
        : this(new List<string> { filePath }, 0) { }

    public PhotoViewerPage(List<string> filePaths, int startIndex = 0)
    {
        InitializeComponent();

        _imageSources = filePaths
            .Select(p => (ImageSource)ImageSource.FromFile(p))
            .ToList();

        ImageCarousel.ItemsSource = _imageSources;
        ImageCarousel.CurrentItemChanged += OnCarouselItemChanged;

#if IOS
        ImageCarousel.IsSwipeEnabled = true;
#endif

        if (startIndex >= 0 && startIndex < _imageSources.Count)
        {
            Dispatcher.Dispatch(() =>
            {
                ImageCarousel.ScrollTo(startIndex, position: ScrollToPosition.Center, animate: false);
            });
        }
    }

    // ===== Helpers =====

    private Image GetImageFromSender(object sender)
    {
        if (sender is Image img) return img;
        if (sender is View view) return view.GetVisualTreeDescendants().OfType<Image>().FirstOrDefault();
        return null;
    }

    private int GetCurrentImageIndex()
    {
        var current = ImageCarousel.CurrentItem as ImageSource;
        return current == null ? -1 : _imageSources.IndexOf(current);
    }

    private void ResetImageState(Image image)
    {
        if (image == null) return;
        image.Scale = 1;
        image.TranslationX = 0;
        image.TranslationY = 0;
        image.AnchorX = 0.5;
        image.AnchorY = 0.5;
        _currentScale = 1;
        _panX = 0;
        _panY = 0;
        _isPanEnabled = true;
        ImageCarousel.IsSwipeEnabled = true;
    }

    // ===== Translation / Scale helpers =====

    private async Task ClampTranslationAsync(Image image, double transX, double transY, bool animate = false)
    {
        image.AnchorX = 0;
        image.AnchorY = 0;

        double contentWidth = image.Width * _currentScale;
        double contentHeight = image.Height * _currentScale;
        double containerWidth = ((View)image.Parent).Width;
        double containerHeight = ((View)image.Parent).Height;

        if (contentWidth <= containerWidth)
            transX = -(contentWidth - image.Width) / 2;
        else
        {
            double minBoundX = ((containerWidth - image.Width) / 2) + contentWidth - containerWidth;
            double maxBoundX = (containerWidth - image.Width) / 2;
            transX = Math.Clamp(transX, -minBoundX, -maxBoundX);
        }

        if (contentHeight <= containerHeight)
            transY = -(contentHeight - image.Height) / 2;
        else
        {
            double minBoundY = ((containerHeight - image.Height) / 2) + contentHeight - containerHeight;
            double maxBoundY = (containerHeight - image.Height) / 2;
            transY = Math.Clamp(transY, -minBoundY, -maxBoundY);
        }

        if (animate)
        {
            await image.TranslateTo(transX, transY, 250, Easing.Linear);
            _panX = image.TranslationX;
            _panY = image.TranslationY;
        }
        else
        {
            image.TranslationX = transX;
            image.TranslationY = transY;
        }
    }

    private async Task ClampTranslationFromScaleOriginAsync(Image image, double originX, double originY, bool animate = false)
    {
        double containerWidth = ((View)image.Parent).Width;
        double containerHeight = ((View)image.Parent).Height;

        double renderedX = image.X + _panX;
        double deltaX = renderedX / containerWidth;
        double deltaWidth = containerWidth / (image.Width * _startScale);
        originX = (originX - deltaX) * deltaWidth;

        double renderedY = image.Y + _panY;
        double deltaY = renderedY / containerHeight;
        double deltaHeight = containerHeight / (image.Height * _startScale);
        originY = (originY - deltaY) * deltaHeight;

        double targetX = _panX - (originX * image.Width * (_currentScale - _startScale));
        double targetY = _panY - (originY * image.Height * (_currentScale - _startScale));

        if (_currentScale > 1)
        {
            targetX = Math.Clamp(targetX, -image.Width * (_currentScale - 1), 0);
            targetY = Math.Clamp(targetY, -image.Height * (_currentScale - 1), 0);
        }
        else
        {
            targetX = (containerWidth - (image.Width * _currentScale)) / 2;
            targetY = image.Height * (1 - _currentScale) / 2;
        }

        await ClampTranslationAsync(image, targetX, targetY, animate);
    }

    // ===== Gestures =====

    private async void OnDoubleTapped(object sender, TappedEventArgs e)
    {
        var image = GetImageFromSender(sender);
        if (image == null) return;

        _currentImage = image;
        _startScale = image.Scale;
        _currentScale = _startScale;
        _panX = image.TranslationX;
        _panY = image.TranslationY;

        _currentScale = _currentScale < 2 ? 2 : 1;

        var point = e.GetPosition(image);
        var translateTask = Task.CompletedTask;

        if (point is not null)
        {
            double containerWidth = ((View)image.Parent).Width;
            double containerHeight = ((View)image.Parent).Height;
            translateTask = ClampTranslationFromScaleOriginAsync(
                image,
                point.Value.X / containerWidth,
                point.Value.Y / containerHeight,
                true
            );
        }

        await Task.WhenAll(translateTask, image.ScaleTo(_currentScale, 250, Easing.CubicOut));

        _panX = image.TranslationX;
        _panY = image.TranslationY;
        ImageCarousel.IsSwipeEnabled = _currentScale <= 1;
    }

    private async void OnPanUpdated(object sender, PanUpdatedEventArgs e)
    {
        if (!_isPanEnabled) return;

        var image = GetImageFromSender(sender);
        if (image == null) return;

        if (image.Scale <= 1.05)
        {
#if IOS
            await HandleSwipeNavigation(e);
            return;
#else
            return;
#endif
        }

        switch (e.StatusType)
        {
            case GestureStatus.Started:
                _currentImage = image;
                _panX = image.TranslationX;
                _panY = image.TranslationY;
                image.AnchorX = 0;
                image.AnchorY = 0;
                break;
            case GestureStatus.Running:
                await ClampTranslationAsync(image, _panX + e.TotalX, _panY + e.TotalY);
                break;
            case GestureStatus.Completed:
                _panX = image.TranslationX;
                _panY = image.TranslationY;
                break;
            case GestureStatus.Canceled:
                image.TranslationX = _panX;
                image.TranslationY = _panY;
                break;
        }
    }

    private async Task HandleSwipeNavigation(PanUpdatedEventArgs e)
    {
        switch (e.StatusType)
        {
            case GestureStatus.Started:
                _swipeStartX = 0;
                _isSwipeNavigation = false;
                break;
            case GestureStatus.Running:
                if (Math.Abs(e.TotalX) > Math.Abs(e.TotalY * 1.5))
                    _isSwipeNavigation = true;
                break;
            case GestureStatus.Completed:
                if (_isSwipeNavigation && Math.Abs(e.TotalX) > SwipeThreshold)
                {
                    var currentIndex = GetCurrentImageIndex();
                    if (currentIndex >= 0)
                    {
                        if (e.TotalX > SwipeThreshold && currentIndex > 0)
                            Dispatcher.Dispatch(() => ImageCarousel.ScrollTo(currentIndex - 1, position: ScrollToPosition.Center, animate: true));
                        else if (e.TotalX < -SwipeThreshold && currentIndex < _imageSources.Count - 1)
                            Dispatcher.Dispatch(() => ImageCarousel.ScrollTo(currentIndex + 1, position: ScrollToPosition.Center, animate: true));
                    }
                }
                _isSwipeNavigation = false;
                break;
            case GestureStatus.Canceled:
                _isSwipeNavigation = false;
                break;
        }
    }

    private async void OnPinchUpdated(object sender, PinchGestureUpdatedEventArgs e)
    {
        var image = GetImageFromSender(sender);
        if (image == null) return;

        switch (e.Status)
        {
            case GestureStatus.Started:
                _currentImage = image;
                _isPanEnabled = false;
                _panX = image.TranslationX;
                _panY = image.TranslationY;
                _startScale = image.Scale;
                image.AnchorX = 0;
                image.AnchorY = 0;
                break;
            case GestureStatus.Running:
                _currentScale += (e.Scale - 1) * _startScale;
                _currentScale = Math.Clamp(_currentScale, 0.5, 10);
                await ClampTranslationFromScaleOriginAsync(image, e.ScaleOrigin.X, e.ScaleOrigin.Y);
                image.Scale = _currentScale;
                break;
            case GestureStatus.Completed:
                if (_currentScale < 1)
                {
                    await Task.WhenAll(
                        image.TranslateTo(0, 0, 250, Easing.CubicOut),
                        image.ScaleTo(1, 250, Easing.CubicOut)
                    );
                    _currentScale = 1;
                    _panX = 0;
                    _panY = 0;
                }
                else
                {
                    _panX = image.TranslationX;
                    _panY = image.TranslationY;
                }
                ImageCarousel.IsSwipeEnabled = _currentScale <= 1;
                _isPanEnabled = true;
                break;
            case GestureStatus.Canceled:
                image.TranslationX = _panX;
                image.TranslationY = _panY;
                image.Scale = _startScale;
                _currentScale = _startScale;
                _isPanEnabled = true;
                break;
        }
    }

    // ===== Carousel =====

    private void OnCarouselItemChanged(object sender, CurrentItemChangedEventArgs e)
    {
        if (_currentImage != null)
            ResetImageState(_currentImage);
        _currentImage = null;
        ImageCarousel.IsSwipeEnabled = true;
    }

    // ===== Close =====

    private async void OnCloseTapped(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}