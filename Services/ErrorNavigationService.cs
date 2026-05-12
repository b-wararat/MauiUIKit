using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MauiUIKit.Views;

namespace MauiUIKit.Services
{
    public enum AppError
    {
        NoInternet,
        Unauthorized,   // 401
        Forbidden,      // 403
        NotFound,       // 404
        ServerError,    // 500/503
        Timeout,
        ForceUpdate
    }

    public record ErrorConfig(
        string Title,
        string Subtitle,
        string LottieFile,
        string ButtonText,
        bool CanRetry
    );

    public static class ErrorNavigationService
    {
        private static bool _isShowingErrorPage;

        // Full Page errors เท่านั้น
        private static readonly HashSet<AppError> FullPageErrors =
        [
            AppError.NoInternet,
        AppError.Unauthorized,
        AppError.ServerError,
        AppError.ForceUpdate
        ];

        public static bool IsFullPage(AppError error) => FullPageErrors.Contains(error);

        public static ErrorConfig GetConfig(AppError error) => error switch
        {
            AppError.NoInternet => new("ไม่มีการเชื่อมต่ออินเทอร์เน็ต",
                                         "กรุณาตรวจสอบ Wi-Fi\nหรือเครือข่ายมือถือของคุณ",
                                         "no_internet.json", "ลองใหม่", CanRetry: true),

            AppError.Unauthorized => new("Session หมดอายุ",
                                         "กรุณาเข้าสู่ระบบอีกครั้ง",
                                         "session_expired.json", "เข้าสู่ระบบ", CanRetry: false),

            AppError.ServerError => new("เซิร์ฟเวอร์มีปัญหา",
                                         "กรุณารอสักครู่แล้วลองใหม่",
                                         "server_error.json", "ลองใหม่", CanRetry: true),

            AppError.ForceUpdate => new("กรุณาอัปเดตแอป",
                                         "เวอร์ชันนี้ไม่รองรับแล้ว\nกรุณาอัปเดตเพื่อใช้งานต่อ",
                                         "update.json", "อัปเดต", CanRetry: false),

            // Inline errors — ไม่ใช้ Full Page แต่ config ไว้ให้ View ใช้ได้
            AppError.Forbidden => new("ไม่มีสิทธิ์เข้าถึง",
                                         "คุณไม่มีสิทธิ์ดูข้อมูลนี้",
                                         "forbidden.json", "กลับหน้าหลัก", CanRetry: false),

            AppError.NotFound => new("ไม่พบข้อมูล",
                                         "ข้อมูลที่คุณค้นหาไม่มีอยู่",
                                         "not_found.json", "กลับหน้าหลัก", CanRetry: false),

            AppError.Timeout => new("การเชื่อมต่อหมดเวลา",
                                         "กรุณาตรวจสอบสัญญาณแล้วลองใหม่",
                                         "timeout.json", "ลองใหม่", CanRetry: true),

            _ => new("เกิดข้อผิดพลาด",
                                         "กรุณาลองใหม่อีกครั้ง",
                                         "server_error.json", "ลองใหม่", CanRetry: true)
        };

        // แปลง HTTP response → AppError
        public static AppError FromHttpStatus(System.Net.HttpStatusCode statusCode) => statusCode switch
        {
            System.Net.HttpStatusCode.Unauthorized => AppError.Unauthorized,
            System.Net.HttpStatusCode.Forbidden => AppError.Forbidden,
            System.Net.HttpStatusCode.NotFound => AppError.NotFound,
            System.Net.HttpStatusCode.RequestTimeout => AppError.Timeout,
            System.Net.HttpStatusCode.ServiceUnavailable => AppError.ServerError,
            System.Net.HttpStatusCode.InternalServerError => AppError.ServerError,
            _ => AppError.ServerError
        };

        // แปลง Exception → AppError
        public static AppError FromException(Exception ex) => ex switch
        {
            TaskCanceledException or TimeoutException => AppError.Timeout,
            HttpRequestException => AppError.NoInternet,
            _ => AppError.ServerError
        };

        public static bool HasInternet() =>
            Connectivity.Current.NetworkAccess == NetworkAccess.Internet;

        public static async Task ShowAsync(AppError error, Page? sourcePage = null)
        {
            if (!IsFullPage(error)) return;

            var navigation = sourcePage?.Navigation ?? Application.Current?.MainPage?.Navigation;
            if (navigation == null || _isShowingErrorPage) return;

            if (navigation.ModalStack.LastOrDefault() is ErrorPage existing && existing.Error == error)
                return;

            try
            {
                _isShowingErrorPage = true;
                await MainThread.InvokeOnMainThreadAsync(() =>
                    navigation.PushModalAsync(new ErrorPage(error), animated: false));
            }
            finally
            {
                _isShowingErrorPage = false;
            }
        }

        public static async Task CloseAsync(Page page)
        {
            if (page.Navigation.ModalStack.LastOrDefault() == page)
            {
                await page.Navigation.PopModalAsync(false);
                return;
            }

            if (page.Navigation.NavigationStack.Count > 1)
                await page.Navigation.PopAsync(false);
        }

        public static async Task ShowNoInternetAsync(Page? sourcePage = null) =>
            await ShowAsync(AppError.NoInternet, sourcePage);

        public static async Task ShowUnauthorizedAsync(Page? sourcePage = null) =>
            await ShowAsync(AppError.Unauthorized, sourcePage);

        public static async Task ShowServerErrorAsync(Page? sourcePage = null) =>
            await ShowAsync(AppError.ServerError, sourcePage);

        public static async Task ShowForceUpdateAsync(Page? sourcePage = null) =>
            await ShowAsync(AppError.ForceUpdate, sourcePage);

        // แบบเดิม — backward compat กับ OfflineNavigationService
        public static async Task<bool> EnsureInternetOrShowDisconnectAsync(Page? sourcePage = null)
        {
            if (HasInternet()) return true;
            await ShowNoInternetAsync(sourcePage);
            return false;
        }
    }
}