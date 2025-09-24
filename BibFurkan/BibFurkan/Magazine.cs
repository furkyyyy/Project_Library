namespace BibFurkan
{
    internal class Magazine : ReadingRoomItem
    {
        private byte? month;
        public byte? Month
        {
            get { return month; }
            set
            {
                if (value > 0 && value <= 12)
                {
                    month = value;
                }
                else
                {
                    month = null;
                    Program.FgColorRed("De maand kan maximaal 12 zijn!");
                }
            }
        }

        private uint? year;
        public uint? Year
        {
            get { return year; }
            set
            {
                if (value <= 2500)
                {
                    year = value;
                }
                else
                {
                    year = null;
                    Program.FgColorRed("Het jaartal kan maximaal 2500 zijn!");
                }
            }
        }

        public override string Identification
        {
            get
            {
                string shortTitle = "";

                string upperTitle = Title.ToUpper();
                if (upperTitle.Contains("DATA NEWS"))
                {
                    shortTitle = "DN";
                }
                else if (upperTitle.Contains("NATIONAL GEOGRAPHIC"))
                {
                    shortTitle = "NG";
                }
                else if (upperTitle.Contains("HUMO"))
                {
                    shortTitle = "HU";
                }
                else if (upperTitle.Contains("EOS"))
                {
                    shortTitle = "EOS";
                }
                return $"{shortTitle}{Month?.ToString("D2")}{Year}";
            }
        }

        public override string Category
        {
            get { return "Maandblad"; }
        }

        public Magazine(string title, string publisher, byte month, uint year) : base(title, publisher)
        {
            this.Month = month;
            this.Year = year;
        }
    }
}
