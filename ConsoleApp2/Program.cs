using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
// removed conflicting static using for MediaTypeNames

namespace FlashcardsApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }

    public class Flashcard
    {
        public string Front { get; set; }
        public string Back { get; set; }
        public DateTime NextReview { get; set; } = DateTime.Now;
        public bool IsFront { get; set; } = true;
    }

    public class MainForm : Form
    {
        private List<Flashcard> cards = new();
        private int index = 0;

        private Label cardLabel;
        private TextBox inputFront;
        private TextBox inputBack;

        private Button addBtn;
        private Button nextBtn;
        private Button prevBtn;
        private Button flipBtn;
        private Button knowBtn;
        private Button dontKnowBtn;

        public MainForm()
        {
            Text = "Flashcards MVP";
            Width = 500;
            Height = 400;

            // карточка
            cardLabel = new Label
            {
                Text = "No cards",
                Font = new Font("Arial", 16),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 120
            };
            Controls.Add(cardLabel);

            // input front
            inputFront = new TextBox { PlaceholderText = "Front (term)", Top = 130, Left = 20, Width = 200 };
            Controls.Add(inputFront);

            // input back
            inputBack = new TextBox { PlaceholderText = "Back (definition)", Top = 160, Left = 20, Width = 200 };
            Controls.Add(inputBack);

            // add button
            addBtn = new Button { Text = "Add Card", Top = 190, Left = 20 };
            addBtn.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(inputFront.Text) || string.IsNullOrWhiteSpace(inputBack.Text))
                    return;

                cards.Add(new Flashcard
                {
                    Front = inputFront.Text,
                    Back = inputBack.Text,
                    NextReview = DateTime.Now
                });

                inputFront.Clear();
                inputBack.Clear();

                index = cards.Count - 1;
                Render();
            };
            Controls.Add(addBtn);

            // navigation
            prevBtn = new Button { Text = "< Prev", Top = 230, Left = 20 };
            nextBtn = new Button { Text = "Next >", Top = 230, Left = 100 };

            prevBtn.Click += (s, e) =>
            {
                if (cards.Count == 0) return;
                index = (index - 1 + cards.Count) % cards.Count;
                Render();
            };

            nextBtn.Click += (s, e) =>
            {
                if (cards.Count == 0) return;
                index = (index + 1) % cards.Count;
                Render();
            };

            Controls.Add(prevBtn);
            Controls.Add(nextBtn);

            // flip
            flipBtn = new Button { Text = "Flip", Top = 270, Left = 20 };
            flipBtn.Click += (s, e) =>
            {
                if (cards.Count == 0) return;
                cards[index].IsFront = !cards[index].IsFront;
                Render();
            };
            Controls.Add(flipBtn);

            // know / don't know
            knowBtn = new Button { Text = "I Know", Top = 310, Left = 20 };
            dontKnowBtn = new Button { Text = "I Don't Know", Top = 310, Left = 100 };

            knowBtn.Click += (s, e) =>
            {
                if (cards.Count == 0) return;
                cards[index].NextReview = DateTime.Now.AddDays(1);
                nextBtn.PerformClick();
            };

            dontKnowBtn.Click += (s, e) =>
            {
                if (cards.Count == 0) return;
                cards[index].NextReview = DateTime.Now.AddMinutes(1);
                Render();
            };

            Controls.Add(knowBtn);
            Controls.Add(dontKnowBtn);

            Render();
        }

        private void Render()
        {
            if (cards.Count == 0)
            {
                cardLabel.Text = "No cards yet";
                return;
            }

            var card = cards[index];
            cardLabel.Text = card.IsFront ? card.Front : card.Back;
        }
    }
}