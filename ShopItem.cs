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
    public class ShopItem
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public string Path { get; set; } /* Will only be used for Icons and Background */
        public string Description { get; set; }
        public int Cost { get; set; }
        public bool Repeatable { get; set; } /* Will only be true for boosters */

        public static void Create_Items(List<ShopItem> shopItems) {
            for (int i = 1; i <= 13; i++) 
            {
                shopItems.Add(new ShopItem 
                { 
                    Name = "Smile " + i,
                    Type = "Icon",
                    Path = "Icons/UserIcons/appbar.smile." + i + ".rest.png",
                    Description = "Character Icon",
                    Cost = 50,
                    Repeatable = false
                });
            }
            shopItems.Add(new ShopItem
            {
                Name = "Dog",
                Type = "Icon",
                Path = "Icons/UserIcons/appbar.animal.dog.rest.png",
                Description = "Character Icon",
                Cost = 70,
                Repeatable = false
            });
            shopItems.Add(new ShopItem
            {
                Name = "Cat",
                Type = "Icon",
                Path = "Icons/UserIcons/appbar.animal.cat.rest.png",
                Description = "Character Icon",
                Cost = 70,
                Repeatable = false
            });
            SaveManager.Save_Items(shopItems);
        }
    }
}
