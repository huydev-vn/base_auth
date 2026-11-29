namespace BaseAuth.AppHost;

/// <summary>Ten tai nguyen Aspire theo DT-KHAC-06, trung ten service compose (DT-TK-01).</summary>
public static class ResourceNames
{
    public const string Postgres = "postgres";
    public const string Database = "baseauth-db";
    public const string Valkey = "valkey";
    public const string ObjectStore = "kho-doi-tuong";
    public const string Mailpit = "mailpit";
    public const string ClamAv = "clamav";
    public const string Api = "api";
    public const string Bff = "bff";
    public const string Frontend = "frontend";

    /// <summary>Duong dan health check san sang cua Api va Bff (KTB-BFF-03).</summary>
    public const string ReadyPath = "/health/ready";
}
