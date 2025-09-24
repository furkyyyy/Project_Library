namespace BibFurkan
{
    internal class EmptyBookDataException : ArgumentException
    {
        public EmptyBookDataException(string message) : base(message)
        {
        }
    }
}
