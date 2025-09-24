namespace BibFurkan
{
    internal abstract class ReadingRoomItem
    {
        private string title;
        public string Title
        {
            get { return title; }
        }

        private string publisher;
        public string Publisher
        {
            get { return publisher; }
            set
            {
                if (value.Trim() == "")
                {
                    Console.WriteLine("Uitgever mag niet leeg zijn!");
                }
                else
                {
                    publisher = value;
                }
            }
        }

        public abstract string Identification { get; }

        public abstract string Category { get; }

        public ReadingRoomItem(string title, string publisher)
        {
            if (title.Trim() == "")
            {
                Console.WriteLine("Titel mag niet leeg zijn!");
            }
            else
            {
                this.title = title;
            }
            this.Publisher = publisher;
        }
    }
}
