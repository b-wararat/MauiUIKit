using CommunityToolkit.Maui.Views;
using MauiUIKit.Helpers;
using MauiUIKit.Services;


namespace MauiUIKit.Views;

public partial class SignaturePopup : Popup
{
    public SignatureDrawable SignatureDrawable { get; } = new();
    public byte[] SignatureImage { get; private set; }
	private Action<byte[]> _onSignatureSaved;

    public SignaturePopup(Action<byte[]> onSignatureSaved)
    {
        InitializeComponent();
		_onSignatureSaved = onSignatureSaved;
        
        SignatureView.Drawable = SignatureDrawable;
        
        SignatureView.StartInteraction += OnStartInteraction;
        SignatureView.DragInteraction += OnDragInteraction;
        SignatureView.EndInteraction += OnEndInteraction;
    }

    void OnStartInteraction(object? sender, TouchEventArgs e)
    {
        var p = e.Touches.FirstOrDefault();
        SignatureDrawable.BeginStroke(p.X, p.Y);
        SignatureView.Invalidate();
    }

    void OnDragInteraction(object? sender, TouchEventArgs e)
    {
        var p = e.Touches.FirstOrDefault();
        SignatureDrawable.AddPoint(p.X, p.Y);
        SignatureView.Invalidate();
    }

    void OnEndInteraction(object? sender, TouchEventArgs e)
    {
        SignatureDrawable.EndStroke();
        SignatureView.Invalidate();
    }

    void OnClearClicked(object? sender, EventArgs e)
    {
        SignatureDrawable.Clear();
        SignatureView.Invalidate();
    }

    async void OnConfirmClicked(object? sender, EventArgs e)
    {
        if (!SignatureDrawable.HasInk)
        {
            await PopupService.ShowWarningAsync("กรุณาเซ็นลายเซ็นก่อน");
            return;
        }

        var captured = await SignatureView.CaptureAsync();
        if (captured is null)
        {
            await PopupService.ShowErrorAsync("ไม่สามารถจับภาพลายเซ็นได้ กรุณาลองใหม่อีกครั้ง");
            return;
        }

        using var stream = await captured.OpenReadAsync();
        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms);
        SignatureImage = ms.ToArray();

		_onSignatureSaved?.Invoke(SignatureImage);

        await CloseAsync();
    }

    void OnCancelClicked(object? sender, EventArgs e)
    {
        CloseAsync();
    }
}