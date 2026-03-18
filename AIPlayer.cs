using System;
using System.Collections.Generic;
using System.Linq;

namespace HeartsGame
{
    internal class AIPlayer : Player
    {
        public AIPlayer(string name) : base(name) { }

        public Card PlayCardAI(List<Card> trick, string leadSuit)
        {
            if (Hand.Count == 0)
            {
                return null;
            }
                

            List<Card> validCards = Hand.Where(card => card.Suit == leadSuit).ToList();

            if (!validCards.Any())
            {
                validCards = Hand;
            }
                

            Card chosenCard = validCards.OrderBy(card => card.Value).FirstOrDefault();

            if (chosenCard != null)
            {
                PlayCard(chosenCard);
            }
                

            return chosenCard;
        }
    }
}
