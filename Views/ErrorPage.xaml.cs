using MauiUIKit.Services;
using SkiaSharp.Extended.UI.Controls;

namespace MauiUIKit.Views;

public partial class ErrorPage : ContentPage
{
    public AppError Error { get; }
    private readonly ErrorConfig _config;

    public ErrorPage(AppError error)
    {
        InitializeComponent();
        Error = error;
        _config = ErrorNavigationService.GetConfig(error);
        ApplyConfig();
    }

    private void ApplyConfig()
    {
        TitleLabel.Text    = _config.Title;
        SubtitleLabel.Text = _config.Subtitle;
        ActionButton.Text  = _config.ButtonText;
        LottieView.Source = new SKFileLottieImageSource { File = _config.LottieFile };
    }

    private async void OnActionButtonClicked(object sender, EventArgs e)
    {
        ActionButton.IsEnabled = false;

        if (_config.CanRetry)
        {
            StatusLabel.Text = "กำลังตรวจสอบ...";

            if (Error == AppError.NoInternet && !ErrorNavigationService.HasInternet())
            {
                StatusLabel.Text = "ยังไม่มีการเชื่อมต่อ กรุณาลองใหม่อีกครั้ง";
                ActionButton.IsEnabled = true;
                return;
            }

            StatusLabel.Text = string.Empty;
            await ErrorNavigationService.CloseAsync(this);
        }
        else
        {
            await HandleNonRetryActionAsync();
        }

        ActionButton.IsEnabled = true;
    }

    private async Task HandleNonRetryActionAsync()
    {
        switch (Error)
        {
            case AppError.Unauthorized:
                await ErrorNavigationService.CloseAsync(this);
                break;

            case AppError.ForceUpdate:
                await ErrorNavigationService.CloseAsync(this);
                break;

            default:
                await ErrorNavigationService.CloseAsync(this);
                break;
        }
    }
}