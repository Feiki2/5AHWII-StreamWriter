namespace StreamWriter.Web
{
    /// <summary>
    /// Ausgedachte Exception: simuliert, dass der Server, von dem der Text geladen wird, nicht erreichbar ist.
    /// </summary>
    public class TextServerUnavailableException : Exception
    {
        public TextServerUnavailableException()
            : base("Der Text-Server ist nicht erreichbar. Bitte später erneut versuchen.")
        {
        }

        public TextServerUnavailableException(string message)
            : base(message)
        {
        }

        public TextServerUnavailableException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
