
using MauiUIKit.Services;

namespace MauiUIKit;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        try
        {
            base.OnAppearing();
            var fullName = "Full Name";
            var empId = "Employee ID";
            var username = "Username";
            var dept = "Department";
            var company = "Company";
            var plant = "Plant";
            var edcId = "EDC ID";
            NameLabel.Text = fullName ?? "Guest";
            EmpCodeLabel.Text = empId;
            CompanyPlantLabel.Text = $"{company} | {plant}";
            EdcIdLabel.Text = edcId;
            VersionLabel.Text = $"V.{AppInfo.VersionString}";

        }
        catch (Exception ex)
        {
            await ExceptionHandlingService.HandleViewExceptionAsync(ex, "AS001", "AppShell.OnAppearing", "ไม่สามารถโหลดข้อมูลผู้ใช้ได้ กรุณาลองใหม่อีกครั้ง");
        }

    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {


    }


}
