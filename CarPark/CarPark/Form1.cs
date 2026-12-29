using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace CarPark
{
    public partial class MainForm : Form
    {
        private CarFleet fleet;
        private readonly List<Car> cars = new List<Car>();
        public MainForm()
        {
            InitializeComponent();
        }

        private void UpdateDetails()
        {
            if (fleet == null)
            {
                labelDetails.Text = "Автопарк не создан.";
                return;
            }

            int count = fleet.Cars.Count();
            double avgSpeed = count > 0 ? fleet.Cars.Average(c => c.MaxSpeed) : 0;
            double maxPower = count > 0 ? fleet.Cars.Max(c => c.EnginePower) : 0;

            if (listBoxCars.SelectedItem is Car selected)
            {
                labelDetails.Text =
                    $"Автопарк: {fleet.Name}\n" +
                    $"Выбран: {selected.Brand} ({selected.BodyType})\n" +
                    $"Скорость: {selected.MaxSpeed:F1} км/ч | Мощность: {selected.EnginePower:F1} л.с.\n" +
                    $"Всего авто: {count} | Средняя скорость: {avgSpeed:F1} | Макс. мощность: {maxPower:F1}";
            }
            else
            {
                labelDetails.Text =
                    $"Автопарк: {fleet.Name}\n" +
                    $"Всего авто: {count} | Средняя скорость: {avgSpeed:F1} | Макс. мощность: {maxPower:F1}";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBoxBodyType.DataSource = Enum.GetValues(typeof(BodyType));
        }


        private void buttonAdd_Click_1(object sender, EventArgs e)
        {
            if (fleet == null)
            {
                MessageBox.Show("Сначала создайте автопарк.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBrand.Text))
            {
                MessageBox.Show("Введите марку автомобиля.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var car = new Car(
                textBrand.Text.Trim(),
                (double)numericMaxSpeed.Value,
                (double)numericEnginePower.Value,
                (BodyType)comboBoxBodyType.SelectedItem);

            fleet.AddCar(car);
            textBrand.Clear();
            RefreshList();
        }

        private void buttonUpgrade_Click_1(object sender, EventArgs e)
        {
            if (fleet == null)
            {
                MessageBox.Show("Сначала создайте автопарк.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Car selected = listBoxCars.SelectedItem as Car;
            if (selected == null)
            {
                MessageBox.Show("Выберите автомобиль.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var target = fleet.Cars.FirstOrDefault(c =>
                c.Brand == selected.Brand &&
                c.BodyType == selected.BodyType);

            if (target == null) target = selected;

            target.Upgrade();

            int index = fleet.Cars.IndexOf(target);
            RefreshList();
            if (index >= 0 && index < listBoxCars.Items.Count)
                listBoxCars.SelectedIndex = index;
        }

        private void buttonClear_Click_1(object sender, EventArgs e)
        {
            if (fleet == null) return;

            fleet.Cars.Clear();
            RefreshList();
        }



        private void listBoxCars_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDetails();
        }

        private void buttonCreateFleet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxFleetName.Text))
            {
                MessageBox.Show("Введите название автопарка.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            fleet = new CarFleet(textBoxFleetName.Text.Trim());
            fleet.AddCar(new Car("A", 180, 120, BodyType.Sedan));
            fleet.AddCar(new Car("Toyota", 200, 150, BodyType.SUV));
            RefreshList();
        }
        private void RefreshList()
        {
            listBoxCars.Items.Clear();

            if (fleet == null)
            {
                UpdateDetails();
                return;
            }

            var sorted = fleet.Cars.OrderBy(c => c.Brand).ToList();
            foreach (var c in sorted)
                listBoxCars.Items.Add(c);

            UpdateDetails();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "Текстовый файл (*.txt)|*.txt";
                dlg.FileName = "fleet.txt";
                dlg.InitialDirectory = Application.StartupPath;

                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    var loaded = CarFleet.Load(dlg.FileName);
                    if (loaded == null)
                    {
                        MessageBox.Show("Файл пуст.", "Внимание",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    fleet = loaded;
                    textBoxFleetName.Text = fleet.Name;
                    RefreshList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки: " + ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (fleet == null)
            {
                MessageBox.Show("Сначала создайте автопарк.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = "Текстовый файл (*.txt)|*.txt";
                dlg.FileName = "fleet.txt";
                dlg.InitialDirectory = Application.StartupPath;

                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    fleet.Save(dlg.FileName);
                    MessageBox.Show("Сохранено: " + dlg.FileName, "Готово",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
