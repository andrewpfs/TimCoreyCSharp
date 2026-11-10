namespace CardGame;

public class BlackjackDeck : Deck
{
    public override List<PlayingCardModel> DealCards()
    {
        List<PlayingCardModel> output = new List<PlayingCardModel>();

        for (int i = 0; i < 2; i++)
        {
            output.Add(DrawOneCard());
        }

        return output;
    }

    public BlackjackDeck()
    {
        CreateDeck();
        ShuffleDeck();
    }

    public PlayingCardModel RequestCard()
    {
        return DrawOneCard();
    }
}