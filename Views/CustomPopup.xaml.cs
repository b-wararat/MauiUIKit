

using CommunityToolkit.Maui.Views;
using MauiUIKit.Models;

namespace MauiUIKit.Views;

public partial class CustomPopup : Popup
{
    public enum PopupType
    {
        Info,
        Success,
        Confirmation,
        Warning,
        Error
    }

    private static readonly Dictionary<PopupType, PopupConfig> Configurations = new()
    {
        [PopupType.Info] = new PopupConfig
        {
            Title = "ข้อมูล",
            IconBackgroundColor = "#5B8DB8",
            Icon = "i",
            IconColor = "#FFFFFF",
            PrimaryButtonTextColor = "#000000",
            PrimaryButtonBackgroundColor = "#E5E5E5"
        },
        [PopupType.Success] = new PopupConfig
        {
            Title = "สำเร็จ",
            IconBackgroundColor = "#7C9473",
            Icon = "✓",
            IconColor = "#FFFFFF",
            PrimaryButtonTextColor = "#000000",
            PrimaryButtonBackgroundColor = "#E5E5E5"
        },
        [PopupType.Confirmation] = new PopupConfig
        {
            Title = "ยืนยันทำรายการ",
            IconBackgroundColor = "#5B8DB8",
            Icon = "?",
            IconColor = "#FFFFFF",
            PrimaryButtonTextColor = "#FFFFFF",
            PrimaryButtonBackgroundColor = "#7C9473"
        },
        [PopupType.Warning] = new PopupConfig
        {
            Title = "แจ้งเตือน",
            IconBackgroundColor = "#D4A855",
            Icon = "!",
            IconColor = "#FFFFFF",
            PrimaryButtonTextColor = "#000000",
            PrimaryButtonBackgroundColor = "#E5E5E5"
        },
        [PopupType.Error] = new PopupConfig
        {
            Title = "ข้อผิดพลาด",
            IconBackgroundColor = "#B85C5C",
            Icon = "✕",
            IconColor = "#FFFFFF",
            PrimaryButtonTextColor = "#FFFFFF",
            PrimaryButtonBackgroundColor = "#E5E5E5"
        }
    };

    public bool? Result { get; private set; }

    public CustomPopup(
        PopupType type, 
        string message,
        string primaryButtonText = "ตกลง",
        string secondaryButtonText = null)
    {
        InitializeComponent();
        ConfigurePopup(type, message, primaryButtonText, secondaryButtonText);
    }

    private void ConfigurePopup(
        PopupType type, 
        string message, 
        string primaryButtonText, 
        string secondaryButtonText)
    {
        var config = Configurations[type];

        // Set message and buttons
        MessageLabel.Text = message ?? string.Empty;
        PrimaryButton.Text = primaryButtonText;

        // Apply configuration
        TitleLabel.Text = config.Title;
        IconBorder.BackgroundColor = Color.FromArgb(config.IconBackgroundColor);
        IconLabel.Text = config.Icon;
        IconLabel.TextColor = Color.FromArgb(config.IconColor);
        PrimaryButton.TextColor = Color.FromArgb(config.PrimaryButtonTextColor);
        PrimaryButton.BackgroundColor = Color.FromArgb(config.PrimaryButtonBackgroundColor);

        // Configure secondary button if needed
        if (!string.IsNullOrEmpty(secondaryButtonText))
        {
            SecondaryButton.Text = secondaryButtonText;
            SecondaryButton.IsVisible = true;
        }
        else
        {
            SecondaryButton.IsVisible = false;
        }
    }

    private async void OnPrimaryButtonClicked(object sender, EventArgs e)
    {
        Result = true;
        await CloseAsync();
    }

    private async void OnSecondaryButtonClicked(object sender, EventArgs e)
    {
        Result = false;
        await CloseAsync();
    }

}