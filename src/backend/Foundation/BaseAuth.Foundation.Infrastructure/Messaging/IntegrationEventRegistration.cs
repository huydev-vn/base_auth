namespace BaseAuth.Foundation.Infrastructure.Messaging;

/// <summary>
/// Khai bao mot kieu integration event ma host nhan dien (KTB-OB-03): kieu co trong danh muc nhung chua co handler thi dich vu phat danh dau xong; ten kieu khong co
/// trong danh muc (kieu bi doi ten/xoa, ban sao chay ma cu hon) bi coi la that bai de khong mat event.
/// </summary>
/// <param name="KieuEvent">Kieu integration event.</param>
public sealed record IntegrationEventRegistration(Type KieuEvent);
