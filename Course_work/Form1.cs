using System.Globalization; // для роботи з числами (крапка/кома)
using Microsoft.VisualBasic; // для роботи з числами (крапка/кома)

namespace Course_work // простір імен проєкту
{
    public partial class Form1 : Form // головна форма
    {
        // ======================= Класи всередині того ж файлу =======================
        public class PC // клас ПК
        {
            public int Id { get; set; } // ID
            public string Model { get; set; } // модель
            public string Manufacturer { get; set; } // виробник
            public string Case { get; set; } // корпус
            public int RAM { get; set; } // оперативка
            public int Disk { get; set; } // диск
            public int Cores { get; set; } // ядра
            public double Price { get; set; } // ціна
            public bool InStock { get; set; } // наявність

            public PC(int id, string model, string manufacturer, string pcCase,
                int ram, int disk, int cores, double price, bool inStock)
            {
                Id = id; // присвоєння ID
                Model = model; // модель
                Manufacturer = manufacturer; // виробник
                Case = pcCase; // корпус
                RAM = ram; // RAM
                Disk = disk; // диск
                Cores = cores; // ядра
                Price = price; // ціна
                InStock = inStock; // наявність
            }

            public string GetGift() => Price > 20000 ? "Подарунок: флешка 16ГБ" : string.Empty; // подарунок тільки якщо ціна > 20000

            public override string ToString() => Model; // що показувати в ComboBox
        }

        public class Laptop // клас ноутбука
        {
            public int Id { get; set; } // ID
            public string Manufacturer { get; set; } // виробник
            public double Screen { get; set; } // діагональ
            public int RAM { get; set; } // RAM
            public int Disk { get; set; } // диск
            public int Cores { get; set; } // ядра
            public double Price { get; set; } // ціна
            public bool InStock { get; set; } // наявність

            // конструктор
            public Laptop(int id, string manufacturer, double screen,
                int ram, int disk, int cores, double price, bool inStock)
            {
                Id = id;
                Manufacturer = manufacturer;
                Screen = screen;
                RAM = ram;
                Disk = disk;
                Cores = cores;
                Price = price;
                InStock = inStock;
            }

            public override string ToString() => Manufacturer; // відображення в списку
        }
        // ============================================================================

        LinkedList<PC> pcs = new(); // список ПК
        LinkedList<Laptop> laptops = new(); // список ноутбуків
        LinkedList<string> cart = new(); // кошик
        private object currentItem = null; // поточний вибраний товар

        public Form1()
        {
            InitializeComponent(); // ініціалізація форми
            ApplyStyles(); // стилі
            LoadData(); // завантаження даних
            FillComboBoxes(); // заповнення списків
        }

        void ApplyStyles()
        {
            Font defaultFont = new Font("Segoe UI", 10); // стандартний шрифт
            ForeColor = Color.Black; // колір тексту            

            foreach (Control c in Controls) // для кожного елемента форми
                c.Font = defaultFont; // застосувати шрифт
        }

        void LoadData()
        {
            pcs.Clear(); // очистити список ПК
            laptops.Clear(); // очистити список ноутів

            if (File.Exists("PK.txt")) // якщо файл існує
            {
                foreach (var line in File.ReadAllLines("PK.txt").Skip(1)) // читаємо без заголовка
                {
                    var p = line.Split('|'); // розділяємо рядок
                    pcs.AddLast(new PC(int.Parse(p[0]), p[1], p[2], p[3], // додаємо ПК
                        int.Parse(p[4]), int.Parse(p[5]), int.Parse(p[6]),
                        double.Parse(p[7], CultureInfo.InvariantCulture), bool.Parse(p[8])));
                }
            }

            if (File.Exists("Laptops.txt")) // якщо файл ноутів існує
            {
                foreach (var line in File.ReadAllLines("Laptops.txt").Skip(1))
                {
                    var p = line.Split('|');
                    laptops.AddLast(new Laptop(int.Parse(p[0]), p[1],
                        double.Parse(p[2], CultureInfo.InvariantCulture),
                        int.Parse(p[3]), int.Parse(p[4]),
                        int.Parse(p[5]), double.Parse(p[6]), bool.Parse(p[7])));
                }
            }
        }

        void FillComboBoxes()
        {
            comboBox1.DataSource = pcs.ToList(); // ПК у список
            comboBox1.SelectedIndex = -1; // нічого не вибрано

            comboBox2.DataSource = laptops.ToList(); // ноутбуки
            comboBox2.SelectedIndex = -1;

            comboBox3.Items.Clear(); // очистка знижок
            comboBox3.Items.Add("5"); // 5%
            comboBox3.Items.Add("10"); // 10%
            comboBox3.SelectedIndex = -1;
        }

