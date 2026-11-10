namespace CardGame
{
    class Program
    {
        public static void Main(string[] args)
        {
            BlackjackDeck deck = new BlackjackDeck();


            var hand = deck.DealCards();

            foreach (var card in hand)
            {
                Console.WriteLine($"{card.Value.ToString()} {card.Suit.ToString() } ");
            }
            Console.ReadLine();
        }
    }
}