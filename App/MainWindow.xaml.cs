using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace App
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Grid[] containers;
        private RBTree tree;
        private Node[] rows;
        private int page;
        private const int pageSize = 15;

        public MainWindow()
        {
            InitializeComponent();
            containers = new Grid[] {SearchContainer, InsertContainer, DeleteContainer, UpdateContainer, GenerateContainer, FileContainer};
            tree = new RBTree();
            rows = new Node[0];
        }

        #region Nav Buttons
        private void NavSearch_Click(object sender, RoutedEventArgs e)
        {
            foreach (Grid container in containers)
            {
                if (container != SearchContainer)
                {
                    container.Visibility = Visibility.Collapsed;
                }
                else
                {
                    container.Visibility = Visibility.Visible;
                }
            }
        }

        private void NavInsert_Click(object sender, RoutedEventArgs e)
        {
            foreach (Grid container in containers)
            {
                if (container != InsertContainer)
                {
                    container.Visibility = Visibility.Collapsed;
                }
                else
                {
                    container.Visibility = Visibility.Visible;
                }
            }
        }

        private void NavDelete_Click(object sender, RoutedEventArgs e)
        {
            foreach (Grid container in containers)
            {
                if (container != DeleteContainer)
                {
                    container.Visibility = Visibility.Collapsed;
                }
                else
                {
                    container.Visibility = Visibility.Visible;
                }
            }
        }

        private void NavUpdate_Click(object sender, RoutedEventArgs e)
        {
            foreach (Grid container in containers)
            {
                if (container != UpdateContainer)
                {
                    container.Visibility = Visibility.Collapsed;
                }
                else
                {
                    container.Visibility = Visibility.Visible;
                }
            }
        }

        private void NavGenerate_Click(object sender, RoutedEventArgs e)
        {
            foreach (Grid container in containers)
            {
                if (container != GenerateContainer)
                {
                    container.Visibility = Visibility.Collapsed;
                }
                else
                {
                    container.Visibility = Visibility.Visible;
                }
            }
        }

        private void NavFile_Click(object sender, RoutedEventArgs e)
        {
            foreach (Grid container in containers)
            {
                if (container != FileContainer)
                {
                    container.Visibility = Visibility.Collapsed;
                }
                else
                {
                    container.Visibility = Visibility.Visible;
                }
            }
        }
        #endregion

        #region Input Placeholders
        private void ID_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (textBox.Text == "")
            {
                textBox.Text = "ID";
                textBox.Foreground = Brushes.Gray;
            }
        }

        private void ID_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (textBox.Foreground == Brushes.Gray)
            {
                textBox.Text = "";
                textBox.Foreground = Brushes.Black;
            }
        }

        private void Name_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (textBox.Text == "")
            {
                textBox.Text = "Name";
                textBox.Foreground = Brushes.Gray;
            }
        }

        private void Name_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (textBox.Foreground == Brushes.Gray)
            {
                textBox.Text = "";
                textBox.Foreground = Brushes.Black;
            }
        }

        private void Surname_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (textBox.Text == "")
            {
                textBox.Text = "Surname";
                textBox.Foreground = Brushes.Gray;
            }
        }

        private void Surname_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (textBox.Foreground == Brushes.Gray)
            {
                textBox.Text = "";
                textBox.Foreground = Brushes.Black;
            }
        }

        private void Birthyear_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (textBox.Text == "")
            {
                textBox.Text = "Birth year";
                textBox.Foreground = Brushes.Gray;
            }
        }

        private void Birthyear_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (textBox.Foreground == Brushes.Gray)
            {
                textBox.Text = "";
                textBox.Foreground = Brushes.Black;
            }
        }

        private void N_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (textBox.Text == "")
            {
                textBox.Text = "Number of records";
                textBox.Foreground = Brushes.Gray;
            }
        }

        private void N_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (textBox.Foreground == Brushes.Gray)
            {
                textBox.Text = "";
                textBox.Foreground = Brushes.Black;
            }
        }
        #endregion

        #region Data Validation
        private int ValidateID(string data)
        {
            int ID;

            try
            {
                ID = int.Parse(data);
            }
            catch (FormatException)
            {
                return 1;
            }
            catch (OverflowException) 
            {
                return 2; 
            }

            if (ID <= 0)
            {
                return 3;
            }

            return 0;
        }

        private int ValidateYear(string data)
        {
            int year;

            try
            {
                year = int.Parse(data);
            }
            catch (FormatException)
            {
                return 1;
            }
            catch (OverflowException)
            {
                return 2;
            }

            if (year <= 0)
            {
                return 3;
            }

            return 0;
        }

        private int ValidateN(string data)
        {
            int N;

            try
            {
                N = int.Parse(data);
            }
            catch (FormatException)
            {
                return 1;
            }
            catch (OverflowException)
            {
                return 2;
            }

            if (N <= 0)
            {
                return 3;
            }

            return 0;
        }
        #endregion

        #region Button Click Handlers
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Grid container = button.Parent as Grid;

            int k = 0;
            string data = "";
            foreach (var child in container.Children)
            {
                if (child is TextBox)
                {
                    TextBox textBox = child as TextBox;
                    data = textBox.Text;
                }
            }


            SearchLabel.Content = "";
            int ID = -1;
            switch (ValidateID(data))
            {
                case 0:
                    ID = int.Parse(data);
                    break;
                case 1:
                    SearchLabel.Content = "Incorrect ID format.";
                    return;
                case 2:
                    SearchLabel.Content = "ID is too big.";
                    return;
                case 3:
                    SearchLabel.Content = "ID must be positive.";
                    return;
            }

            Node result;
            int comparisons;
            (result, comparisons) = tree.Search(ID);
            if (result == null)
            {
                SearchLabel.Content = "Couldn't find record.";
            }
            else
            {
                Node[] nodes = new Node[1] { result };
                UpdateTable(nodes);
                SearchButton.Visibility = Visibility.Collapsed;
                ReturnButton.Visibility = Visibility.Visible;
                SearchLabel.Foreground = Brushes.White;
                SearchLabel.Content = String.Format("{0} comparisons", comparisons);
            }
        }

        private void Return_Click(object sender, RoutedEventArgs e)
        {
            UpdateTable(rows);
            SearchButton.Visibility = Visibility.Visible;
            ReturnButton.Visibility = Visibility.Collapsed;
            SearchLabel.Foreground = Brushes.Red;
            SearchLabel.Content = "";
        }

        private void Insert_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Grid container = button.Parent as Grid;

            int k = 0;
            string[] data = new string[4];
            foreach (var child in container.Children)
            {
                if (child is TextBox)
                {
                    TextBox textBox = child as TextBox;
                    data[k++] = textBox.Text;
                }
            }


            InsertLabel.Content = "";
            int ID = -1;
            switch (ValidateID(data[0]))
            {
                case 0:
                    ID = int.Parse(data[0]);
                    break;
                case 1:
                    InsertLabel.Content = "Incorrect ID format.";
                    return;
                case 2:
                    InsertLabel.Content = "ID is too big.";
                    return;
                case 3:
                    InsertLabel.Content = "ID must be positive.";
                    return;
            }

            if (tree.Search(ID).Item1 != null)
            {
                InsertLabel.Content = "ID must be unique.";
                return;
            }

            int year = -1;
            switch (ValidateYear(data[3]))
            {
                case 0:
                    year = int.Parse(data[3]);
                    break;
                case 1:
                    InsertLabel.Content = "Incorrect Year format.";
                    return;
                case 2:
                    InsertLabel.Content = "Year is too big.";
                    return;
                case 3:
                    InsertLabel.Content = "Year must be positive.";
                    return;
            }

            string name = data[1];
            string surname = data[2];

            tree.Insert(new Node(ID, name, surname, year));
            rows = tree.Traverse();
            UpdateTable(rows);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Grid container = button.Parent as Grid;

            int k = 0;
            string data = "";
            foreach (var child in container.Children)
            {
                if (child is TextBox)
                {
                    TextBox textBox = child as TextBox;
                    data = textBox.Text;
                }
            }


            DeleteLabel.Content = "";
            int ID = -1;
            switch (ValidateID(data))
            {
                case 0:
                    ID = int.Parse(data);
                    break;
                case 1:
                    DeleteLabel.Content = "Incorrect ID format.";
                    return;
                case 2:
                    DeleteLabel.Content = "ID is too big.";
                    return;
                case 3:
                    DeleteLabel.Content = "ID must be positive.";
                    return;
            }

            if (tree.Remove(ID) == true)
            {
                rows = tree.Traverse();
                UpdateTable(rows);
            }
            else
            {
                DeleteLabel.Content = "Row doesn't exist.";
            }
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Grid container = button.Parent as Grid;

            int k = 0;
            string[] data = new string[4];
            foreach (var child in container.Children)
            {
                if (child is TextBox)
                {
                    TextBox textBox = child as TextBox;
                    data[k++] = textBox.Text;
                }
            }


            UpdateLabel.Content = "";
            int ID = -1;
            switch (ValidateID(data[0]))
            {
                case 0:
                    ID = int.Parse(data[0]);
                    break;
                case 1:
                    UpdateLabel.Content = "Incorrect ID format.";
                    return;
                case 2:
                    UpdateLabel.Content = "ID is too big.";
                    return;
                case 3:
                    UpdateLabel.Content = "ID must be positive.";
                    return;
            }

            int year = -1;
            switch (ValidateYear(data[3]))
            {
                case 0:
                    year = int.Parse(data[3]);
                    break;
                case 1:
                    UpdateLabel.Content = "Incorrect Year format.";
                    return;
                case 2:
                    UpdateLabel.Content = "Year is too big.";
                    return;
                case 3:
                    UpdateLabel.Content = "Year must be positive.";
                    return;
            }

            string name = data[1];
            string surname = data[2];

            Node row = tree.Search(ID).Item1;
            if (row != null)
            {
                row.name = name;
                row.surname = surname;
                row.birthyear = year;
                rows = tree.Traverse();
                UpdateTable(rows);
            }
            else
            {
                UpdateLabel.Content = "Row doesn't exist.";
            }
        }

        private void Generate_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Grid container = button.Parent as Grid;

            int k = 0;
            string data = "";
            foreach (var child in container.Children)
            {
                if (child is TextBox)
                {
                    TextBox textBox = child as TextBox;
                    data = textBox.Text;
                }
            }


            GenerateLabel.Content = "";
            int N = -1;
            switch (ValidateN(data))
            {
                case 0:
                    N = int.Parse(data);
                    break;
                case 1:
                    GenerateLabel.Content = "Incorrect N format.";
                    return;
                case 2:
                    GenerateLabel.Content = "N is too big.";
                    return;
                case 3:
                    GenerateLabel.Content = "N must be positive.";
                    return;
            }

            int ID = 1;
            string[] firstNames = File.ReadAllLines("first-names.txt");
            string[] lastNames = File.ReadAllLines("last-names.txt");
            Random random = new Random();
            for (int i = 0; i < N; i++)
            {
                while (tree.Search(ID).Item1 != null) ID++;
                string firstName = firstNames[random.Next(firstNames.Length)];
                while (firstName.Length > 15) firstName = firstNames[random.Next(firstNames.Length)];
                string lastName = lastNames[random.Next(lastNames.Length)];
                while (lastName.Length > 15) lastName = lastNames[random.Next(lastNames.Length)];
                int year = random.Next(1500, 2024);

                StringBuilder sb = new StringBuilder(lastName.ToLower());
                sb[0] = (char)(sb[0] - 'a' + 'A');
                lastName = sb.ToString();

                tree.Insert(new Node(ID, firstName, lastName, year));
            }
            rows = tree.Traverse();
            UpdateTable(rows);
        }

        private void Load_Click(object sender, RoutedEventArgs e)
        {
            FileLabel.Content = "";
            if (!File.Exists("data.bin"))
            {
                FileLabel.Content = "There is no saved data.";
                return;
            }

            BinaryReader file = new BinaryReader(File.Open("data.bin", FileMode.Open));
            tree = new RBTree();
            
            while (file.PeekChar() != -1)
            {
                int ID = file.ReadInt32();
                string name = file.ReadString();
                string surname = file.ReadString();
                int year = file.ReadInt32();
                
                Node node = new Node(ID, name, surname, year);
                tree.Insert(node);
            }
            file.Close();

            rows = tree.Traverse();
            UpdateTable(rows);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            FileLabel.Content = "";
            BinaryWriter file = new BinaryWriter(File.Open("data.bin", FileMode.Create));

            foreach (Node row in rows)
            {
                file.Write(Convert.ToInt32(row.id));
                file.Write(row.name);
                file.Write(row.surname);
                file.Write(Convert.ToInt32(row.birthyear));
            }

            file.Close();
        }

        private void Prev_Click(object sender, RoutedEventArgs e)
        {
            Grid table = DBTable;
            page--;

            for (int i = page * pageSize; i < Math.Min(rows.Length, (page + 1) * pageSize); i++)
            {
                Label ID = GetTableElement(table, i + 1 - page * pageSize, 0);
                Label name = GetTableElement(table, i + 1 - page * pageSize, 1);
                Label surname = GetTableElement(table, i + 1 - page * pageSize, 2);
                Label year = GetTableElement(table, i + 1 - page * pageSize, 3);
                Node row = rows[i];

                ID.Content = Convert.ToString(row.id);
                name.Content = row.name;
                surname.Content = row.surname;
                year.Content = Convert.ToString(row.birthyear);
            }

            NextButton.Visibility = Visibility.Visible;
            if (page == 0)
            {
                PrevButton.Visibility = Visibility.Collapsed;
            }
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            Grid table = DBTable;
            page++;

            int k = 0;
            for (int i = page * pageSize; i < Math.Min(rows.Length, (page + 1) * pageSize); i++)
            {
                Label ID = GetTableElement(table, i + 1 - page * pageSize, 0);
                Label name = GetTableElement(table, i + 1 - page * pageSize, 1);
                Label surname = GetTableElement(table, i + 1 - page * pageSize, 2);
                Label year = GetTableElement(table, i + 1 - page * pageSize, 3);
                Node row = rows[i];

                ID.Content = Convert.ToString(row.id);
                name.Content = row.name;
                surname.Content = row.surname;
                year.Content = Convert.ToString(row.birthyear);

                k++;
            }

            // Clean previous
            for (; k < pageSize; k++)
            {
                Label ID = GetTableElement(table, k + 1, 0);
                Label name = GetTableElement(table, k + 1, 1);
                Label surname = GetTableElement(table, k + 1, 2);
                Label year = GetTableElement(table, k + 1, 3);

                ID.Content = "";
                name.Content = "";
                surname.Content = "";
                year.Content = "";
            }

            PrevButton.Visibility = Visibility.Visible;
            if (rows.Length <= (page + 1) * pageSize)
            {
                NextButton.Visibility = Visibility.Collapsed;
            }
        }
        #endregion

        private void UpdateTable(Node[] data)
        {
            Grid table = DBTable;
            page = 0;

            for (int i = 0; i < Math.Min(data.Length, pageSize); i++)
            {
                Label ID = GetTableElement(table, i + 1, 0);
                Label name = GetTableElement(table, i + 1, 1);
                Label surname = GetTableElement(table, i + 1, 2);
                Label year = GetTableElement(table, i + 1, 3);
                Node row = data[i];

                ID.Content = Convert.ToString(row.id);
                name.Content = row.name;
                surname.Content = row.surname;
                year.Content = Convert.ToString(row.birthyear);
            }

            // Clean previous
            for (int i = data.Length; i < pageSize; i++)
            {
                Label ID = GetTableElement(table, i + 1, 0);
                Label name = GetTableElement(table, i + 1, 1);
                Label surname = GetTableElement(table, i + 1, 2);
                Label year = GetTableElement(table, i + 1, 3);

                ID.Content = "";
                name.Content = "";
                surname.Content = "";
                year.Content = "";
            }

            PrevButton.Visibility = Visibility.Collapsed;
            if (pageSize < data.Length)
            {
                NextButton.Visibility = Visibility.Visible;
            }
        }

        private Label GetTableElement(Grid grid, int row, int column)
        {
            
            foreach (UIElement child in grid.Children)
            {
                if (Grid.GetRow(child) == row && Grid.GetColumn(child) == column)
                {
                    return child as Label;
                }
            }
            return null; 
        }
    }
}