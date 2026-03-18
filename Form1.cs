using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HeartsGame
{
    public partial class Form1 : Form
    {
        private Deck deck;
        private Player humanPlayer;
        private AIPlayer aiPlayer2, aiPlayer3, aiPlayer4;
        private int handNumber = 1;
        private int trickNumber = 1;
        private string passDirection = "None";
        private bool heartsBroken = false;
        private bool waitingForHuman = false;
        private Dictionary<Player, Card> currentTrick = new Dictionary<Player, Card>();
        private Player currentLeader;
        private string leadSuit = "";

        public Form1()
        {
            InitializeComponent();
            listBoxPlayerHand.SelectionMode = SelectionMode.MultiExtended;
            InitializeGame();
        }

        private void InitializeGame()
        {
            deck = new Deck();
            humanPlayer = new Player("Group10");
            aiPlayer2 = new AIPlayer("AI Player 2");
            aiPlayer3 = new AIPlayer("AI Player 3");
            aiPlayer4 = new AIPlayer("AI Player 4");
            StartNewHand();
        }

        private void StartNewHand()
        {
            trickNumber = 1;
            heartsBroken = false;
            deck = new Deck();
            deck.Shuffle();
            ResetPlayers();
            DeterminePassDirection();
            UpdateGUI();
            waitingForHuman = true;
        }

        private void ResetPlayers()
        {
            humanPlayer.Hand.Clear();
            aiPlayer2.Hand.Clear();
            aiPlayer3.Hand.Clear();
            aiPlayer4.Hand.Clear();

            humanPlayer.ReceiveCards(deck.Deal(13));
            aiPlayer2.ReceiveCards(deck.Deal(13));
            aiPlayer3.ReceiveCards(deck.Deal(13));
            aiPlayer4.ReceiveCards(deck.Deal(13));

            humanPlayer.ResetTricks();
            aiPlayer2.ResetTricks();
            aiPlayer3.ResetTricks();
            aiPlayer4.ResetTricks();
        }

        private void DeterminePassDirection()
        {
            int mod = (handNumber - 1) % 4;
            if (mod == 0) passDirection = "Left";
            else if (mod == 1) passDirection = "Right";
            else if (mod == 2) passDirection = "Across";
            else passDirection = "None";
        }

        private void UpdateGUI()
        {
            listBoxPlayerHand.Items.Clear();
            listBoxAIPlayer2.Items.Clear();
            listBoxAIPlayer3.Items.Clear();
            listBoxAIPlayer4.Items.Clear();

            // Sort player's hand by Suit and then by Value (Rank) for better readability
            // Source: Lazarus. (2010, July 22). How to sort a List<T> by a property in the object [Answer]. Stack Overflow. https://stackoverflow.com/questions/3309188/how-to-sort-a-listt-by-a-property-in-the-object
            foreach (Card c in humanPlayer.Hand.OrderBy(card => card.Suit).ThenBy(card => card.Value))
                listBoxPlayerHand.Items.Add(c.ToString());

            listBoxAIPlayer2.Items.Add(aiPlayer2.Hand.Count + " Cards");
            listBoxAIPlayer3.Items.Add(aiPlayer3.Hand.Count + " Cards");
            listBoxAIPlayer4.Items.Add(aiPlayer4.Hand.Count + " Cards");
            labelHandInfo.Text = "Hand " + handNumber + " - Pass: " + passDirection;
            UpdateScoreLabels();
        }

        private void UpdateScoreLabels()
        {
            labelPlayer1Score.Text = "Score: " + humanPlayer.Score;
            labelPlayer2Score.Text = "Score: " + aiPlayer2.Score;
            labelPlayer3Score.Text = "Score: " + aiPlayer3.Score;
            labelPlayer4Score.Text = "Score: " + aiPlayer4.Score;
        }

        private void buttonPassCards_Click(object sender, EventArgs e)
        {
            if (passDirection == "None")
            {
                
                if (currentLeader == humanPlayer)
                    waitingForHuman = true;
                else
                {
                    waitingForHuman = false;
                    ;
                }
                return;
            }
            if (listBoxPlayerHand.SelectedItems.Count == 3)
            {
                List<Card> selected = new List<Card>();
                foreach (var item in listBoxPlayerHand.SelectedItems)
                {
                    Card c = humanPlayer.Hand.FirstOrDefault(x => x.ToString() == item.ToString());
                    if (c != null) selected.Add(c);
                }
                foreach (Card c in selected)
                    humanPlayer.Hand.Remove(c);
                if (passDirection == "Left")
                    aiPlayer2.ReceiveCards(selected);
                else if (passDirection == "Right")
                    aiPlayer4.ReceiveCards(selected);
                else if (passDirection == "Across")
                    aiPlayer3.ReceiveCards(selected);
                AutoPassAI();
                UpdateGUI();
                
                if (currentLeader == humanPlayer)
                    waitingForHuman = true;
                else
                {
                    waitingForHuman = false;
                    
                }
            }
        }

        private void AutoPassAI()
        {
            if (passDirection == "None") return;
            if (passDirection == "Left")
            {
                AIPlayerPass(aiPlayer2, aiPlayer3);
                AIPlayerPass(aiPlayer3, aiPlayer4);
                AIPlayerPass(aiPlayer4, humanPlayer);
            }
            else if (passDirection == "Right")
            {
                AIPlayerPass(aiPlayer2, aiPlayer4);
                AIPlayerPass(aiPlayer4, aiPlayer3);
                AIPlayerPass(aiPlayer3, humanPlayer);
            }
            else if (passDirection == "Across")
            {
                AIPlayerPass(aiPlayer2, aiPlayer3);
                AIPlayerPass(aiPlayer3, aiPlayer2);
                AIPlayerPass(aiPlayer4, humanPlayer);
            }
        }

        private void AIPlayerPass(AIPlayer from, Player to)
        {
            if (from.Hand.Count < 3) return;
            List<Card> cards = from.Hand.Take(3).ToList();
            from.Hand.RemoveAll(c => cards.Contains(c));
            to.ReceiveCards(cards);
        }

       

        private void buttonPlayCard_Click(object sender, EventArgs e)
        {
            if (currentLeader != humanPlayer && !waitingForHuman) return;
            if (listBoxPlayerHand.SelectedItem == null) return;
            string cardStr = listBoxPlayerHand.SelectedItem.ToString();
            Card chosen = humanPlayer.Hand.FirstOrDefault(c => c.ToString() == cardStr);
            if (chosen == null) return;
            if (trickNumber == 1)
            {
                if ((chosen.Suit == "♥" || (chosen.Suit == "♠" && chosen.Rank == "Q")) && humanPlayer.Hand.Any(c => c.Suit != "♥"))
                {
                    MessageBox.Show("No penalty cards on the first trick.");
                    return;
                }
            }
            if (currentTrick.Count == 0)
            {
                if (chosen.Suit == "♥" && !heartsBroken && humanPlayer.Hand.Any(c => c.Suit != "♥"))
                {
                    MessageBox.Show("Hearts not broken.");
                    return;
                }
                leadSuit = chosen.Suit;
            }
            else
            {
                if (chosen.Suit != leadSuit && humanPlayer.Hand.Any(c => c.Suit == leadSuit))
                {
                    MessageBox.Show("Follow suit: " + leadSuit);
                    return;
                }
            }
            if (chosen.Suit == "♥") heartsBroken = true;
            humanPlayer.PlayCard(chosen);
            currentTrick[humanPlayer] = chosen;
            listBoxPlayerHand.Items.Remove(cardStr);
            listBoxTrickArea.Items.Add("You: " + chosen);
            waitingForHuman = false;
            AITurn();
        }

        private void AITurn()
        {
            if (currentTrick.Count == 0 && currentLeader != humanPlayer)
            {
                AIPlayer aiLeader = currentLeader as AIPlayer;
                if (aiLeader != null)
                {
                    Card twoClubs = aiLeader.Hand.FirstOrDefault(c => c.ToString() == "2♣");
                    if (twoClubs != null)
                    {
                        leadSuit = "♣";
                        aiLeader.Hand.Remove(twoClubs);
                        currentTrick[aiLeader] = twoClubs;
                        listBoxTrickArea.Items.Add(aiLeader.Name + ": " + twoClubs);
                    }
                }
            }
            List<Player> order = GetTurnOrder();
            foreach (Player p in order)
            {
                if (p == humanPlayer || currentTrick.ContainsKey(p)) continue;
                AIPlayer ai = p as AIPlayer;
                if (ai != null)
                {
                    Card card = ai.PlayCardAI(currentTrick.Values.ToList(), leadSuit);
                    if (currentTrick.Count == 0)
                    {
                        if (card.Suit == "♥" && !heartsBroken && ai.Hand.Any(c => c.Suit != "♥"))
                        {
                            Card nonHeart = ai.Hand.FirstOrDefault(c => c.Suit != "♥");
                            if (nonHeart != null)
                            {
                                ai.Hand.Add(card);
                                ai.Hand.Remove(nonHeart);
                                card = nonHeart;
                            }
                        }
                        leadSuit = card.Suit;
                    }
                    else
                    {
                        if (card.Suit != leadSuit && ai.Hand.Any(c => c.Suit == leadSuit))
                        {
                            ai.Hand.Add(card);
                            Card forced = ai.Hand.FirstOrDefault(c => c.Suit == leadSuit);
                            if (forced != null)
                            {
                                ai.Hand.Remove(forced);
                                card = forced;
                            }
                        }
                    }
                    if (card.Suit == "♥") heartsBroken = true;
                    ai.Hand.Remove(card);
                    currentTrick[ai] = card;
                    listBoxTrickArea.Items.Add(ai.Name + ": " + card);
                }
            }
            if (currentTrick.Count < 4)
            {
                waitingForHuman = true;
                return;
            }
            // Timer adapted from Microsoft Docs Timer.Tick example:
            // https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.timer.tick?view=windowsdesktop-9.0
            System.Windows.Forms.Timer myTimer = new System.Windows.Forms.Timer();
            myTimer.Interval = 1000;
            myTimer.Tick += new EventHandler((sender, e) =>
            {
                myTimer.Stop();
                DetermineTrickWinner();
                ResetTrickArea();
                UpdateScoreLabels();
                trickNumber++;
                if (AllHandsEmpty())
                {
                    
                    handNumber++;
                    CheckGameEnd();
                    StartNewHand();
                }
                else if (currentLeader == humanPlayer)
                    waitingForHuman = true;
                else
                    AITurn();
                myTimer.Dispose();
            });
            myTimer.Start();

        }

        private bool AllHandsEmpty()
        {
            return humanPlayer.Hand.Count == 0 && aiPlayer2.Hand.Count == 0 && aiPlayer3.Hand.Count == 0 && aiPlayer4.Hand.Count == 0;
        }

        private List<Player> GetTurnOrder()
        {
            List<Player> players = new List<Player> { humanPlayer, aiPlayer2, aiPlayer3, aiPlayer4 };
            int startIndex = players.IndexOf(currentLeader);
            return players.Skip(startIndex).Concat(players.Take(startIndex)).ToList();
        }

        private void DetermineTrickWinner()
        {
            if (!currentTrick.Any()) return;
            string lSuit = currentTrick.First().Value.Suit;
            var valid = currentTrick.Where(kvp => kvp.Value.Suit == lSuit).ToList();
            if (!valid.Any()) valid = currentTrick.ToList();
            var best = valid.OrderByDescending(kvp => kvp.Value.Value).FirstOrDefault();
            Player winner = best.Key;
            int pts = CalculateTrickPoints();
            winner.AddScore(pts);
            winner.CollectTrick(currentTrick.Values.ToList());
            currentLeader = winner;
            listBoxTrickArea.Items.Add("Winner: " + winner.Name + " +" + pts + "pts");
            currentTrick.Clear();
        }

        private int CalculateTrickPoints()
        {
            int total = 0;
            foreach (Card c in currentTrick.Values)
            {
                if (c.Suit == "♥") total += 1;
                if (c.Suit == "♠" && c.Rank == "Q") total += 13;
            }
            return total;
        }

        private void ResetTrickArea()
        {
            if (listBoxTrickArea.Items.Count > 16)
                listBoxTrickArea.Items.Clear();
        }

       
        private void CheckGameEnd()
        {
            List<Player> all = new List<Player> { humanPlayer, aiPlayer2, aiPlayer3, aiPlayer4 };
            if (all.Any(p => p.Score >= 100))
            {
                int minScore = all.Min(p => p.Score);
                Player winner = all.First(p => p.Score == minScore);
                MessageBox.Show(winner.Name + " wins with " + minScore + " points!", "Game Over");
                ResetGame();
            }
        }

        private void ResetGame()
        {
            handNumber = 1;
            foreach (Player p in new List<Player> { humanPlayer, aiPlayer2, aiPlayer3, aiPlayer4 })
                p.Score = 0;
            listBoxTrickArea.Items.Clear();
            StartNewHand();
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void labelPlayer4Name_Click(object sender, EventArgs e) { }
        private void labelPlayer1Name_Click(object sender, EventArgs e) { }
        private void labelPlayer3Name_Click(object sender, EventArgs e) { }
        private void labelPlayer4Score_Click(object sender, EventArgs e) { }
        private void labelPlayer1Score_Click(object sender, EventArgs e) { }
        private void labelPlayer3Score_Click(object sender, EventArgs e) { }
        private void labelPlayer2Score_Click(object sender, EventArgs e) { }
        private void labelTrickArea_Click(object sender, EventArgs e) { }
        private void listBoxPlayerHand_SelectedIndexChanged(object sender, EventArgs e) { }
        private void listBoxAIPlayer2_SelectedIndexChanged(object sender, EventArgs e) { }
        private void listBoxAIPlayer3_SelectedIndexChanged(object sender, EventArgs e) { }
        private void labelHandInfo_Click(object sender, EventArgs e) { }

        private void buttonPassCards_Click_1(object sender, EventArgs e)
        {

        }

        private void listBoxAIPlayer4_SelectedIndexChanged(object sender, EventArgs e) { }
        private void listBoxTrickArea_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}
