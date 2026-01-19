using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp111.ModelEF; // ← Замените на ваше пространство имён модели EF

namespace WindowsFormsApp111
{
    public partial class Form1 : Form
    {
        // Экземпляр класса для работы с БД
        ModelEF.ModelEF database = new ModelEF.ModelEF();

        // Список для загрузки в него изначальных (не изменённых) данных
        List<Pavilion> pavilions = new List<Pavilion>();

        // Список для загрузки в него изменённых данных
        List<Pavilion> PavilionsChange = new List<Pavilion>();

        // Список для загрузки в него полей класса Pavilion
        List<string> pavilionsProp = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Загружаем данные из БД
            pavilions = database.Pavilion.ToList();

            // Загружаем поля класса Pavilion в ComboBox
            LoadDataCombo();

            // Применяем начальную сортировку и отображение
            LoadOrder();
        }

        // Метод загрузки списка полей в comboBox1
        private void LoadDataCombo()
        {
            // Загружаем все свойства класса Pavilion
            pavilionsProp = typeof(Pavilion).GetProperties().Select(x => x.Name).ToList();

            // Удаляем ненужные поля (например, связи или ID, если не нужны)
            if (pavilionsProp.Count > 2)
                pavilionsProp.RemoveRange(pavilionsProp.Count - 2, 2);

            // Загружаем полученные данные в comboBox1
            comboBox1.DataSource = pavilionsProp;

            // Выбираем первый элемент по умолчанию
            comboBox1.SelectedIndex = 0;
        }

        // Метод сортировки данных из списка
        private void LoadOrder()
        {
            string selectedField = comboBox1.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedField)) return;

            if (!checkBox1.Checked)
            {
                switch (selectedField)
                {
                    case "Num_pav":
                        PavilionsChange = pavilions.OrderBy(p => p.Num_pav).ToList();
                        break;
                    case "ID_mall":
                        PavilionsChange = pavilions.OrderBy(p => p.ID_mall).ToList();
                        break;
                    case "Floor":
                        PavilionsChange = pavilions.OrderBy(p => p.Floor).ToList();
                        break;
                    case "Status":
                        PavilionsChange = pavilions.OrderBy(p => p.Status).ToList();
                        break;
                    case "Square":
                        PavilionsChange = pavilions.OrderBy(p => p.Square).ToList();
                        break;
                    case "Cost_meter":
                        PavilionsChange = pavilions.OrderBy(p => p.Cost_meter).ToList();
                        break;
                    case "Coeff_cost":
                        PavilionsChange = pavilions.OrderBy(p => p.Coeff_cost).ToList();
                        break;
                    default:
                        PavilionsChange = pavilions.ToList();
                        break;
                }
            }
            else
            {
                switch (selectedField)
                {
                    case "Num_pav":
                        PavilionsChange = pavilions.OrderByDescending(p => p.Num_pav).ToList();
                        break;
                    case "ID_mall":
                        PavilionsChange = pavilions.OrderByDescending(p => p.ID_mall).ToList();
                        break;
                    case "Floor":
                        PavilionsChange = pavilions.OrderByDescending(p => p.Floor).ToList();
                        break;
                    case "Status":
                        PavilionsChange = pavilions.OrderByDescending(p => p.Status).ToList();
                        break;
                    case "Square":
                        PavilionsChange = pavilions.OrderByDescending(p => p.Square).ToList();
                        break;
                    case "Cost_meter":
                        PavilionsChange = pavilions.OrderByDescending(p => p.Cost_meter).ToList();
                        break;
                    case "Coeff_cost":
                        PavilionsChange = pavilions.OrderByDescending(p => p.Coeff_cost).ToList();
                        break;
                    default:
                        PavilionsChange = pavilions.ToList();
                        break;
                }
            }

            loadStartData();
        }

        // Метод загрузки данных списка в источник данных
        private void loadStartData()
        {
            pavilionBindingSource.DataSource = null;
            pavilionBindingSource.DataSource = PavilionsChange;
        }

        // Событие при изменении текста в textBox1 — фильтрация
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string filterText = textBox1.Text.Trim();

            if (!string.IsNullOrEmpty(filterText))
            {
                PavilionsChange = pavilions
                    .Where(p => !string.IsNullOrEmpty(p.Status) && p.Status.Contains(filterText))
                    .ToList();
            }
            else
            {
                PavilionsChange = pavilions.ToList();
            }

            LoadOrder(); // пересортируем после фильтрации
        }

        // Событие при изменении выбора в comboBox1 — сортировка
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadOrder();
        }

        // Событие при изменении состояния checkBox1 — сортировка по убыванию/возрастанию
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            LoadOrder();
        }
    }
}
