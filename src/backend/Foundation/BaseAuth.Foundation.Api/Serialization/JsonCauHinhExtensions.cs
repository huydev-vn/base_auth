using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;

namespace BaseAuth.Foundation.Api.Serialization;

/// <summary>Cau hinh <c>System.Text.Json</c> dung chung (API-11, API-19, DT-API-05, DT-API-08).</summary>
public static class JsonCauHinhExtensions
{
    /// <summary>
    /// camelCase; enum chuoi giu nguyen chu (khong nhan so); thuoc tinh la -> <c>400</c> (<c>Disallow</c>); <c>required</c> va nullable duoc ton trong; so khong doc tu chuoi;
    /// khoa JSON trung ten -> <c>400</c> (<c>AllowDuplicateProperties = false</c>, chong lech giua noi dung bind va khoa rate limit theo dinh danh nhap); do sau toi da 32; khong bo qua gia tri rong; thoi diem theo API-19; DTO tra ve che du lieu ca nhan va bo bi mat theo attribute (<see cref="CheDuLieuCaNhanJson"/>).
    /// </summary>
    public static IServiceCollection AddFoundationJson(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        return services.Configure<JsonOptions>(tuyChon => CauHinh(tuyChon.SerializerOptions));
    }

    /// <summary>Ap dung cau hinh API-11 len <paramref name="tuyChon"/> (dung cho host va test).</summary>
    public static void CauHinh(JsonSerializerOptions tuyChon)
    {
        ArgumentNullException.ThrowIfNull(tuyChon);

        tuyChon.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        tuyChon.AllowDuplicateProperties = false;
        tuyChon.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
        tuyChon.RespectRequiredConstructorParameters = true;
        tuyChon.RespectNullableAnnotations = true;
        tuyChon.NumberHandling = JsonNumberHandling.Strict;
        tuyChon.MaxDepth = 32;
        tuyChon.DefaultIgnoreCondition = JsonIgnoreCondition.Never;
        tuyChon.Converters.Add(new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false));
        tuyChon.Converters.Add(new DateTimeOffsetJsonConverter());
        tuyChon.TypeInfoResolver = (tuyChon.TypeInfoResolver ?? new DefaultJsonTypeInfoResolver()).WithAddedModifier(CheDuLieuCaNhanJson.ApDung);
    }
}
