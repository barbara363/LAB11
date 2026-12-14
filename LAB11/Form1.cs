using System;
using System.Drawing;
using System.Windows.Forms;

namespace LAB11
{
    public partial class Form1 : Form
    {
        private Label statusLabel;
        private TextBox textBox;

        public Form1()
        {
            InitializeComponent();
            this.Text = "Мои заметки";
            this.Size = new Size(650, 450);
            this.MinimumSize = new Size(500, 400);

            Panel panelTop = new Panel();
            panelTop.Dock = DockStyle.Top;
            panelTop.Height = 60;
            panelTop.BackColor = Color.LightPink;
            panelTop.Padding = new Padding(10);

            Label titleLabel = new Label();
            titleLabel.Text = "МОИ ЗАМЕТКИ";
            titleLabel.Dock = DockStyle.Fill;
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            titleLabel.Font = new Font("Times New Roman", 14, FontStyle.Bold);
            panelTop.Controls.Add(titleLabel);

            Panel panelBottom = new Panel();
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Height = 30;
            panelBottom.BackColor = Color.LightGray;

            statusLabel = new Label();
            statusLabel.Text = "Готово";
            statusLabel.Dock = DockStyle.Fill;
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            statusLabel.Padding = new Padding(10, 0, 0, 0);
            panelBottom.Controls.Add(statusLabel);

            TabControl tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;

            TabPage pageNotes = new TabPage("Заметки");
            TabPage pageAbout = new TabPage("О программе");
            TabPage page1 = new TabPage("Code");

            tabControl.TabPages.Add(pageNotes);
            tabControl.TabPages.Add(pageAbout);
            tabControl.TabPages.Add(page1);

            Label Label1 = new Label();
            Label1.Text = "Калинкина Варвара";
            Label1.Dock = DockStyle.Fill;
            Label1.Font = new Font("Times New Roman", 20, FontStyle.Bold);
            Label1.TextAlign = ContentAlignment.MiddleCenter;
            page1.Controls.Add(Label1);

            Label aboutLabel = new Label();
            aboutLabel.Text = "Приложение для создания заметок. Разработчик: Калинкина Варвара";
            aboutLabel.Dock = DockStyle.Fill;
            aboutLabel.TextAlign = ContentAlignment.MiddleCenter;
            pageAbout.Controls.Add(aboutLabel);

            SplitContainer split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            pageNotes.Controls.Add(split);

            ListBox listBox = new ListBox();
            listBox.Dock = DockStyle.Fill;
            listBox.Items.Add("Покупки");
            listBox.Items.Add("Учеба");
            listBox.Items.Add("Идеи");
            split.Panel1.Controls.Add(listBox);

            GroupBox groupBox = new GroupBox();
            groupBox.Text = "Текст заметки";
            groupBox.Dock = DockStyle.Fill;
            groupBox.Padding = new Padding(10);
            split.Panel2.Controls.Add(groupBox);

            FlowLayoutPanel buttonPanel = new FlowLayoutPanel();
            buttonPanel.Dock = DockStyle.Bottom;
            buttonPanel.Height = 45;
            buttonPanel.FlowDirection = FlowDirection.RightToLeft;
            buttonPanel.Padding = new Padding(5);

            Button saveButton = new Button();
            saveButton.Text = "Сохранить";
            saveButton.AutoSize = true;
            saveButton.Padding = new Padding(5);

            Button clearButton = new Button();
            clearButton.Text = "Очистить";
            clearButton.AutoSize = true;
            clearButton.Padding = new Padding(5);

            buttonPanel.Controls.Add(saveButton);
            buttonPanel.Controls.Add(clearButton);

            textBox = new TextBox();
            textBox.Multiline = true;
            textBox.Dock = DockStyle.Fill;
            textBox.ScrollBars = ScrollBars.Vertical;

            groupBox.Controls.Add(textBox);
            groupBox.Controls.Add(buttonPanel);

            saveButton.Click += SaveButton_Click;
            clearButton.Click += ClearButton_Click;

            this.Controls.Add(tabControl);    
            this.Controls.Add(panelTop);      
            this.Controls.Add(panelBottom);   

            listBox.SelectedIndexChanged += (s, e) =>
            {
                if (listBox.SelectedItem != null)
                {
                    statusLabel.Text = "Выбрана заметка: " + listBox.SelectedItem.ToString();
                }
            };
        }

        private void SaveButton_Click(object? sender, EventArgs e)
        {
            statusLabel.Text = "Заметка сохранена";
        }

        private void ClearButton_Click(object? sender, EventArgs e)
        {
            textBox.Clear();
            statusLabel.Text = "Поле очищено";
        }
    }
}