

using CommunityToolkit.Maui.Extensions;
using MauiUIKit.Services;

namespace MauiUIKit.Views;

public partial class MainPage : ContentPage
{
	private bool _isPasswordVisible = false;
	private byte[] _signatureImage;

	public MainPage()
	{
		InitializeComponent();
	}
	
	private async void OnShowInfoPopupClicked(object sender, EventArgs e)
	{
		await PopupService.ShowInfoAsync("นี่คือข้อความข้อมูล", "รายละเอียดเพิ่มเติมเกี่ยวกับข้อมูลนี้");
	}
	private async void OnShowSuccessPopupClicked(object sender, EventArgs e)
	{
		await PopupService.ShowSuccessAsync("ดำเนินการสำเร็จ", "ทุกอย่างทำงานได้อย่างถูกต้อง");
	}
	private async void OnShowWarningPopupClicked(object sender, EventArgs e)
	{
		await PopupService.ShowWarningAsync("นี่คือคำเตือน", "โปรดระวังสิ่งนี้");
	}
	private async void OnShowErrorPopupClicked(object sender, EventArgs e)
	{
		await PopupService.ShowErrorAsync("เกิดข้อผิดพลาด", "มีบางอย่างผิดพลาดในการดำเนินการ");
	}
	private async void OnShowConfirmationPopupClicked(object sender, EventArgs e)
	{
		bool confirmed = await PopupService.ShowConfirmationAsync("คุณแน่ใจหรือไม่?");
	}

	private async void OnShowPageNoInternetClicked(object sender, EventArgs e)
	{
		await ErrorNavigationService.ShowNoInternetAsync();
	}

	private async void OnShowPageUnauthorizedClicked(object sender, EventArgs e)
	{
		await ErrorNavigationService.ShowUnauthorizedAsync();
	}

	private async void OnShowPageServerErrorClicked(object sender, EventArgs e)
	{
		await ErrorNavigationService.ShowServerErrorAsync();
	}

	private async void OnShowPageForceUpdateClicked(object sender, EventArgs e)
	{
		await ErrorNavigationService.ShowForceUpdateAsync();
	}

	private async void OnTogglePasswordVisibility(object sender, EventArgs e)
	{
		PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
		_isPasswordVisible = !_isPasswordVisible;
		var imageButton = sender as ImageButton;
		if (imageButton != null)
		{
			imageButton.Source = _isPasswordVisible ? "view.png" : "hide.png";
		}
	}

	private async void OnOpenSignatureClicked(object sender, EventArgs e)
    {
        // ✅ ส่ง callback function
        var popup = new SignaturePopup(signatureBytes =>
        {
            _signatureImage = signatureBytes;
            SignaturePreviewImage.Source = ImageSource.FromStream(() =>
                new MemoryStream(signatureBytes));
            SignaturePreviewFrame.IsVisible = true;
        });

        await Application.Current.MainPage.ShowPopupAsync(popup);
    }

	private async void OnOpenPhotoViewerClicked(object sender, EventArgs e)
	{
		var listImage = new List<string>
		{
			"dotnet_bot.png",
			"dotnet_bot.png",
			"dotnet_bot.png"
		};
		var photoViewer = new PhotoViewerPage(listImage);
		await Navigation.PushAsync(photoViewer);
	}

	private async void OnShowPageScanQRCodeClicked(object sender, EventArgs e)
	{
		var scanPage = new ScanPage();
		await Navigation.PushAsync(scanPage);
	}

	private void OnItem1Clicked(object sender, EventArgs e)
	{
		Item1Button.BackgroundColor = Color.FromArgb("#E8622A");
		Item1Button.TextColor = Colors.White;

		Item2Button.BackgroundColor = Colors.White;
		Item2Button.BorderColor = Color.FromArgb("#E0E0E0");
		Item2Button.TextColor = Colors.Black;
	}

	private void OnItem2Clicked(object sender, EventArgs e)
	{
		Item2Button.BackgroundColor = Color.FromArgb("#E8622A");
		Item2Button.TextColor = Colors.White;

		Item1Button.BackgroundColor = Colors.White;
		Item1Button.BorderColor = Color.FromArgb("#E0E0E0");
		Item1Button.TextColor = Colors.Black;
	}

}
