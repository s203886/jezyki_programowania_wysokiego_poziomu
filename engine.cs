using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Pilot
{
    class engine
    {
        private float gravity;
        private const float engine_frequency = 60f;

        public float get_engine_frequency()
        {
            return engine_frequency;
        }
        public void relocate_ship(ref Lander lander)
        {
            float[] temp_place = lander.get_place();
            float[] tmep_speed = lander.get_speed();
            temp_place[(int)Coords.x] += lander.get_speed()[(int)Coords.x];
            temp_place[(int)Coords.y] += lander.get_speed()[(int)Coords.y];
            lander.set_place(temp_place);
        }
        public void set_lander_speed(Lander lander)
        {
            float[] temp_speed = new float[2];
            temp_speed[0] = lander.get_speed()[0];
            temp_speed[1] = lander.get_speed()[1]  + 0.001f;
            if (lander.get_rocket_power() > 0 && lander.decrease_fuel() == true)
            {
                temp_speed[0] += 0.005f * (float)Math.Cos((double)(Math.PI*(90-lander.get_angle())/180.0f));
                temp_speed[1] -= 0.005f * (float)Math.Sin((double)(Math.PI*(90-lander.get_angle())/180.0f));
            }
            lander.set_speed(temp_speed);
        }
        public void set_lander_controls(Key_codes wej, Lander lander)
        {
            if (lander.get_angle() < 90 && wej == Key_codes.Right)
            {
                lander.set_angle(lander.get_angle() + 5);
            }
            else if (lander.get_angle() > -90 && wej == Key_codes.Left)
            {
                lander.set_angle(lander.get_angle() - 5);
            }
            if (wej == Key_codes.Up) lander.increment_rocket_power();
        }

    }
}
