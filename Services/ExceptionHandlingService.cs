using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Security;
using System.Text.Json;
using System.Threading.Tasks;

namespace MauiUIKit.Services;

public static class ExceptionHandlingService
{
    public static async Task HandleViewExceptionAsync(
        Exception ex,
        string errorCode,
        string actionName,
        string fallbackMessage)
    {
        Debug.WriteLine($"[{errorCode}] {actionName}: {ex}");

        switch (ex)
        {
            case HttpRequestException httpEx:
                await HandleHttpRequestExceptionAsync(httpEx, errorCode, actionName);
                return;

            case TimeoutException:
                await PopupService.ShowWarningAsync(
                    $"{errorCode} การเชื่อมต่อล่าช้า ({actionName})",
                    "เซิร์ฟเวอร์ใช้เวลาตอบสนองนานเกินไป กรุณาลองใหม่อีกครั้ง"
                );
                return;

            case TaskCanceledException:
            case OperationCanceledException:
                await PopupService.ShowWarningAsync(
                    $"{errorCode} การเชื่อมต่อใช้เวลานานเกินไป ({actionName})",
                    "กรุณาลองใหม่อีกครั้ง"
                );
                return;

            case PermissionException:
                await PopupService.ShowWarningAsync(
                    $"{errorCode} ไม่ได้รับสิทธิ์ที่จำเป็น ({actionName})",
                    "กรุณาอนุญาตสิทธิ์ในตั้งค่าแอป แล้วลองใหม่อีกครั้ง"
                );
                return;

            case UnauthorizedAccessException:
                await PopupService.ShowWarningAsync(
                    $"{errorCode} สิทธิ์การใช้งานหมดอายุ ({actionName})",
                    "กรุณาเข้าสู่ระบบใหม่"
                );
                return;

            case SecurityException:
                await PopupService.ShowErrorAsync(
                    $"{errorCode} การเข้าถึงถูกปฏิเสธ ({actionName})",
                    "ไม่สามารถดำเนินการได้เนื่องจากข้อจำกัดด้านความปลอดภัย"
                );
                return;

            case JsonException:
                await PopupService.ShowErrorAsync(
                    $"{errorCode} ข้อมูลจากเซิร์ฟเวอร์ไม่ถูกต้อง ({actionName})",
                    "ระบบได้รับข้อมูลผิดรูปแบบ กรุณาลองใหม่อีกครั้ง"
                );
                return;

            case FormatException:
                await PopupService.ShowErrorAsync(
                    $"{errorCode} รูปแบบข้อมูลไม่ถูกต้อง ({actionName})",
                    "ข้อมูลที่ได้รับมีรูปแบบไม่ถูกต้อง"
                );
                return;

            case FileNotFoundException:
                await PopupService.ShowErrorAsync(
                    $"{errorCode} ไม่พบไฟล์ที่ต้องการ ({actionName})",
                    "ไฟล์อาจถูกลบ ย้าย หรือไม่มีอยู่ในระบบ"
                );
                return;

            case DirectoryNotFoundException:
                await PopupService.ShowErrorAsync(
                    $"{errorCode} ไม่พบตำแหน่งจัดเก็บข้อมูล ({actionName})",
                    "ไม่พบโฟลเดอร์ที่ระบบต้องการใช้งาน"
                );
                return;

            case IOException:
                await PopupService.ShowErrorAsync(
                    $"{errorCode} เกิดปัญหาในการอ่านหรือเขียนข้อมูล ({actionName})",
                    "กรุณาลองใหม่อีกครั้ง"
                );
                return;

            case InvalidOperationException:
                await PopupService.ShowErrorAsync(
                    $"{errorCode} ไม่สามารถดำเนินการในสถานะปัจจุบันได้ ({actionName})",
                    "กรุณาลองใหม่อีกครั้ง"
                );
                return;

            case ArgumentNullException:
            case ArgumentException:
                await PopupService.ShowErrorAsync(
                    $"{errorCode} ข้อมูลที่ส่งไม่ถูกต้อง ({actionName})",
                    "กรุณาตรวจสอบข้อมูลแล้วลองใหม่อีกครั้ง"
                );
                return;

            case NotImplementedException:
                await PopupService.ShowWarningAsync(
                    $"{errorCode} ฟังก์ชันนี้ยังไม่พร้อมใช้งาน ({actionName})",
                    "กรุณาติดต่อผู้ดูแลระบบ"
                );
                return;

            case NullReferenceException:
                await PopupService.ShowErrorAsync(
                    $"{errorCode} เกิดข้อผิดพลาดภายในระบบ ({actionName})",
                    "ระบบทำงานผิดพลาด กรุณาลองใหม่อีกครั้ง"
                );
                return;

            default:
                await PopupService.ShowErrorAsync(
                    $"{errorCode} {fallbackMessage} ({actionName})",
                    "กรุณาลองใหม่อีกครั้ง"
                );
                return;
        }
    }

    private static async Task HandleHttpRequestExceptionAsync(
        HttpRequestException ex,
        string errorCode,
        string actionName)
    {
        string title;
        string message;

        switch (ex.StatusCode)
        {
            case System.Net.HttpStatusCode.BadRequest:
                title = $"{errorCode} คำขอไม่ถูกต้อง ({actionName})";
                message = "ข้อมูลที่ส่งไปไม่ถูกต้อง กรุณาตรวจสอบแล้วลองใหม่อีกครั้ง";
                break;

            case System.Net.HttpStatusCode.Unauthorized:
                title = $"{errorCode} สิทธิ์การใช้งานหมดอายุ ({actionName})";
                message = "กรุณาเข้าสู่ระบบใหม่";
                break;

            case System.Net.HttpStatusCode.Forbidden:
                title = $"{errorCode} ไม่มีสิทธิ์เข้าถึง ({actionName})";
                message = "คุณไม่มีสิทธิ์ใช้งานฟังก์ชันนี้";
                break;

            case System.Net.HttpStatusCode.NotFound:
                title = $"{errorCode} ไม่พบข้อมูลหรือปลายทาง ({actionName})";
                message = "ไม่พบข้อมูลที่ต้องการ หรือบริการอาจถูกย้าย";
                break;

            case System.Net.HttpStatusCode.RequestTimeout:
                title = $"{errorCode} การเชื่อมต่อหมดเวลา ({actionName})";
                message = "เซิร์ฟเวอร์ตอบสนองช้าเกินไป กรุณาลองใหม่อีกครั้ง";
                break;

            case System.Net.HttpStatusCode.InternalServerError:
                title = $"{errorCode} เซิร์ฟเวอร์เกิดข้อผิดพลาด ({actionName})";
                message = "ระบบฝั่งเซิร์ฟเวอร์มีปัญหา กรุณาลองใหม่ภายหลัง";
                break;

            case System.Net.HttpStatusCode.BadGateway:
            case System.Net.HttpStatusCode.ServiceUnavailable:
            case System.Net.HttpStatusCode.GatewayTimeout:
                title = $"{errorCode} เซิร์ฟเวอร์ไม่พร้อมให้บริการ ({actionName})";
                message = "ระบบปลายทางไม่พร้อมใช้งาน กรุณาลองใหม่ภายหลัง";
                break;

            default:
                title = $"{errorCode} ไม่สามารถเชื่อมต่อเซิร์ฟเวอร์ได้ ({actionName})";
                message = "กรุณาตรวจสอบอินเทอร์เน็ตแล้วลองใหม่อีกครั้ง";
                break;
        }

        await PopupService.ShowErrorAsync(title, message);
    }
}