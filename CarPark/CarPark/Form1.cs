using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarPark
{
    public partial class MainForm : Form
    {
        private readonly List<Car> cars = new List<Car>();
        public MainForm()
        {
            InitializeComponent();
            comboBoxBodyType.DataSource = Enum.GetValues(typeof(BodyType));

            AddCar(new Car("Toyota", 200, 150, BodyType.SUV));
        }
        private void AddCar(Car car)
        {
            cars.Add(car);
            RefreshList();
        }

        private void RefreshList()
        {
            listBoxCars.Items.Clear();
            var sorted = cars.OrderBy(c => c.Brand).ToList();
            foreach (var c in sorted)
            {
                listBoxCars.Items.Add(c);
            }

            UpdateDetails();
        }

        private void UpdateDetails()
        {
            if (listBoxCars.SelectedItem is Car selected)
            {
                int count = cars.Count();
                double avgSpeed = cars.Average(c => c.MaxSpeed);
                double maxPower = cars.Max(c => c.EnginePower);

                labelDetails.Text =
                    $"Выбран: {selected.Brand} ({selected.BodyType})\n" +
                    $"Скорость: {selected.MaxSpeed:F1} км/ч | Мощность: {selected.EnginePower:F1} л.с.\n" +
                    $"Всего авто: {count} | Средняя скорость: {avgSpeed:F1} | Макс. мощность: {maxPower:F1}";
            }
            else
            {
                labelDetails.Text = "Выберите автомобиль из списка для просмотра деталей.";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
  
        }


        private void buttonAdd_Click_1(object sender, EventArgs e)
        {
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

            AddCar(car);
            textBrand.Clear();
        }

        private void buttonUpgrade_Click_1(object sender, EventArgs e)
        {
            Car selected = listBoxCars.SelectedItem as Car;

            if (selected == null)
            {
                MessageBox.Show("Выберите автомобиль в списке.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var target = cars.FirstOrDefault(c =>
                c.Brand == selected.Brand &&
                c.BodyType == selected.BodyType &&
                Math.Abs(c.MaxSpeed - selected.MaxSpeed) < 0.001);

            if (target == null) target = selected;

            target.Upgrade();

            int index = cars.IndexOf(target);
            RefreshList();
            if (index >= 0 && index < listBoxCars.Items.Count)
                listBoxCars.SelectedIndex = index;
        }

        private void buttonClear_Click_1(object sender, EventArgs e)
        {
            cars.Clear();
            RefreshList();
        }

        private void listBoxCars_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDetails();
        }
    }
}
