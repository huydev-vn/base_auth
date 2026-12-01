using BaseAuth.Foundation.Application;

namespace BaseAuth.Foundation.Infrastructure.Persistence;

/// <summary>Dang ky mot module voi <c>DbContext</c> cua no (KTB-DL-01, KTB-HOST-01): dich vu phat outbox, lop boc inbox va chay migration duyet danh sach nay.</summary>
/// <param name="Module">Mo ta module.</param>
/// <param name="KieuDbContext">Kieu <see cref="ModuleDbContext"/> cua module.</param>
public sealed record ModuleDbContextRegistration(IModule Module, Type KieuDbContext);
