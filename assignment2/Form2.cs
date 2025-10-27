using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ToDoListLibrary;

namespace assignment2
{
    public partial class Form2 : Form
    {
        private TaskManager manager = new TaskManager();
        private List<TaskItem> displayedTasks = new List<TaskItem>();
        public Form2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e) {}

        private void label3_Click(object sender, EventArgs e) {}

        private void label2_Click(object sender, EventArgs e) {}

        private void label4_Click(object sender, EventArgs e) {}

        private void label5_Click(object sender, EventArgs e) {}

        private void label6_Click(object sender, EventArgs e){}

        private void textBox1_TextChanged(object sender, EventArgs e){}

        private void textBox2_TextChanged(object sender, EventArgs e){}

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e){}

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void RefreshList()
        {
            displayedTasks.Clear();
            listBox1.Items.Clear();
            string filter = comboBox1.Text;
            foreach (var task in manager.GetAllTasks())
            {
                bool include = filter == "All" ||
                               (filter == "Completed" && task.IsCompleted) ||
                               (filter == "Pending" && !task.IsCompleted);
                if (include)
                {
                    displayedTasks.Add(task);
                    string status = task.IsCompleted ? "Completed" : "Pending";
                    string displayText = $"{task.Title} - {task.Description} - {status} - {task.DueDate}";
                    listBox1.Items.Add(displayText);
                }
            }
        }

        private void ClearInputs()
        {
            textBox1.Clear();
            textBox2.Clear();
            dateTimePicker1.Value = DateTime.Now;
            comboBox1.SelectedIndex = 0;  
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter a title!");
                return;
            }
            TaskItem newTask = new TaskItem
            {
                Title = textBox1.Text,
                Description = textBox2.Text,
                DueDate = dateTimePicker1.Value,
                IsCompleted = comboBox1.Text == "Completed"
            };
            manager.AddTask(newTask);
            RefreshList();
            ClearInputs();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Select a task to update!");
                return;
            }
            TaskItem selectedTask = displayedTasks[listBox1.SelectedIndex];
            TaskItem updatedTask = new TaskItem
            {
                Title = textBox1.Text,
                Description = textBox2.Text,
                DueDate = dateTimePicker1.Value,
                IsCompleted = comboBox1.Text == "Completed"
            };
            manager.UpdateTask(selectedTask.TaskID, updatedTask);
            RefreshList();
            ClearInputs();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Select a task to delete!");
                return;
            }
            TaskItem selectedTask = displayedTasks[listBox1.SelectedIndex];
            manager.DeleteTask(selectedTask.TaskID);
            RefreshList();
            ClearInputs();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Select a task to mark completed!");
                return;
            }
            TaskItem selectedTask = displayedTasks[listBox1.SelectedIndex];
            manager.MarkAsCompleted(selectedTask.TaskID);
            RefreshList();

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                TaskItem selectedTask = displayedTasks[listBox1.SelectedIndex];
                textBox1.Text = selectedTask.Title;
                textBox2.Text = selectedTask.Description;
                dateTimePicker1.Value = selectedTask.DueDate;
                comboBox1.Text = selectedTask.IsCompleted ? "Completed" : "Pending";
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Pending");
            comboBox1.Items.Add("Completed");
            comboBox1.Items.Add("All");
            comboBox1.SelectedIndex = 2;
        }
    }
}
