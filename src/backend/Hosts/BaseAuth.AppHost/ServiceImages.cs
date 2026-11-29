namespace BaseAuth.AppHost;

/// <summary>
/// Anh container cua cac dich vu ha tang dev, khai bao mot lan (ADR-0019 QD 4, ADR-0007 QD 5).
/// Cung phien ban voi <c>deploy/compose.yaml</c> va Testcontainers; moi anh ghim phien ban chinh xac.
/// </summary>
public static class ServiceImages
{
    public const string PostgresImage = "postgres";
    public const string PostgresTag = "18.1";

    public const string ValkeyImage = "valkey/valkey";
    public const string ValkeyTag = "9.0.1";

    public const string ObjectStoreImage = "chrislusf/seaweedfs";
    public const string ObjectStoreTag = "4.55";

    public const string MailpitImage = "axllent/mailpit";
    public const string MailpitTag = "v1.28.0";

    public const string ClamAvImage = "clamav/clamav";
    public const string ClamAvTag = "1.5.5";
}
