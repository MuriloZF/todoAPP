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
    public partial class FullItem : PhoneApplicationPage
    {
        public FullItem()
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
                List<ShopItem> shopItems = SaveManager.Load_Items();
                ShopItem shop = shopItems[index];
                DataContext = shop;
            }

        }

        private void Buy_Item_Click(object sender, EventArgs e)
        {
            int index = int.Parse(NavigationContext.QueryString["index"]);

            try
            {
                List<ShopItem> items = SaveManager.Load_Items();
                SaveManager.Buy_Item(items, index);
                MessageBox.Show("Item bought!");
            }
            catch
            {
                MessageBox.Show("Error, could not buy item.");
            }

            NavigationService.Navigate(new Uri("/MainPage.xaml", UriKind.Relative));
        }

        private void Cancel_Button_Click(object sender, EventArgs e)
        {
            NavigationService.Navigate(new Uri("/MainPage.xaml", UriKind.Relative));
        }
    }
}