namespace Course_work
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private ComboBox comboBox1; // ПК
        private ComboBox comboBox2; // Ноутбуки
        private ComboBox comboBox3; // Знижка

        private ListBox listBox1;

        private Button buttonAdd;
        private Button buttonDelete;
        private Button buttonSort;
        private Button buttonSearchFirm;
        private Button buttonDisk;
        private Button buttonStock;
        private Button buttonEditPrice;
        private Button buttonAddNew;
        private Button buttonExit;

        private TextBox textBoxSearch;
        private TextBox textBoxEditPrice;

        private RadioButton radioPC;
        private RadioButton radioLaptop;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            comboBox3 = new ComboBox();
            listBox1 = new ListBox();
            buttonAdd = new Button();
            buttonDelete = new Button();
            buttonSort = new Button();
            buttonSearchFirm = new Button();
            buttonDisk = new Button();
            buttonStock = new Button();
            buttonEditPrice = new Button();
            buttonAddNew = new Button();
            buttonExit = new Button();
            textBoxSearch = new TextBox();
            textBoxEditPrice = new TextBox();
            radioPC = new RadioButton();
            radioLaptop = new RadioButton();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Location = new Point(30, 30);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(200, 25);
            comboBox1.TabIndex = 0;
            comboBox1.SelectedIndexChanged += ComboBoxPC_Selected;
            // 
            // comboBox2
            // 
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.Location = new Point(250, 30);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(200, 25);
            comboBox2.TabIndex = 1;
            comboBox2.SelectedIndexChanged += ComboBoxLaptop_Selected;
            // 
            // comboBox3
            // 
            comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox3.Items.AddRange(new object[] { "0%", "5%", "10%" });
            comboBox3.Location = new Point(470, 30);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(120, 25);
            comboBox3.TabIndex = 2;
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Consolas", 10F);
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(30, 80);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(600, 409);
            listBox1.TabIndex = 3;
            // 
            // buttonAdd
            // 
            buttonAdd.BackColor = Color.LightBlue;
            buttonAdd.FlatStyle = FlatStyle.Flat;
            buttonAdd.Location = new Point(700, 130);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(200, 34);
            buttonAdd.TabIndex = 4;
            buttonAdd.Text = "Додати в кошик";
            buttonAdd.UseVisualStyleBackColor = false;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.BackColor = Color.LightCoral;
            buttonDelete.FlatStyle = FlatStyle.Flat;
            buttonDelete.Location = new Point(700, 170);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(200, 34);
            buttonDelete.TabIndex = 5;
            buttonDelete.Text = "Видалити з кошика";
            buttonDelete.UseVisualStyleBackColor = false;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonSort
            // 
            buttonSort.BackColor = Color.LightGreen;
            buttonSort.FlatStyle = FlatStyle.Flat;
            buttonSort.Location = new Point(700, 210);
            buttonSort.Name = "buttonSort";
            buttonSort.Size = new Size(200, 34);
            buttonSort.TabIndex = 6;
            buttonSort.Text = "Сортувати";
            buttonSort.UseVisualStyleBackColor = false;
            buttonSort.Click += buttonSort_Click;
            // 
            // buttonSearchFirm
            // 
            buttonSearchFirm.BackColor = Color.LightGoldenrodYellow;
            buttonSearchFirm.FlatStyle = FlatStyle.Flat;
            buttonSearchFirm.Location = new Point(700, 250);
            buttonSearchFirm.Name = "buttonSearchFirm";
            buttonSearchFirm.Size = new Size(200, 34);
            buttonSearchFirm.TabIndex = 7;
            buttonSearchFirm.Text = "Пошук фірми";
            buttonSearchFirm.UseVisualStyleBackColor = false;
            buttonSearchFirm.Click += buttonSearchFirm_Click;
            // 
            // buttonDisk
            // 
            buttonDisk.BackColor = Color.Cyan;
            buttonDisk.FlatStyle = FlatStyle.Flat;
            buttonDisk.Location = new Point(700, 290);
            buttonDisk.Name = "buttonDisk";
            buttonDisk.Size = new Size(200, 34);
            buttonDisk.TabIndex = 8;
            buttonDisk.Text = "Пошук ПК за диском";
            buttonDisk.UseVisualStyleBackColor = false;
            buttonDisk.Click += buttonDisk_Click;
            // 
            // buttonStock
            // 
            buttonStock.BackColor = Color.LightSalmon;
            buttonStock.FlatStyle = FlatStyle.Flat;
            buttonStock.Location = new Point(700, 330);
            buttonStock.Name = "buttonStock";
            buttonStock.Size = new Size(200, 34);
            buttonStock.TabIndex = 9;
            buttonStock.Text = "Техніка в наявності";
            buttonStock.UseVisualStyleBackColor = false;
            buttonStock.Click += buttonStock_Click;
            // 
            // buttonEditPrice
            // 
            buttonEditPrice.BackColor = Color.LightCyan;
            buttonEditPrice.FlatStyle = FlatStyle.Flat;
            buttonEditPrice.Location = new Point(700, 370);
            buttonEditPrice.Name = "buttonEditPrice";
            buttonEditPrice.Size = new Size(200, 34);
            buttonEditPrice.TabIndex = 10;
            buttonEditPrice.Text = "Змінити ціну";
            buttonEditPrice.UseVisualStyleBackColor = false;
            buttonEditPrice.Click += buttonEditPrice_Click;
            // 
            // buttonAddNew
            // 
            buttonAddNew.BackColor = Color.LightPink;
            buttonAddNew.FlatStyle = FlatStyle.Flat;
            buttonAddNew.Location = new Point(700, 410);
            buttonAddNew.Name = "buttonAddNew";
            buttonAddNew.Size = new Size(200, 34);
            buttonAddNew.TabIndex = 11;
            buttonAddNew.Text = "Додати нову техніку";
            buttonAddNew.UseVisualStyleBackColor = false;
            buttonAddNew.Click += buttonAddNew_Click;
            // 
            // buttonExit
            // 
            buttonExit.BackColor = Color.Gold;
            buttonExit.FlatStyle = FlatStyle.Flat;
            buttonExit.Location = new Point(700, 450);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(200, 35);
            buttonExit.TabIndex = 12;
            buttonExit.Text = "Вихід";
            buttonExit.UseVisualStyleBackColor = false;
            buttonExit.Click += buttonExit_Click;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(700, 30);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.PlaceholderText = "Введіть фірму / диск";
            textBoxSearch.Size = new Size(200, 25);
            textBoxSearch.TabIndex = 13;
            // 
            // textBoxEditPrice
            // 
            textBoxEditPrice.Location = new Point(700, 80);
            textBoxEditPrice.Name = "textBoxEditPrice";
            textBoxEditPrice.PlaceholderText = "Введіть нову ціну";
            textBoxEditPrice.Size = new Size(200, 25);
            textBoxEditPrice.TabIndex = 14;
            // 
            // radioPC
            // 
            radioPC.Location = new Point(30, 500);
            radioPC.Name = "radioPC";
            radioPC.Size = new Size(104, 24);
            radioPC.TabIndex = 15;
            radioPC.Text = "ПК";
            // 
            // radioLaptop
            // 
            radioLaptop.Location = new Point(160, 500);
            radioLaptop.Name = "radioLaptop";
            radioLaptop.Size = new Size(104, 24);
            radioLaptop.TabIndex = 16;
            radioLaptop.Text = "Ноутбук";
            // 
            // Form1
            // 
            BackColor = Color.Gainsboro;
            ClientSize = new Size(1100, 600);
            Controls.Add(comboBox1);
            Controls.Add(comboBox2);
            Controls.Add(comboBox3);
            Controls.Add(listBox1);
            Controls.Add(buttonAdd);
            Controls.Add(buttonDelete);
            Controls.Add(buttonSort);
            Controls.Add(buttonSearchFirm);
            Controls.Add(buttonDisk);
            Controls.Add(buttonStock);
            Controls.Add(buttonEditPrice);
            Controls.Add(buttonAddNew);
            Controls.Add(buttonExit);
            Controls.Add(textBoxSearch);
            Controls.Add(textBoxEditPrice);
            Controls.Add(radioPC);
            Controls.Add(radioLaptop);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.Black;
            Name = "Form1";
            Text = "Інтернет-магазин техніки";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}