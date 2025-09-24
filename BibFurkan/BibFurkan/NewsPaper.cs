namespace BibFurkan
{
    internal class NewsPaper : ReadingRoomItem
    {
        private DateTime date;
        public DateTime Date
        {
            get { return date; }
            set { date = value; }
        }

        public override string Identification
        {
            get
            {
                string shortTitle = "";

                string upperTitle = Title.ToUpper();
                if (upperTitle.Contains("GAZET VAN ANTWERPEN"))
                {
                    shortTitle = "GVA";
                }
                else if (upperTitle.Contains("DE STANDAARD"))
                {
                    shortTitle = "DS";
                }
                else if (upperTitle.Contains("HET LAATSTE NIEUWS"))
                {
                    shortTitle = "HLN";
                }
                else if (upperTitle.Contains("DE MORGEN"))
                {
                    shortTitle = "DM";
                }
                return $"{shortTitle}{Date.ToString("dd MM yyyy")}";
            }
        }

        public override string Category
        {
            get { return "Krant"; }
        }

        public NewsPaper(string title, string publisher, DateTime date) : base(title, publisher)
        {
            this.Date = date;
        }
    }
}
