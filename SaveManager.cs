using System;
using System.IO;
using System.IO.IsolatedStorage;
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
    public class SaveManager
    {

        /* User data */

        public static bool User_Exists(){
            var store = IsolatedStorageFile.GetUserStoreForApplication();
            return store.FileExists("user.txt");
        }
        public static UserData Load_User() { 
            using(var store = IsolatedStorageFile.GetUserStoreForApplication())
            using(var stream = new IsolatedStorageFileStream(
                "user.txt",
                FileMode.Open,
                store))
            using (var reader = new StreamReader(stream))
            {
                UserData user = new UserData();
                user.Username = reader.ReadLine();
                user.Level = int.Parse(reader.ReadLine());
                user.XP = int.Parse(reader.ReadLine());
                user.Gold = int.Parse(reader.ReadLine());
                user.Icon = reader.ReadLine();

                return user;
            }
        }
        public static void Save_User(UserData user) { 
            using(var store = IsolatedStorageFile.GetUserStoreForApplication())
            using(var stream = new IsolatedStorageFileStream(
                "user.txt",
                FileMode.Create,
                store))
            using (var writer = new StreamWriter(stream)) {
                writer.WriteLine(user.Username);
                writer.WriteLine(user.Level);
                writer.WriteLine(user.XP);
                writer.WriteLine(user.Gold);
                writer.WriteLine(user.Icon);
            }
        }

        

        /* Task Data */

        public static bool Task_Exists()
        {
            var store = IsolatedStorageFile.GetUserStoreForApplication();
            return store.FileExists("task.txt");
        }

        public static List<TaskData> Load_Tasks()
        {
            List<TaskData> tasks = new List<TaskData>();
            using (var store = IsolatedStorageFile.GetUserStoreForApplication())
            using (var stream = new IsolatedStorageFileStream(
                "task.txt",
                FileMode.Open,
                store))
            using (var reader = new StreamReader(stream))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    string[] parts = line.Split('|');

                    TaskData task = new TaskData 
                    {
                        Name = parts[0],
                        Type = parts[1],
                        Difficulty = parts[2],
                        Description = parts[3],
                        XP = int.Parse(parts[4]),
                        Gold = int.Parse(parts[5]),
                        Repeatable = bool.Parse(parts[6]),
                        Status = bool.Parse(parts[7])
                    };
                    tasks.Add(task);
                }
                return tasks;
            }
        }
        public static void Save_Tasks(List<TaskData> tasks)
        {
            using (var store = IsolatedStorageFile.GetUserStoreForApplication())
            using (var stream = new IsolatedStorageFileStream(
                "task.txt",
                FileMode.Create,
                store))
            using (var writer = new StreamWriter(stream))
            {
                foreach (TaskData task in tasks) 
                {
                    writer.WriteLine(
                    task.Name + "|" +
                    task.Type + "|" +
                    task.Difficulty + "|" +
                    task.Description + "|" +
                    task.XP + "|" +
                    task.Gold + "|" +
                    task.Repeatable + "|" +
                    task.Status);
                }
            }
        }

        /* Add and Remove Task */

        public static void Remove_Task(List<TaskData> tasks, int index) 
        {
            tasks.RemoveAt(index);
            Save_Tasks(tasks);
        }
        public static void Complete_Task(List<TaskData> tasks, int index) 
        {
            TaskData task = tasks[index];
            UserData user = Load_User();
            int maxXP = UserData.Level_Limit(user);
            user.XP += task.XP;
            user.Gold += task.Gold;
            if (!task.Repeatable) 
            {
                Remove_Task(tasks, index);
            }
            UserData.Level_Up(user, maxXP);
            Save_User(user);
            Save_Tasks(tasks);
        }

        /* Shop Items data */

        public static bool Items_Exists()
        {
            var store = IsolatedStorageFile.GetUserStoreForApplication();
            return store.FileExists("items.txt");
        }

        public static void Save_Items(List<ShopItem> shopItems)
        {
            using (var store = IsolatedStorageFile.GetUserStoreForApplication())
            using (var stream = new IsolatedStorageFileStream(
                "items.txt",
                FileMode.Create,
                store))
            using (var writer = new StreamWriter(stream))
            {
                foreach (ShopItem shopItem in shopItems)
                {
                    writer.WriteLine(
                    shopItem.Name + "|" +
                    shopItem.Type + "|" +
                    shopItem.Path + "|" +
                    shopItem.Description + "|" +
                    shopItem.Cost + "|" +
                    shopItem.Repeatable);
                }
            }
        }

        public static List<ShopItem> Load_Items()
        {
            List<ShopItem> shopItems = new List<ShopItem>();
            using (var store = IsolatedStorageFile.GetUserStoreForApplication())
            using (var stream = new IsolatedStorageFileStream(
                "items.txt",
                FileMode.Open,
                store))
            using (var reader = new StreamReader(stream))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    string[] parts = line.Split('|');

                    ShopItem shopItem = new ShopItem
                    {
                        Name = parts[0],
                        Type = parts[1],
                        Path = parts[2],
                        Description = parts[3],
                        Cost = int.Parse(parts[4]),
                        Repeatable = bool.Parse(parts[5]),
                    };
                    shopItems.Add(shopItem);
                }
                return shopItems;
            }
        }

        public static void Buy_Item(List<ShopItem> shopItems, int index)
        {
            ShopItem shopItem = shopItems[index];
            UserData user = Load_User();
            List<ShopItem> inventory = Load_Inventory();
            if (user.Gold >= shopItem.Cost)
            {
                user.Gold -= shopItem.Cost;
                inventory.Add(shopItems[index]);
                if (!shopItem.Repeatable)
                {
                    shopItems.RemoveAt(index);
                    Save_Items(shopItems);
                };
            }
            else {
                MessageBox.Show("You don't have enough gold!");
            }
            Save_User(user);
            Save_Inventory(inventory);
            Save_Items(shopItems);
        }

        /* Inventory Data */
        public static void Save_Inventory(List<ShopItem> inventory)
        {
            using (var store = IsolatedStorageFile.GetUserStoreForApplication())
            using (var stream = new IsolatedStorageFileStream(
                "inventory.txt",
                FileMode.Create,
                store))
            using (var writer = new StreamWriter(stream))
            {
                foreach (ShopItem shopItem in inventory)
                {
                    writer.WriteLine(
                    shopItem.Name + "|" +
                    shopItem.Type + "|" +
                    shopItem.Path + "|" +
                    shopItem.Description + "|" +
                    shopItem.Cost + "|" +
                    shopItem.Repeatable);
                }
            }
        }

        public static List<ShopItem> Load_Inventory()
        {
            List<ShopItem> inventory = new List<ShopItem>();
            using (var store = IsolatedStorageFile.GetUserStoreForApplication())
            using (var stream = new IsolatedStorageFileStream(
                "inventory.txt",
                FileMode.Open,
                store))
            using (var reader = new StreamReader(stream))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    string[] parts = line.Split('|');

                    ShopItem shopItem = new ShopItem
                    {
                        Name = parts[0],
                        Type = parts[1],
                        Path = parts[2],
                        Description = parts[3],
                        Cost = int.Parse(parts[4]),
                        Repeatable = bool.Parse(parts[5]),
                    };
                    inventory.Add(shopItem);
                }
                return inventory;
            }
        }
    }
}
