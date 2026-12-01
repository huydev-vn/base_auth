namespace BaseAuth.Foundation.Infrastructure.Messaging;

/// <summary>Dang ky mot handler integration event o module nhan (KTB-OB-04, KTB-OB-05): kieu event, kieu handler cai dat va ten module nhan (chon <c>DbContext</c> cua inbox).</summary>
/// <param name="KieuEvent">Kieu integration event.</param>
/// <param name="KieuHandler">Kieu cai dat <c>IIntegrationEventConsumer&lt;TEvent&gt;</c>.</param>
/// <param name="TenModuleNhan">Ten module nhan (<c>IModule.Ten</c>).</param>
public sealed record ConsumerRegistration(Type KieuEvent, Type KieuHandler, string TenModuleNhan);
