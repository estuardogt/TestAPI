namespace TelusAPI
{
    public class Data
    {
        public List<QuoteModel> Quotes = new List<QuoteModel>()
        {
            new QuoteModel()
            {
                Id = 1,
                Text   = "Genius is one percent inspiration and ninety-nine percent perspiration.",
                Author = "Thomas Edison"
            },
            new QuoteModel()
            {
                Id =2,
                Text   = "You can observe a lot just by watching.",
                Author = "Yogi Berra"
            },
            new QuoteModel()
            {
                Id=3,
                Text   = "A house divided against itself cannot stand.",
                Author = "Abraham Lincoln"
            },
            new QuoteModel()
            {
                Id =4,
                Text   = "Difficulties increase the nearer we get to the goal.",
                Author = "Johann Wolfgang von Goethe"
            }
        };
    }
}