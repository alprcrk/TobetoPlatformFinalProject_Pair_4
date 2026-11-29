namespace Core.CrossCuttingConcerns.Exceptions.Types
{
    /// <summary>
    /// Kullanıcının işlem için yetkisi olmadığında fırlatılır; HTTP 403 olarak döner.
    /// </summary>
    public class AuthorizationException : Exception
    {
        public AuthorizationException(string? message) : base(message) { }
    }
}
