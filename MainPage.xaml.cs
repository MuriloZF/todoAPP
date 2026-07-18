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
using System.Windows.Media.Imaging;

namespace Todo
{
    public partial class MainPage : PhoneApplicationPage
    {
        UserData user = new UserData();
        List<TaskData> tasks = new List<TaskData>();
        List<ShopItem> shopItems = new List<ShopItem>();
        List<ShopItem> inventory = new List<ShopItem>();
        string description ="";
        int maxXP;

        public MainPage()
        {
            InitializeComponent();
            Loaded += new RoutedEventHandler(Tasks_Loaded);
        }

        protected override void OnNavigatedTo(System.Windows.Navigation.NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (!SaveManager.User_Exists())
            {
                NavigationService.Navigate(new Uri("/SetupPage.xaml", UriKind.Relative));
                return;
            }
            if (!SaveManager.Items_Exists()) 
            {
                ShopItem.Create_Items(shopItems);
            }
            user = SaveManager.Load_User();
            shopItems = SaveManager.Load_Items();
            inventory = SaveManager.Load_Inventory();
            Items_List.ItemsSource = shopItems;
            UpdateUI();
        }

        private void UpdateUI()
        {
            DisplayInventory(inventory);
            /* User Data */
            DataContext = user;
            XP.Maximum = UserData.Level_Limit(user);
            Description.Text = Level_Description();
            
        }

        private string Level_Description() {
            if (user.Level <= 5) {
                return "Novice";
            }
            else if (user.Level >= 5 && user.Level <= 10) {
                return "Student";
            }
            else if (user.Level >= 10 && user.Level <= 20)
            {
                return "Graduate";
            }
            else {
                return "Master";
            }
        }

        void Tasks_Loaded(object sender, RoutedEventArgs e) 
        {
            if (SaveManager.Task_Exists())
            {
                tasks = SaveManager.Load_Tasks();
                Tasks_List.ItemsSource = tasks;
            }
            else 
            {
                MessageBox.Show("There's no tasks yet!");              
            }
            
        }

        
        private void Add_Task_Click(object sender, EventArgs e)
        {
            NavigationService.Navigate(new Uri("/AddTask.xaml", UriKind.Relative));
        }


        private void Full_Task_Button(object sender, RoutedEventArgs e) 
        {
            Button button = (Button)sender;
            TaskData task = (TaskData)button.DataContext;
            int index = tasks.IndexOf(task);
            NavigationService.Navigate(new Uri("/FullTask.xaml?index=" + index, UriKind.Relative));
        }

        private void Full_Shop_Button(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            ShopItem item = (ShopItem)button.DataContext;
            int index = shopItems.IndexOf(item);
            NavigationService.Navigate(new Uri("/FullItem.xaml?index=" + index, UriKind.Relative));
        }

        private void Full_Item_Button(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            ShopItem item = (ShopItem)button.DataContext;
            int index = inventory.IndexOf(item);
            NavigationService.Navigate(new Uri("/FullItemInventory.xaml?index=" + index, UriKind.Relative));
        }


        private void DisplayInventory(List<ShopItem> inventory)
        {
            InventoryGrid.Children.Clear();
            InventoryGrid.RowDefinitions.Clear();

            for (int i = 0; i < inventory.Count; i++)
            {
                if (i % 2 == 0)
                {
                    InventoryGrid.RowDefinitions.Add(new RowDefinition());
                }

                ShopItem item = inventory[i];

                Button button = new Button();
                button.DataContext = item;
                button.Click += Full_Item_Button;

                StackPanel panel = new StackPanel
                {
                    Width = 80,
                    Height = 80
                };

                panel.Children.Add(new Image
                {
                    Source = new BitmapImage(new Uri(item.Path, UriKind.Relative)),
                    Width = 64,
                    Height = 64
                });

                panel.Children.Add(new TextBlock
                {
                    Text = item.Name,
                    FontSize = 15,
                    TextAlignment = TextAlignment.Center
                });

                button.Content = panel;

                Grid.SetRow(button, i / 2);
                Grid.SetColumn(button, i % 2);

                InventoryGrid.Children.Add(button);
            }
        }
    }
}