        // =================== Вибір ПК/Ноутбука ===================
        private void ComboBoxPC_Selected(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is PC pc) // якщо вибрали ПК
            {
                currentItem = pc; // запам'ятали
                DisplayItem(pc); // показати
            }
            else
            {
                currentItem = null; // нічого
                listBox1.Items.Clear(); // очистити
            }
        }

        private void ComboBoxLaptop_Selected(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem is Laptop l) // якщо ноут
            {
                currentItem = l;
                DisplayItem(l);
            }
            else
            {
                currentItem = null;
                listBox1.Items.Clear();
            }
        }

        private void DisplayItem(object item)
        {
            listBox1.Items.Clear(); // очистка
            double price = 0; // змінна ціни
            if (item is PC pc) // якщо ПК
            {
                listBox1.Items.Add($"ПК: {pc.Model}");
                listBox1.Items.Add($"Виробник: {pc.Manufacturer}");
                listBox1.Items.Add($"Корпус: {pc.Case}");
                listBox1.Items.Add($"RAM: {pc.RAM} ГБ");
                listBox1.Items.Add($"Диск: {pc.Disk} ГБ");
                listBox1.Items.Add($"Ядра: {pc.Cores}");
                price = pc.Price; // беремо ціну
                listBox1.Items.Add($"Ціна: {price} грн");
                listBox1.Items.Add($"Наявність: {(pc.InStock ? "Так" : "Ні")}");
                if (!string.IsNullOrEmpty(pc.GetGift())) // якщо є подарунок
                    listBox1.Items.Add(pc.GetGift());
            }
            else if (item is Laptop l) // якщо ноут
            {
                listBox1.Items.Add($"Ноутбук: {l.Manufacturer}");
                listBox1.Items.Add($"Екран: {l.Screen}\"");
                listBox1.Items.Add($"RAM: {l.RAM} ГБ");
                listBox1.Items.Add($"Диск: {l.Disk} ГБ");
                listBox1.Items.Add($"Ядра: {l.Cores}");
                price = l.Price;
                listBox1.Items.Add($"Ціна: {price} грн");
                listBox1.Items.Add($"Наявність: {(l.InStock ? "Так" : "Ні")}");
            }

            // Розрахунок знижки
            if (comboBox3.SelectedItem != null) // якщо вибрана знижка
            {
                if (double.TryParse(comboBox3.SelectedItem.ToString(), out double discountPercent))
                {
                    double discountAmount = price * discountPercent / 100; // сума знижки
                    double finalPrice = price - discountAmount; // кінцева ціна
                    listBox1.Items.Add($"Знижка: {discountPercent}% ({discountAmount} грн)");
                    listBox1.Items.Add($"Ціна зі знижкою: {finalPrice} грн");
                }
            }
        }

        // =================== Кошик ===================
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (currentItem == null) // якщо нічого не вибрано
            {
                MessageBox.Show("Нічого не переглядаєте для додавання!");
                return;
            }

            double price = 0;
            string name = "";

            if (currentItem is PC pc)
            {
                name = $"ПК: {pc.Model}";
                price = pc.Price;
            }
            else if (currentItem is Laptop l)
            {
                name = $"Ноутбук: {l.Manufacturer}";
                price = l.Price;
            }

            // Застосувати знижку
            double finalPrice = price; // фінальна ціна
            if (comboBox3.SelectedItem != null)
            {
                if (double.TryParse(comboBox3.SelectedItem.ToString(), out double discountPercent))
                {
                    finalPrice = price - price * discountPercent / 100;
                }
            }

            cart.AddLast($"{name} ({finalPrice} грн)");
            ShowCart(); // показати кошик
        }

        private void ShowCart()
        {
            listBox1.Items.Clear(); // очистка
            foreach (var item in cart) // перебір
                listBox1.Items.Add(item); // показ
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                string selected = listBox1.SelectedItem?.ToString();
                if (selected != null)
                    cart.Remove(selected);
                ShowCart();
            }
        }

        // =================== Інші обробники ===================
        private void buttonSort_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            if (radioPC.Checked)
            {
                var sorted = pcs.OrderBy(x => x.Price);
                foreach (var p in sorted)
                    listBox1.Items.Add($"{p.Model} - {p.Price} грн");
            }
            else if (radioLaptop.Checked)
            {
                var sorted = laptops.OrderBy(x => x.Price);
                foreach (var l in sorted)
                    listBox1.Items.Add($"{l.Manufacturer} {l.Screen}\" - {l.Price} грн");
            }
        }

        private void buttonSearchFirm_Click(object sender, EventArgs e)
        {
            string firm = textBoxSearch.Text.Trim();
            listBox1.Items.Clear();
            if (string.IsNullOrWhiteSpace(firm))
            {
                MessageBox.Show("Введіть назву фірми");
                return;
            }

            IEnumerable<string> resultItems = Enumerable.Empty<string>();
            if (radioPC.Checked)
                resultItems = pcs.Where(p => p.Manufacturer.Equals(firm, StringComparison.OrdinalIgnoreCase)).Select(p => p.Model);
            else if (radioLaptop.Checked)
                resultItems = laptops.Where(l => l.Manufacturer.Equals(firm, StringComparison.OrdinalIgnoreCase)).Select(l => $"{l.Manufacturer} {l.Screen}\"");

            if (!resultItems.Any()) MessageBox.Show("Фірму не знайдено");

            foreach (var item in resultItems)
                listBox1.Items.Add(item);
        }

        private void buttonDisk_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxSearch.Text.Trim(), out int disk))
            {
                MessageBox.Show("Невірне значення диску");
                return;
            }

            listBox1.Items.Clear();
            var result = pcs.Where(p => p.Disk == disk);
            foreach (var p in result) listBox1.Items.Add($"{p.Model} - {p.Disk} ГБ");
        }

        private void buttonStock_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            if (radioPC.Checked)
            {
                var result = pcs.Where(p => p.InStock);
                foreach (var p in result) listBox1.Items.Add($"{p.Model} - в наявності");
            }
            else if (radioLaptop.Checked)
            {
                var result = laptops.Where(l => l.InStock);
                foreach (var l in result) listBox1.Items.Add($"{l.Manufacturer} {l.Screen}\" - в наявності");
            }
        }

        private void buttonEditPrice_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBoxEditPrice.Text.Trim(), out double newPrice))
            {
                MessageBox.Show("Невірне значення ціни");
                return;
            }

            if (comboBox1.SelectedItem is PC pc) pc.Price = newPrice;
            if (comboBox2.SelectedItem is Laptop l) l.Price = newPrice;

            DisplayItem(currentItem);
            MessageBox.Show("Ціну змінено");
        }

        private void buttonAddNew_Click(object sender, EventArgs e)
        {
            try
            {
                if (radioPC.Checked)
                {
                    string model = Prompt("Введіть модель ПК:");
                    string manufacturer = Prompt("Введіть фірму:");
                    string pcCase = Prompt("Введіть корпус:");
                    int ram = int.Parse(Prompt("Введіть RAM (ГБ):"));
                    int disk = int.Parse(Prompt("Введіть диск (ГБ):"));
                    int cores = int.Parse(Prompt("Введіть кількість ядер:"));
                    double price = double.Parse(Prompt("Введіть ціну:"));
                    bool inStock = MessageBox.Show("Техніка в наявності?", "Наявність", MessageBoxButtons.YesNo) == DialogResult.Yes;

                    pcs.AddLast(new PC(pcs.Count + 1, model, manufacturer, pcCase, ram, disk, cores, price, inStock));
                }
                else if (radioLaptop.Checked)
                {
                    string manufacturer = Prompt("Введіть фірму:");
                    double screen = double.Parse(Prompt("Введіть розмір екрану:"));
                    int ram = int.Parse(Prompt("Введіть RAM (ГБ):"));
                    int disk = int.Parse(Prompt("Введіть диск (ГБ):"));
                    int cores = int.Parse(Prompt("Введіть кількість ядер:"));
                    double price = double.Parse(Prompt("Введіть ціну:"));
                    bool inStock = MessageBox.Show("Техніка в наявності?", "Наявність", MessageBoxButtons.YesNo) == DialogResult.Yes;

                    laptops.AddLast(new Laptop(laptops.Count + 1, manufacturer, screen, ram, disk, cores, price, inStock));
                }

                FillComboBoxes();
                MessageBox.Show("Додано нову техніку");
            }
            catch
            {
                MessageBox.Show("Помилка при введенні даних");
            }
        }

        private string Prompt(string text) => Interaction.InputBox(text, "Додати нову техніку", "");

        private void buttonExit_Click(object sender, EventArgs e) => Application.Exit();

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}