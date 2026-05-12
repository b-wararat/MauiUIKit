using System;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using MauiUIKit.Views;

namespace MauiUIKit.Services;

public static class PopupService 
{
    public static async Task ShowInfoAsync(string message, string details = null, string buttonText = "ตกลง")
    {
        var fullMessage = string.IsNullOrEmpty(details) ? message : $"{message}\n\n{details}";
        var popup = new CustomPopup(
            CustomPopup.PopupType.Info,
            fullMessage,
            buttonText
        );

        await ShowPopupAsync(popup);
    }  
    public static async Task ShowSuccessAsync(string message, string details = null, string buttonText = "ตกลง")
    {
        var fullMessage = string.IsNullOrEmpty(details) ? message : $"{message}\n\n{details}";
        var popup = new CustomPopup(
            CustomPopup.PopupType.Success,
            fullMessage,
            buttonText
        );

        await ShowPopupAsync(popup);
    }

    public static async Task ShowWarningAsync(string message, string details = null, string buttonText = "ตกลง")
    {
        var fullMessage = string.IsNullOrEmpty(details) ? message : $"{message}\n\n{details}";
        var popup = new CustomPopup(
            CustomPopup.PopupType.Warning,
            fullMessage,
            buttonText
        );

        await ShowPopupAsync(popup);
    }

    public static async Task ShowErrorAsync(string message, string details = null, string buttonText = "ตกลง")
    {
        var fullMessage = string.IsNullOrEmpty(details) ? message : $"{message}\n\n{details}";
        var popup = new CustomPopup(
            CustomPopup.PopupType.Error,
            fullMessage,
            buttonText
        );

        await ShowPopupAsync(popup);
    }

    public static async Task<bool> ShowConfirmationAsync(
        string message, 
        string confirmText = "ตกลง", 
        string cancelText = "ยกเลิก")
    {
        var popup = new CustomPopup(
            CustomPopup.PopupType.Confirmation,
            message,
            confirmText,
            cancelText
        );

        await ShowPopupAsync(popup);
        
        return popup.Result == true;
    }

    private static async Task ShowPopupAsync(Popup popup)
    {
        try
        {
            // ใช้ MainThread เพื่อป้องกันปัญหา thread
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                var page = GetCurrentPage();
                if (page != null)
                {
                    await page.ShowPopupAsync(popup);
                }
            });
        }
        catch (Exception ex)
        {
            // Log error if needed
            System.Diagnostics.Debug.WriteLine($"PopupService Error: {ex.Message}");
        }
    }

    private static Page GetCurrentPage()
    {
        var mainPage = Application.Current?.MainPage;
        if (mainPage == null) return null;

        return mainPage switch
        {
            NavigationPage navigationPage => navigationPage.CurrentPage,
            TabbedPage tabbedPage => tabbedPage.CurrentPage,
            FlyoutPage flyoutPage => GetPageFromFlyout(flyoutPage),
            Shell shell => GetPageFromShell(shell),
            _ => mainPage
        };
    }

    private static Page GetPageFromFlyout(FlyoutPage flyoutPage)
    {
        var detail = flyoutPage.Detail;
        return detail is NavigationPage detailNav ? detailNav.CurrentPage : detail;
    }

    private static Page GetPageFromShell(Shell shell)
    {
        // Get current shell content
        var currentPage = shell.CurrentPage;
        
        if (currentPage is NavigationPage navPage)
        {
            return navPage.CurrentPage;
        }
        
        return currentPage;
    }
}