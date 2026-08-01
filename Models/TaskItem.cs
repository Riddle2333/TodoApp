using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel;
using System.Windows.Input;


namespace TodoApp.Models
{

    public class TaskItem : INotifyPropertyChanged
    {


        private string title = "";


        private bool isCompleted;


        public string Title
        {
            get
            {
                return title;
            }

            set
            {
                title = value;

                OnPropertyChanged(nameof(Title));
            }
        }



        public bool IsCompleted
        {
            get
            {
                return isCompleted;
            }

            set
            {
                isCompleted = value;

                OnPropertyChanged(nameof(IsCompleted));
            }
        }



        public event PropertyChangedEventHandler?
        PropertyChanged;



        protected void OnPropertyChanged(string name)
        {

            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(name)
            );

        }


    }

}
