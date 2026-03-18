using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace HeartsGame
{
    internal class Deck
    {
        private List<Card> cards;

        public Deck()
        {
            InitializeDeck();
            Shuffle();
        }

        private void InitializeDeck()
        {
            cards = new List<Card>();
            string[] suits = { "♠", "♥", "♦", "♣" };
            string[] ranks = { "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A" };
            foreach (string suit in suits)
            {
                foreach (string rank in ranks)
                {
                    cards.Add(new Card(rank, suit));
                }
            }
        }

        public void Shuffle()
        {
            // Fisher–Yates shuffle extension method (see below)
            cards.Shuffle();
        }

        public List<Card> Deal(int count)
        {
            List<Card> hand = cards.Take(count).ToList();
            cards.RemoveRange(0, hand.Count);
            return hand;
        }
    }

    // Fisher–Yates Shuffle Extension Method
    // Adapted from the Stack Overflow answer "Randomize a List<T>" by Theodor Zoulias (https://stackoverflow.com/questions/273313/randomize-a-listt).
    // Licensed under CC BY-SA 2.5 (or the applicable version).
    public static class ListExtensions
    {
        [ThreadStatic]
        private static Random localRandom;

        private static Random ThisThreadsRandom
        {
            get
            {
                if (localRandom == null)
                    localRandom = new Random(unchecked(Environment.TickCount * 31 + Thread.CurrentThread.ManagedThreadId));
                return localRandom;
            }
        }

        public static void Shuffle<T>(this IList<T> list)
        {
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = ThisThreadsRandom.Next(n + 1);
                T value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }
    }
}
