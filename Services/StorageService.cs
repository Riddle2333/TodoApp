using System.Text.Json;
using TodoApp.Models;
using System.IO;


namespace TodoApp.Services
{

    public class StorageService
    {

        private string filePath = "todo.json";



        public void Save(List<TaskItem> tasks)
        {

            string json =JsonSerializer.Serialize(tasks);


            File.WriteAllText(
            filePath,
            json
            );


        }

        public List<TaskItem> Load()
        {

            if (!File.Exists(filePath))
            {
                return new List<TaskItem>();
            }


            string json = File.ReadAllText(filePath);


            return JsonSerializer.Deserialize<List<TaskItem>>(json)
           ?? new List<TaskItem>();

        }


    }

}