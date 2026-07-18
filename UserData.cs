using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Collections.Generic;

namespace Todo
{
    public class UserData
    {
        public string Username { get; set; }
        public int Level { get; set; }
        public int XP { get; set; }
        public int Gold { get; set; }
        public string Icon { get; set; }

        public static int Level_Limit(UserData user)
        {
            if (user.Level == 0)
            {
                return 100;
            }
            else
            {
                return user.Level * 100;
            }
        }

        public static void Level_Up(UserData user, int maxXP)
        {
            if (user.XP >= maxXP)
            {
                user.XP -= maxXP;
                user.Level++;
                MessageBox.Show("You leveled up, keep it up!");
            }
        }
    
    }
}
