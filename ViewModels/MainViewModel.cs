using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.ObjectModel;
using TodoApp.Models;


namespace TodoApp.ViewModels
{

    public class MainViewModel
    {


        public ObservableCollection<TaskItem> Tasks
        {
            get;
            set;
        }



        public MainViewModel()
        {

            Tasks =
            new ObservableCollection<TaskItem>();

        }


    }

}