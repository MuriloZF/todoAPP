using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using Microsoft.Phone.Controls;

namespace Todo
{
    public partial class SetupPage : PhoneApplicationPage
    {
        public SetupPage()
        {
            InitializeComponent();
        }

        private void Submit_Click(object sender, EventArgs e)
        {
            string username = Username.Text;
            UserData user = new UserData();
            List<ShopItem> inventory = new List<ShopItem>();
            inventory.Add(new ShopItem
            {
                Name = "Default Smile",
                Type = "Character Icon",
                Path = "Icons/UserIcons/appbar.smile.0.rest.png",
                Description = "Default character icon",
                Cost = 0,
                Repeatable = false
            });
            user.Username = username;
            user.Level = 0;
            user.XP = 0;
            user.Gold = 0;
            user.Icon = "Icons/UserIcons/appbar.smile.0.rest.png";
            SaveManager.Save_User(user);
            SaveManager.Save_Inventory(inventory);
            NavigationService.Navigate(new Uri("/MainPage.xaml", UriKind.Relative));
        }
    }
}