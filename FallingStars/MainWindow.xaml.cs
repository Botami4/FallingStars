using System.Diagnostics.Eventing.Reader;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace FallingStars
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private DispatcherTimer timer = new DispatcherTimer();
        private Random random = new Random();
        private int score = 0;
        private int life = 3;
        public MainWindow()
        {
            InitializeComponent();
            timer.Interval = TimeSpan.FromMilliseconds(16);
            timer.Tick += GameLoop;
            timer.Start();
        }

        private void GameLoop(object sender, EventArgs e)
        { 
            if (random.NextDouble() < 0.5)
            {
                SpawnStar();
            }
            //Minden csillgatok mozgatunk
            for (int i = GameArea.Children.Count-1; i >= 0; i--) 
            {
                var star = GameArea.Children[i] as Ellipse;
                if(star == null) continue;

                double y = Canvas.GetTop(star);
                Canvas.SetTop(star, y + 3);
                //Ha kimegy a képernyőről, eltávolítjuk

                if (y > 600)
                {
                    GameArea.Children.Remove(star);

                }
            }
        }

        private void SpawnStar()
        {
            bool isBad = random.NextDouble() < 0.2; // 20% eséllyel rossz csillag
            var star = new Ellipse
            {
                Width = 20,
                Height = 20,
                Fill = isBad
                ? new SolidColorBrush(Color.FromRgb(220,38,38)) : //rossz szín 
                new SolidColorBrush(Color.FromRgb(
                    (byte)random.Next(120, 255),
                    (byte)random.Next(120, 255),
                    (byte)random.Next(120, 255))) //jó szín
            };

            star.Tag = isBad ? "rossz" : "jo";

            star.MouseLeftButtonDown += StarClicked;
            Canvas.SetLeft(star,random.Next(0, 880));
            Canvas.SetTop(star, -20);
            GameArea.Children.Add(star);
        }
        private void StarClicked(object sender, EventArgs e)
        {
            var star = sender as Ellipse;
            if (star == null) return;
           
            string type = star.Tag.ToString();
            if (type == "jo")
            {
                score++;
                UpdateScore(score);
                AnimatePop(star);
            }
            else if (type == "rossz")
            {
                life --;
                LifeText.Text = "Élet: " + life;
                AnimatePop(star);
                //Játék vége
                if (life <= 0)
                {
                    timer.Stop();
                    MessageBox.Show("Játék vége! Pontszám: " + score);
                    Application.Current.Shutdown();
                }
            }

        }


        

        private void UpdateScore(int score) {
            ScoreText.Text = "Pontszám: " + score;
        }
        private void AnimatePop(Ellipse star)
        {
            var anim = new DoubleAnimation
            {
                To = 40,
                Duration = TimeSpan.FromMilliseconds(200),
                AutoReverse = false
            };
            star.BeginAnimation(Ellipse.WidthProperty, anim);
            star.BeginAnimation(Ellipse.HeightProperty, anim);
            //Késleltetés
            var t = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(200)
            };
            t.Tick += (s2, e3) =>
            {
                GameArea.Children.Remove(star);
                t.Stop();
            };
            t.Start();
        }
    }
}