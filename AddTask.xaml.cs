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
    public partial class AddTask : PhoneApplicationPage
    {
        public AddTask()
        {
            InitializeComponent();
        }

        private void Submit_Click(Object sender, EventArgs e)
        {
            string name = Task_Name.Text;
            string type = Select_Type();
            string difficulty = Select_Difficulty();
            string description = Task_Description.Text;
            int xp = Select_XP();
            int gold = Select_Gold();
            bool repeatable = Select_Repeatability();
            TaskData task = new TaskData();
            task.Name = name;
            task.Type = type;
            task.Difficulty = difficulty;
            task.Description = description;
            task.XP = xp;
            task.Gold = gold;
            task.Repeatable = repeatable;
            task.Status = false;
            List<TaskData> tasks;
            if (SaveManager.Task_Exists())
            {
                tasks = SaveManager.Load_Tasks();
            }
            else
            {
                tasks = new List<TaskData>();
            }
            tasks.Add(task);
            SaveManager.Save_Tasks(tasks);
            MessageBox.Show("The task " + task.Name + " was created!");
            NavigationService.Navigate(new Uri("/MainPage.xaml", UriKind.Relative));
        }

        private void Cancel_Task_Click(Object sender, EventArgs e)
        { 
            NavigationService.Navigate(new Uri("/MainPage.xaml", UriKind.Relative));
        }


        private string Select_Difficulty() 
        {
            if (EasyButton.IsChecked == true)
            {
                return "Easy";
            }
            else if (NormalButton.IsChecked == true)
            {
                return "Normal";
            }
            else {
                return "Hard";
            }
        }
        private string Select_Type()
        {
            if (StudyButton.IsChecked == true)
            {
                return "/Icons/TaskIcons/student-bold.png";
            }
            else if (SportsButton.IsChecked == true)
            {
                return "/Icons/TaskIcons/dumbell.png";
            }
            else if (ReadButton.IsChecked == true)
            {
                return "/Icons/TaskIcons/book.png";
            }
            else if (CookButton.IsChecked == true)
            {
                return "/Icons/TaskIcons/cook.png";
            }
            else if (SocialButton.IsChecked == true) 
            {
                return "/Icons/TaskIcons/people.png";
            }
            else
            {
                return "/Icons/TaskIcons/clean.png";
            }
        }

        private int Select_XP() 
        {
            if (EasyButton.IsChecked == true) {
                return 10;
            }
            else if (NormalButton.IsChecked == true)
            {
                return 30;
            }
            else {
                return 50;
            }
        }

        private int Select_Gold() 
        { 
            if (EasyButton.IsChecked == true) {
                return 5;
            }
            else if (NormalButton.IsChecked == true)
            {
                return 10;
            }
            else {
                return 15;
            }
        }

        private bool Select_Repeatability() 
        {
            if (YesButton.IsChecked == true)
            {
                return true;
            }
            else 
            {
                return false;
            }
        }
    }
}