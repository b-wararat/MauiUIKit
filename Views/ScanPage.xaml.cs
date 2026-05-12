
using MauiUIKit.Services;
using ZXing.Net.Maui;
using ZXing.Net.Maui.Controls;

namespace MauiUIKit.Views;

public partial class ScanPage : ContentPage
{
    private bool isScanned = false;
    private readonly string menu;
    private CancellationTokenSource? _scanLineCts;

    public ScanPage()
    {
        InitializeComponent();
        cameraView.IsDetecting = true;
    }

    protected override async void OnAppearing()
    {
        try
        {
            base.OnAppearing();
            isScanned = false;
            LoadingOverlay.IsVisible = false;

            var status = await Permissions.RequestAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
            {
                await PopupService.ShowWarningAsync("สิทธิ์ถูกปฏิเสธ", "ไม่สามารถเข้าถึงกล้องได้ กรุณาอนุญาตสิทธิ์กล้องในตั้งค่าแอป");
                return;
            }

            await RecreateCameraView();
        }
        catch (Exception ex)
        {
            await ExceptionHandlingService.HandleViewExceptionAsync(ex, "SP001", "OnAppearing", "ไม่สามารถเปิดหน้าสแกนได้");
        }
    }

    private async Task RecreateCameraView()
    {
        try
        {
            // ลบ camera view เดิม
            CameraContainer.Content = null;

            // รอนิดนึงให้ resource ถูก release
            await Task.Delay(100);

            // สร้าง camera view ใหม่
            var newCameraView = new CameraBarcodeReaderView
            {
                IsDetecting = true,
                IsEnabled = true,
                IsVisible = true,
                IsTorchOn = false,
                BackgroundColor = Colors.Black
            };

            newCameraView.BarcodesDetected += OnBarcodeDetected;

            // ใส่กลับเข้าไป
            CameraContainer.Content = newCameraView;

            // อัพเดท reference
            cameraView = newCameraView;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error recreating camera: {ex.Message}");
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _scanLineCts?.Cancel(); // ✅ หยุด animation

        if (cameraView != null)
        {
            cameraView.IsDetecting = false;
            cameraView.BarcodesDetected -= OnBarcodeDetected;
        }
    }

    private async void OnBarcodeDetected(object sender, BarcodeDetectionEventArgs e)
    {
        
        if (isScanned) return;
        isScanned = true;

        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            cameraView.IsDetecting = false;
            LoadingOverlay.IsVisible = true;

            try
            {
                var text = e.Results?.FirstOrDefault()?.Value;

                if (string.IsNullOrWhiteSpace(text))
                {
                    await PopupService.ShowErrorAsync("ไม่พบข้อมูลใน QR");
                    return;
                }
                //TODO: นำ text ไปใช้ตามที่ต้องการ เช่น ส่งกลับไปหน้าเดิม หรือเปิดหน้าใหม่
                await PopupService.ShowSuccessAsync("สแกนสำเร็จ", $"ข้อมูลที่ได้: {text}");
            }
            catch (Exception ex)
            {
                await ExceptionHandlingService.HandleViewExceptionAsync(ex, "SP002", "OnBarcodeDetected", "เกิดข้อผิดพลาดระหว่างการสแกน QR");
                Console.WriteLine(ex);
            }
            finally
            {
                LoadingOverlay.IsVisible = false;
            }
        });
    }

    private void ResetScanState()
    {
        LoadingOverlay.IsVisible = false;
        isScanned = false;
        cameraView.IsDetecting = true; // ✅ เปิดกล้องใหม่
    }

    private void OnRescanClicked(object sender, EventArgs e)
    {
        ResetScanState(); // ใช้ method เดียวกัน
    }


}