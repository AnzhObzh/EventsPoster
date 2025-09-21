using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace BazaDannih
{
    public partial class Form1 : Form
    {
        private string connectionString; 
        private DataSet dataSet;
        private DataTable eventsTable;
        private DataTable citiesTable;

        public Form1()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["EventsConnection"].ConnectionString;
        }

        // Загрузка данных мероприятий (отключенный режим)
        private void btnLoadEvents_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Event", connection);
                    dataSet = new DataSet();
                    adapter.Fill(dataSet, "Events");

                    eventsTable = dataSet.Tables["Events"];
                    dataGridViewEvents.DataSource = eventsTable;
                }

                MessageBox.Show("Данные мероприятий загружены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        // Сохранение данных мероприятий
        private void btnSaveEvents_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Event", connection);
                    SqlCommandBuilder commandBuilder = new SqlCommandBuilder(adapter);

                    int rowsAffected = adapter.Update(eventsTable);
                    MessageBox.Show($"Сохранено изменений: {rowsAffected}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        // SQL запрос с параметрами (подключенный режим)
        private void btnRunReport_Click(object sender, EventArgs e)
        {
            try
            {
                string cityName = txtCityName.Text.Trim();

                if (string.IsNullOrEmpty(cityName))
                {
                    MessageBox.Show("Введите название города!");
                    return;
                }

                string query = @"
                    SELECT e.event_id, e.title, e.date_time, e.venue, e.price, 
                           c.name as city_name, cat.name as category_name
                    FROM event e
                    INNER JOIN city c ON e.city_id = c.city_id
                    INNER JOIN category cat ON e.category_id = cat.category_id
                    WHERE c.name = @CityName
                    ORDER BY e.date_time";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.Add("@CityName", SqlDbType.NVarChar, 100).Value = cityName;

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    DataTable resultTable = new DataTable();
                    resultTable.Load(reader);
                    dataGridViewReport.DataSource = resultTable;

                    reader.Close();
                }

                MessageBox.Show($"Найдено мероприятий: {dataGridViewReport.Rows.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения запроса: {ex.Message}");
            }
        }

        // Вызов хранимой процедуры (отключенный режим)
        private void btnRunProcedure_Click(object sender, EventArgs e)
        {
            try
            {
                string cityName = txtProcedureCity.Text.Trim();

                if (string.IsNullOrEmpty(cityName))
                {
                    MessageBox.Show("Пожалуйста, введите название города");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("GetEventsByCity", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CityName", cityName);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewProcedure.DataSource = dt;
                    MessageBox.Show($"Найдено мероприятий: {dt.Rows.Count}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка выполнения хранимой процедуры: " + ex.Message);
            }
        }

        // Загрузка данных городов
        private void btnLoadCities_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM City", connection);
                    DataSet citiesDataSet = new DataSet();
                    adapter.Fill(citiesDataSet, "Cities");

                    citiesTable = citiesDataSet.Tables["Cities"];
                    dataGridViewCities.DataSource = citiesTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки городов: {ex.Message}");
            }
        }

        // Сохранение городов
        private void btnSaveCities_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM City", connection);
                    SqlCommandBuilder commandBuilder = new SqlCommandBuilder(adapter);

                    int rowsAffected = adapter.Update(citiesTable);
                    MessageBox.Show($"Сохранено изменений: {rowsAffected}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }
        private void btnAddEvent_Click(object sender, EventArgs e) {  }
        private void btnDeleteEvent_Click(object sender, EventArgs e) {  }
        private void btnAddCity_Click(object sender, EventArgs e) {  }
        private void btnDeleteCity_Click(object sender, EventArgs e) { }
    }
}