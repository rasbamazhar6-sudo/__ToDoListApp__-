namespace ToDoListLibrary
{
    public class TaskItem
    {
        public int TaskID;
        public string Title;
        public string Description;
        public DateTime DueDate;
        public bool IsCompleted;

        public void MarkCompleted()
        {
            IsCompleted = true;
        }
        public override string ToString()
        {
            return $"{Title} - {(IsCompleted ? "Done" : "Pending")}";
        }

    }


    public class TaskManager
    {
        private List<TaskItem> tasks = new List<TaskItem>();
        private int nextID = 1;

        public List<TaskItem> GetAllTasks()
        {
            return tasks;
        }

        public void AddTask(TaskItem task)
        {
            task.TaskID = nextID;
            nextID++;
            tasks.Add(task);
        }

        public bool UpdateTask(int id, TaskItem updatedTask)
        {
            for (int i = 0; i < tasks.Count; i++)
            {
                if (tasks[i].TaskID == id)
                {
                    updatedTask.TaskID = id;
                    tasks[i] = updatedTask;
                    return true;
                }
            }
            return false;
        }

        public bool DeleteTask(int id)
        {
            for (int i = 0; i < tasks.Count; i++)
            {
                if (tasks[i].TaskID == id)
                {
                    tasks.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        public bool MarkAsCompleted(int id)
        {
            for (int i = 0; i < tasks.Count; i++)
            {
                if (tasks[i].TaskID == id)
                {
                    tasks[i].MarkCompleted();
                    return true;
                }
            }
            return false;
        }
    }
}
