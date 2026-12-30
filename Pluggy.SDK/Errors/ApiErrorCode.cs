namespace Pluggy.SDK.Errors
{
    /// <summary>
    /// Known values of <see cref="ApiError.CodeDescription"/>, the error code the API returns in the
    /// <c>codeDescription</c> field. See https://docs.pluggy.ai/reference/error-codes
    /// </summary>
    public static class ApiErrorCode
    {
        /// <summary>
        /// HTTP 403: the request came from an IP address that is not in the list of allowed IPs configured
        /// for the application in the Dashboard. Returned by <c>POST /auth</c> and by every request made with
        /// the application's API key. See https://docs.pluggy.ai/docs/security/ip-allowlist
        /// </summary>
        public const string CLIENT_IP_NOT_ALLOWED = "CLIENT_IP_NOT_ALLOWED";

        /// <summary>
        /// HTTP 403: the request presented no client certificate, and it went to the mTLS host or the
        /// application blocks requests without one. See https://docs.pluggy.ai/docs/security/client-certificates
        /// </summary>
        public const string CLIENT_CERTIFICATE_REQUIRED = "CLIENT_CERTIFICATE_REQUIRED";

        /// <summary>
        /// HTTP 403: the client certificate is not registered for the application, was removed or has expired.
        /// </summary>
        public const string CLIENT_CERTIFICATE_NOT_ALLOWED = "CLIENT_CERTIFICATE_NOT_ALLOWED";

        /// <summary>
        /// HTTP 403: the request went to the mTLS host and the application has mTLS turned off.
        /// </summary>
        public const string CLIENT_MTLS_NOT_ENABLED = "CLIENT_MTLS_NOT_ENABLED";
    }
}
