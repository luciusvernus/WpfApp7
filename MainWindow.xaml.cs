using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfApp7
{
    public partial class MainWindow : Window
    {
        readonly string[] Words = new[]
        {
            "KOT", "DOM", "KOMPILER", "WISIELEC", "MOTYL", "SAMOCHOD", "PROGRAMOWANIE",
            "OKNO", "KSIĄŻKA", "PRZYKŁAD", "ALGORITM", "TABLICA", "FUNKCJA"
        };

        string secretOriginal = "";
        string secretNormalized = "";
        char[] revealed;
        HashSet<char> guessed = new();
        int maxMistakes = 9;
        int mistakes = 0;
        Random rnd = new();

        readonly Action[] revealActions;

        public MainWindow()
        {
            InitializeComponent();

            revealActions = new Action[]
            {
                () => bases.Visibility = Visibility.Visible,
                () => pole.Visibility = Visibility.Visible,
                () => beam.Visibility = Visibility.Visible,
                () => line.Visibility = Visibility.Visible,
                () => Head.Visibility = Visibility.Visible,
                () => Body.Visibility = Visibility.Visible,
                () => LeftArm.Visibility = Visibility.Visible,
                () => RightArm.Visibility = Visibility.Visible,
                () => LeftLeg.Visibility = Visibility.Visible,
                () => RightLeg.Visibility = Visibility.Visible
            };

            BuildLetterButtons();
            StartNewGame();
        }

        void BuildLetterButtons()
        {
            LettersPanel.Children.Clear();
            string letters = "AĄBCĆDEĘFGHIJKLŁMNŃOÓPRSŚTUVWXYZŹŻ";
            foreach (char c in letters)
            {
                var b = new Button
                {
                    Content = c.ToString(),
                    Width = 36,
                    Height = 36,
                    Margin = new Thickness(3),
                    Tag = c
                };
                b.Click += LetterButton_Click;
                LettersPanel.Children.Add(b);
            }
        }

        void StartNewGame()
        {
            Head.Visibility = Visibility.Hidden;
            Body.Visibility = Visibility.Hidden;
            LeftArm.Visibility = Visibility.Hidden;
            RightArm.Visibility = Visibility.Hidden;
            LeftLeg.Visibility = Visibility.Hidden;
            RightLeg.Visibility = Visibility.Hidden;

            mistakes = 0;
            guessed.Clear();
            NewGameButton.IsEnabled = false;
            MessageText.Text = "";

            secretOriginal = Words[rnd.Next(Words.Length)].ToUpperInvariant();
            secretNormalized = Normalize(secretOriginal);

            revealed = new string('_', secretNormalized.Length).ToCharArray();

            RefreshWordPanel();
            RefreshStatus();

            foreach (Button b in LettersPanel.Children.OfType<Button>())
            {
                b.IsEnabled = true;
            }

            NewGameButton.IsEnabled = true;
        }

        void RefreshWordPanel()
        {
            WordPanel.Children.Clear();
            for (int i = 0; i < secretOriginal.Length; i++)
            {
                var tb = new TextBlock
                {
                    Text = (revealed[i] == '_' ? "_" : secretOriginal[i].ToString()),
                    FontSize = 24,
                    Width = 30,
                    TextAlignment = TextAlignment.Center,
                    Margin = new Thickness(2)
                };
                WordPanel.Children.Add(tb);
            }
        }

        void RefreshStatus()
        {
            StatusText.Text = $"Pozostało prób: {Math.Max(0, maxMistakes - mistakes)}";
        }

        void LetterButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.Tag is char c)
            {
                GuessLetter(c);
                b.IsEnabled = false;
            }
        }

        void Window_KeyDown(object sender, KeyEventArgs e)
        {
            var key = e.Key;
            string text = e.Key switch
            {
                Key.Oem1 => null,
                _ => e.Key.ToString()
            };

            if (e.Key >= Key.A && e.Key <= Key.Z)
            {
                char c = (char)('A' + (e.Key - Key.A));
                GuessLetter(c);
                var btn = LettersPanel.Children.OfType<Button>().FirstOrDefault(x => (char)x.Tag == c);
                if (btn != null) btn.IsEnabled = false;
            }
        }

        void GuessLetter(char input)
        {
            char c = NormalizeChar(input);
            if (guessed.Contains(c) || IsGameOver()) return;
            guessed.Add(c);

            bool found = false;
            for (int i = 0; i < secretNormalized.Length; i++)
            {
                if (secretNormalized[i] == c)
                {
                    revealed[i] = secretOriginal[i];
                    found = true;
                }
            }

            if (!found)
            {
                if (mistakes < revealActions.Length)
                {
                    revealActions[mistakes]();
                }
                mistakes++;
            }

            RefreshWordPanel();
            RefreshStatus();
            CheckGameEnd();
        }

        void CheckGameEnd()
        {
            if (IsWon())
            {
                MessageText.Foreground = System.Windows.Media.Brushes.DarkGreen;
                MessageText.Text = "Wygrałeś! Gratulacje.";
                DisableAllLetters();
            }
            else if (IsLost())
            {
                MessageText.Foreground = System.Windows.Media.Brushes.DarkRed;
                MessageText.Text = $"Przegrałeś. Słowo to: {secretOriginal}";
                for (int i = mistakes; i < revealActions.Length; i++) revealActions[i]();
                DisableAllLetters();
            }
        }

        bool IsWon() => revealed.All(ch => ch != '_');
        bool IsLost() => mistakes >= maxMistakes;
        bool IsGameOver() => IsWon() || IsLost();

        void DisableAllLetters()
        {
            foreach (Button b in LettersPanel.Children.OfType<Button>())
            {
                b.IsEnabled = false;
            }
        }

        private void NewGameButton_Click(object sender, RoutedEventArgs e)
        {
            StartNewGame();
        }

        private void RevealButton_Click(object sender, RoutedEventArgs e)
        {
            MessageText.Foreground = System.Windows.Media.Brushes.DarkRed;
            MessageText.Text = $"Słowo to: {secretOriginal}";
            DisableAllLetters();
            for (int i = 0; i < revealActions.Length; i++) revealActions[i]();
        }

        string Normalize(string s)
        {
            var sb = new StringBuilder(s.ToUpperInvariant().Normalize());
            for (int i = 0; i < sb.Length; i++)
            {
                sb[i] = NormalizeChar(sb[i]);
            }
            return sb.ToString();
        }

        char NormalizeChar(char ch)
        {
            return ch switch
            {
                'Ą' => 'A',
                'ą' => 'A',
                'Ć' => 'C',
                'ć' => 'C',
                'Ę' => 'E',
                'ę' => 'E',
                'Ł' => 'L',
                'ł' => 'L',
                'Ń' => 'N',
                'ń' => 'N',
                'Ó' => 'O',
                'ó' => 'O',
                'Ś' => 'S',
                'ś' => 'S',
                'Ź' => 'Z',
                'ź' => 'Z',
                'Ż' => 'Z',
                'ż' => 'Z',
                _ => char.ToUpperInvariant(ch)
            };
        }
    }
}