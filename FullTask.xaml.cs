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
    public partial class FullTask : PhoneApplicationPage
    {
        public FullTask()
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
                List<TaskData> tasks = SaveManager.Load_Tasks();
                TaskData task = tasks[index];
                DataContext = task;
            }
           
        }

        private void Complete_Task_Click(object sender, EventArgs e)
        {
            int index = int.Parse(NavigationContext.QueryString["index"]);
            
            try{
                List<TaskData> tasks = SaveManager.Load_Tasks();
                SaveManager.Complete_Task(tasks, index);
                MessageBox.Show("Task completed, congratulations!");
            }
            catch 
            {
                MessageBox.Show("Error, could not complete task!");
            }

            
            NavigationService.Navigate(new Uri("/MainPage.xaml", UriKind.Relative));
        }

        private void Remve_task_Click(object sender, EventArgs e)
        {
            string value;
            if (NavigationContext.QueryString.TryGetValue("index", out value))
            {
                int index = int.Parse(value);
                List<TaskData> tasks = SaveManager.Load_Tasks();
                SaveManager.Remove_Task(tasks, index);
                MessageBox.Show("Task deleted!");
            }
            else
            {
                MessageBox.Show("Error, could not delete task!");
            }
            NavigationService.Navigate(new Uri("/MainPage.xaml", UriKind.Relative));
        }

        private void Cancel_BUtton_Click(object sender, EventArgs e)
        {
            NavigationService.Navigate(new Uri("/MainPage.xaml", UriKind.Relative));
        }

        
    }
}