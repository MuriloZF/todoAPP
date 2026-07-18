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
    public partial class FullItemInventory : PhoneApplicationPage
    {
        public FullItemInventory()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(System.Windows.Navigation.NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            string value;
            if (NavigationContext.QueryString.TryGetValue("index", out value))
            {
                int index = int.Parse(value);
                List<ShopItem> inventory = SaveManager.Load_Inventory();
                ShopItem item = inventory[index];
                DataContext = item;
            }

        }

        private void Cancel_Button_Click(object sender, EventArgs e)
        {
            NavigationService.Navigate(new Uri("/MainPage.xaml", UriKind.Relative));
        }

        private void Set_Icon_Click(object sender, EventArgs e)
        {
            UserData user = SaveManager.Load_User();
            List <ShopItem> inventory = SaveManager.Load_Inventory();
            int index = int.Parse(NavigationContext.QueryString["index"]);
            if (inventory[index].Path != user.Icon)
            {
                user.Icon = inventory[index].Path;
                SaveManager.Save_User(user);
                MessageBox.Show("Icon changed!");
            }
            else 
            {
                MessageBox.Show("You're already using that icon!");
            }
            NavigationService.Navigate(new Uri("/MainPage.xaml", UriKind.Relative));
        }
    }
}