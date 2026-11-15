using System.Drawing;
using System.Security.Policy;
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

namespace Pilot
{
    public partial class MainWindow : Window
    {
        Lander player_ship = new Lander();
        engine main_engine = new engine();
        TransformGroup transform_group = new TransformGroup();
        RotateTransform rotate = new RotateTransform();
        TranslateTransform move = new TranslateTransform();
        void Check_key(object sender, EventArgs e)
        {
            main_engine.set_lander_speed(player_ship);
            rotate.Angle = player_ship.get_angle();
            main_engine.relocate_ship(ref player_ship);
            TEST.Content = "angle.:" +player_ship.get_angle().ToString() + " power: " + player_ship.get_rocket_power() + " speed_x: " + player_ship.get_speed()[0] + " speed_y: " + player_ship.get_speed()[1] + " fuel: " + player_ship.get_fuel()
                +" x: "+ player_ship.get_place()[0] + " y: " + player_ship.get_place()[1];
            //Canvas.SetLeft(Player, player_ship.get_place()[0]);
            //rotate.Angle = rotate.Angle + 2;
            //double x = Canvas.GetLeft(Player) - 2;
            //Canvas.SetLeft(Player, x);
        }
        DispatcherTimer timer = new DispatcherTimer();

        public MainWindow()
        {
            InitializeComponent();
            timer.Interval = TimeSpan.FromSeconds(1 / main_engine.get_engine_frequency());
            timer.Tick += new EventHandler(Check_key);
            //tu zrobić ten render group
            Player.RenderTransform = transform_group;
            Player.RenderTransformOrigin = new System.Windows.Point(0.5,0.5);
            timer.Start();
        }
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            Key_codes key = Key_codes.Other;
            switch (e.Key)
            {
                case Key.Up:
                    key = Key_codes.Up;
                    break;
                case Key.Down:
                    key = Key_codes.Down;
                    break;
                case Key.Left:
                    key = Key_codes.Left;
                    break;
                case Key.Right:
                    key = Key_codes.Right;
                    break;
            }
            main_engine.set_lander_controls(key, player_ship);
           // TEST.Content = player_ship.get_angle().ToString() + ":" + player_ship.get_rocket_power() + ":" + player_ship.get_speed()[0] + ":" + player_ship.get_speed()[1] + ":" + player_ship.get_fuel();
            
        }

        private void Main_window_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Up) player_ship.reset_rocket_power();
            TEST.Content = player_ship.get_angle().ToString() + ":" + player_ship.get_rocket_power() +  ":" + player_ship.get_speed()[0] + ":" + player_ship.get_speed()[1]+ ":" + player_ship.get_fuel();
        }
    }
}