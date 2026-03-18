namespace HeartsGame
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelPlayer2Name = new System.Windows.Forms.Label();
            this.labelPlayer3Name = new System.Windows.Forms.Label();
            this.labelPlayer4Name = new System.Windows.Forms.Label();
            this.labelPlayer1Name = new System.Windows.Forms.Label();
            this.labelPlayer1Score = new System.Windows.Forms.Label();
            this.labelPlayer2Score = new System.Windows.Forms.Label();
            this.labelPlayer3Score = new System.Windows.Forms.Label();
            this.labelPlayer4Score = new System.Windows.Forms.Label();
            this.labelTrickArea = new System.Windows.Forms.Label();
            this.listBoxPlayerHand = new System.Windows.Forms.ListBox();
            this.buttonPlayCard = new System.Windows.Forms.Button();
            this.listBoxAIPlayer2 = new System.Windows.Forms.ListBox();
            this.listBoxAIPlayer3 = new System.Windows.Forms.ListBox();
            this.listBoxAIPlayer4 = new System.Windows.Forms.ListBox();
            this.listBoxTrickArea = new System.Windows.Forms.ListBox();
            this.labelHandInfo = new System.Windows.Forms.Label();
            this.buttonPassCards = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelPlayer2Name
            // 
            this.labelPlayer2Name.AutoSize = true;
            this.labelPlayer2Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPlayer2Name.Location = new System.Drawing.Point(393, 50);
            this.labelPlayer2Name.Name = "labelPlayer2Name";
            this.labelPlayer2Name.Size = new System.Drawing.Size(134, 25);
            this.labelPlayer2Name.TabIndex = 0;
            this.labelPlayer2Name.Text = "Player 2 (AI)";
            this.labelPlayer2Name.Click += new System.EventHandler(this.label1_Click);
            // 
            // labelPlayer3Name
            // 
            this.labelPlayer3Name.AutoSize = true;
            this.labelPlayer3Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPlayer3Name.Location = new System.Drawing.Point(49, 194);
            this.labelPlayer3Name.Name = "labelPlayer3Name";
            this.labelPlayer3Name.Size = new System.Drawing.Size(134, 25);
            this.labelPlayer3Name.TabIndex = 1;
            this.labelPlayer3Name.Text = "Player 3 (AI)";
            this.labelPlayer3Name.Click += new System.EventHandler(this.labelPlayer3Name_Click);
            // 
            // labelPlayer4Name
            // 
            this.labelPlayer4Name.AutoSize = true;
            this.labelPlayer4Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPlayer4Name.Location = new System.Drawing.Point(879, 194);
            this.labelPlayer4Name.Name = "labelPlayer4Name";
            this.labelPlayer4Name.Size = new System.Drawing.Size(134, 25);
            this.labelPlayer4Name.TabIndex = 2;
            this.labelPlayer4Name.Text = "Player 4 (AI)";
            this.labelPlayer4Name.Click += new System.EventHandler(this.labelPlayer4Name_Click);
            // 
            // labelPlayer1Name
            // 
            this.labelPlayer1Name.AutoSize = true;
            this.labelPlayer1Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPlayer1Name.Location = new System.Drawing.Point(376, 593);
            this.labelPlayer1Name.Name = "labelPlayer1Name";
            this.labelPlayer1Name.Size = new System.Drawing.Size(151, 25);
            this.labelPlayer1Name.TabIndex = 3;
            this.labelPlayer1Name.Text = "Player 1 (You)";
            this.labelPlayer1Name.Click += new System.EventHandler(this.labelPlayer1Name_Click);
            // 
            // labelPlayer1Score
            // 
            this.labelPlayer1Score.AutoSize = true;
            this.labelPlayer1Score.Location = new System.Drawing.Point(413, 527);
            this.labelPlayer1Score.Name = "labelPlayer1Score";
            this.labelPlayer1Score.Size = new System.Drawing.Size(56, 16);
            this.labelPlayer1Score.TabIndex = 4;
            this.labelPlayer1Score.Text = "Score: 0";
            this.labelPlayer1Score.Click += new System.EventHandler(this.labelPlayer1Score_Click);
            // 
            // labelPlayer2Score
            // 
            this.labelPlayer2Score.AutoSize = true;
            this.labelPlayer2Score.Location = new System.Drawing.Point(413, 19);
            this.labelPlayer2Score.Name = "labelPlayer2Score";
            this.labelPlayer2Score.Size = new System.Drawing.Size(56, 16);
            this.labelPlayer2Score.TabIndex = 5;
            this.labelPlayer2Score.Text = "Score: 0";
            this.labelPlayer2Score.Click += new System.EventHandler(this.labelPlayer2Score_Click);
            // 
            // labelPlayer3Score
            // 
            this.labelPlayer3Score.AutoSize = true;
            this.labelPlayer3Score.Location = new System.Drawing.Point(96, 168);
            this.labelPlayer3Score.Name = "labelPlayer3Score";
            this.labelPlayer3Score.Size = new System.Drawing.Size(56, 16);
            this.labelPlayer3Score.TabIndex = 6;
            this.labelPlayer3Score.Text = "Score: 0";
            this.labelPlayer3Score.Click += new System.EventHandler(this.labelPlayer3Score_Click);
            // 
            // labelPlayer4Score
            // 
            this.labelPlayer4Score.AutoSize = true;
            this.labelPlayer4Score.Location = new System.Drawing.Point(934, 168);
            this.labelPlayer4Score.Name = "labelPlayer4Score";
            this.labelPlayer4Score.Size = new System.Drawing.Size(56, 16);
            this.labelPlayer4Score.TabIndex = 7;
            this.labelPlayer4Score.Text = "Score: 0";
            this.labelPlayer4Score.Click += new System.EventHandler(this.labelPlayer4Score_Click);
            // 
            // labelTrickArea
            // 
            this.labelTrickArea.AutoSize = true;
            this.labelTrickArea.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTrickArea.Location = new System.Drawing.Point(361, 133);
            this.labelTrickArea.Name = "labelTrickArea";
            this.labelTrickArea.Size = new System.Drawing.Size(133, 29);
            this.labelTrickArea.TabIndex = 8;
            this.labelTrickArea.Text = "Trick Area";
            this.labelTrickArea.Click += new System.EventHandler(this.labelTrickArea_Click);
            // 
            // listBoxPlayerHand
            // 
            this.listBoxPlayerHand.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxPlayerHand.FormattingEnabled = true;
            this.listBoxPlayerHand.ItemHeight = 25;
            this.listBoxPlayerHand.Location = new System.Drawing.Point(558, 464);
            this.listBoxPlayerHand.Name = "listBoxPlayerHand";
            this.listBoxPlayerHand.Size = new System.Drawing.Size(260, 229);
            this.listBoxPlayerHand.TabIndex = 9;
            this.listBoxPlayerHand.SelectedIndexChanged += new System.EventHandler(this.listBoxPlayerHand_SelectedIndexChanged);
            // 
            // buttonPlayCard
            // 
            this.buttonPlayCard.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonPlayCard.Location = new System.Drawing.Point(378, 464);
            this.buttonPlayCard.Name = "buttonPlayCard";
            this.buttonPlayCard.Size = new System.Drawing.Size(149, 47);
            this.buttonPlayCard.TabIndex = 10;
            this.buttonPlayCard.Text = "Play Card";
            this.buttonPlayCard.UseVisualStyleBackColor = true;
            this.buttonPlayCard.Click += new System.EventHandler(this.buttonPlayCard_Click);
            // 
            // listBoxAIPlayer2
            // 
            this.listBoxAIPlayer2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxAIPlayer2.FormattingEnabled = true;
            this.listBoxAIPlayer2.ItemHeight = 25;
            this.listBoxAIPlayer2.Location = new System.Drawing.Point(533, 50);
            this.listBoxAIPlayer2.Name = "listBoxAIPlayer2";
            this.listBoxAIPlayer2.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.listBoxAIPlayer2.Size = new System.Drawing.Size(179, 79);
            this.listBoxAIPlayer2.TabIndex = 11;
            this.listBoxAIPlayer2.SelectedIndexChanged += new System.EventHandler(this.listBoxAIPlayer2_SelectedIndexChanged);
            // 
            // listBoxAIPlayer3
            // 
            this.listBoxAIPlayer3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxAIPlayer3.FormattingEnabled = true;
            this.listBoxAIPlayer3.ItemHeight = 25;
            this.listBoxAIPlayer3.Location = new System.Drawing.Point(54, 248);
            this.listBoxAIPlayer3.Name = "listBoxAIPlayer3";
            this.listBoxAIPlayer3.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.listBoxAIPlayer3.Size = new System.Drawing.Size(175, 79);
            this.listBoxAIPlayer3.TabIndex = 12;
            this.listBoxAIPlayer3.SelectedIndexChanged += new System.EventHandler(this.listBoxAIPlayer3_SelectedIndexChanged);
            // 
            // listBoxAIPlayer4
            // 
            this.listBoxAIPlayer4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxAIPlayer4.FormattingEnabled = true;
            this.listBoxAIPlayer4.ItemHeight = 25;
            this.listBoxAIPlayer4.Location = new System.Drawing.Point(884, 238);
            this.listBoxAIPlayer4.Name = "listBoxAIPlayer4";
            this.listBoxAIPlayer4.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.listBoxAIPlayer4.Size = new System.Drawing.Size(186, 79);
            this.listBoxAIPlayer4.TabIndex = 13;
            this.listBoxAIPlayer4.SelectedIndexChanged += new System.EventHandler(this.listBoxAIPlayer4_SelectedIndexChanged);
            // 
            // listBoxTrickArea
            // 
            this.listBoxTrickArea.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxTrickArea.FormattingEnabled = true;
            this.listBoxTrickArea.ItemHeight = 25;
            this.listBoxTrickArea.Location = new System.Drawing.Point(378, 173);
            this.listBoxTrickArea.Name = "listBoxTrickArea";
            this.listBoxTrickArea.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.listBoxTrickArea.Size = new System.Drawing.Size(451, 254);
            this.listBoxTrickArea.TabIndex = 14;
            this.listBoxTrickArea.SelectedIndexChanged += new System.EventHandler(this.listBoxTrickArea_SelectedIndexChanged);
            // 
            // labelHandInfo
            // 
            this.labelHandInfo.AutoSize = true;
            this.labelHandInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHandInfo.Location = new System.Drawing.Point(817, 507);
            this.labelHandInfo.Name = "labelHandInfo";
            this.labelHandInfo.Size = new System.Drawing.Size(173, 25);
            this.labelHandInfo.TabIndex = 15;
            this.labelHandInfo.Text = "Round and Hand";
            this.labelHandInfo.Click += new System.EventHandler(this.labelHandInfo_Click);
            // 
            // buttonPassCards
            // 
            this.buttonPassCards.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonPassCards.Location = new System.Drawing.Point(856, 652);
            this.buttonPassCards.Name = "buttonPassCards";
            this.buttonPassCards.Size = new System.Drawing.Size(214, 41);
            this.buttonPassCards.TabIndex = 16;
            this.buttonPassCards.Text = "Pass Cards";
            this.buttonPassCards.UseVisualStyleBackColor = true;
            this.buttonPassCards.Click += new System.EventHandler(this.buttonPassCards_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Green;
            this.ClientSize = new System.Drawing.Size(1340, 755);
            this.Controls.Add(this.buttonPassCards);
            this.Controls.Add(this.labelHandInfo);
            this.Controls.Add(this.listBoxTrickArea);
            this.Controls.Add(this.listBoxAIPlayer4);
            this.Controls.Add(this.listBoxAIPlayer3);
            this.Controls.Add(this.listBoxAIPlayer2);
            this.Controls.Add(this.buttonPlayCard);
            this.Controls.Add(this.listBoxPlayerHand);
            this.Controls.Add(this.labelTrickArea);
            this.Controls.Add(this.labelPlayer4Score);
            this.Controls.Add(this.labelPlayer3Score);
            this.Controls.Add(this.labelPlayer2Score);
            this.Controls.Add(this.labelPlayer1Score);
            this.Controls.Add(this.labelPlayer1Name);
            this.Controls.Add(this.labelPlayer4Name);
            this.Controls.Add(this.labelPlayer3Name);
            this.Controls.Add(this.labelPlayer2Name);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelPlayer2Name;
        private System.Windows.Forms.Label labelPlayer3Name;
        private System.Windows.Forms.Label labelPlayer4Name;
        private System.Windows.Forms.Label labelPlayer1Name;
        private System.Windows.Forms.Label labelPlayer1Score;
        private System.Windows.Forms.Label labelPlayer2Score;
        private System.Windows.Forms.Label labelPlayer3Score;
        private System.Windows.Forms.Label labelPlayer4Score;
        private System.Windows.Forms.Label labelTrickArea;
        private System.Windows.Forms.ListBox listBoxPlayerHand;
        private System.Windows.Forms.Button buttonPlayCard;
        private System.Windows.Forms.ListBox listBoxAIPlayer2;
        private System.Windows.Forms.ListBox listBoxAIPlayer3;
        private System.Windows.Forms.ListBox listBoxAIPlayer4;
        private System.Windows.Forms.ListBox listBoxTrickArea;
        private System.Windows.Forms.Label labelHandInfo;
        private System.Windows.Forms.Button buttonPassCards;
    }
}

