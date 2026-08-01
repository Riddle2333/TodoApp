using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TodoApp.Models;
using TodoApp.Services;
using TodoApp.ViewModels;


namespace TodoApp
{

    public partial class MainWindow : Window
    {

        public MainViewModel ViewModel { get; set; }

        private StorageService storage = new StorageService();


        private void Task_PropertyChanged(object? sender,System.ComponentModel.PropertyChangedEventArgs e)
        {

            SaveTasks();

        }

        public MainWindow()
        {

            InitializeComponent();


            ViewModel = new MainViewModel();


            DataContext = ViewModel;


            LoadTasks();

        }



        //启动时读取任务
        private void LoadTasks()
        {

            List<TaskItem> tasks = storage.Load();


            foreach (TaskItem task in tasks)
            {

                ViewModel.Tasks.Add(task);


                task.PropertyChanged += Task_PropertyChanged;

            }

        }




        //添加任务
        private void AddTask(object sender, RoutedEventArgs e)
        {

            string task = TaskInput.Text.Trim();


            if (task != "")
            {

                TaskItem item = new TaskItem
                {
                    Title = task,
                    IsCompleted = false
                };


                item.PropertyChanged += Task_PropertyChanged;


                ViewModel.Tasks.Add(item);


                SaveTasks();


                TaskInput.Text = "";

            }

        }




        //删除任务
        private void Delete_Click(object sender, RoutedEventArgs e)
        {

            if (sender is Button button)
            {

                if (button.DataContext is TaskItem item)
                {

                    ViewModel.Tasks.Remove(item);

                    SaveTasks();

                }

            }

        }




        //保存任务
        private void SaveTasks()
        {

            storage.Save(
                ViewModel.Tasks.ToList()
            );

        }

        //拖动窗口
        private void Window_MouseLeftButtonDown(object sender,MouseButtonEventArgs e)
        {
            DragMove();
        }

        //关闭窗口
        private void Close_Click(object sender,RoutedEventArgs e)
        {
            Close();
        }


    }

}