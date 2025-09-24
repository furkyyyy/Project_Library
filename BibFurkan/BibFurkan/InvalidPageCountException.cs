namespace BibFurkan
{
    internal class InvalidPageCountException : ArgumentException
    {
        public InvalidPageCountException(string message) : base(message)
        {
        }
    }
}
