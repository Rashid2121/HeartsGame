using System;

namespace HeartsGame
{
    internal class Card
    {
        public string Rank { get; private set; }
        public string Suit { get; private set; }
        public string ImagePath { get; private set; }
        public int Value { get; private set; }

        public Card(string rank, string suit, string imagePath = "")
        {
            Rank = rank;
            Suit = suit;
            ImagePath = imagePath;
            Value = GetCardValue(rank);
        }

        private int GetCardValue(string rank)
        {
            switch (rank)
            {
                case "2": return 2;
                case "3": return 3;
                case "4": return 4;
                case "5": return 5;
                case "6": return 6;
                case "7": return 7;
                case "8": return 8;
                case "9": return 9;
                case "10": return 10;
                case "J": return 11;
                case "Q": return 12;
                case "K": return 13;
                case "A": return 14;
                default: return 0;
            }
        }

        public override string ToString()
        {
            return $"{Rank}{Suit}";
        }
    }
}
