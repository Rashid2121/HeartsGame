using System.Collections.Generic;

namespace HeartsGame
{
    internal class Player
    {
        public string Name { get; private set; }
        public List<Card> Hand { get; private set; }
        public int Score { get; set; }
        public List<Card> TricksWon { get; private set; }

        public Player(string name)
        {
            Name = name;
            Hand = new List<Card>();
            Score = 0;
            TricksWon = new List<Card>();
        }

        public void ReceiveCards(List<Card> cards)
        {
            Hand.AddRange(cards);
        }

        public void PlayCard(Card card)
        {
            if (Hand.Contains(card))
                Hand.Remove(card);
        }

        public void AddScore(int points)
        {
            Score += points;
        }

        public void CollectTrick(List<Card> trickCards)
        {
            TricksWon.AddRange(trickCards);
        }

        public void ResetTricks()
        {
            TricksWon.Clear();
        }
    }
}
