using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace fam
{
    public partial class Types : Window
    {
        public Types(String ConnectString)
        {
            InitializeComponent();
            this.ConnectString = ConnectString;
            Loaded += Types_Loaded;
        }

        public String ConnectString;

        private void Types_Loaded(object sender, RoutedEventArgs e)
        {
            LoadGoodTypes();
        }

        private void LoadGoodTypes()
        {
            try
            {
                string queryString = @"SELECT * FROM GoodTypes";
                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand table = new SqlCommand(queryString, con);
                    con.Open();
                    SqlDataReader reader = table.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dgtype.ItemsSource = dt.DefaultView;
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки типов товаров: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Kateg_type.Text))
            {
                MessageBox.Show("Введите тип товара!");
                return;
            }

            try
            {
                string queryString = @"INSERT INTO GoodTypes (good_type_name) VALUES (@good_type_name)";

                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand insert = new SqlCommand(queryString, con);
                    insert.Parameters.AddWithValue("@good_type_name", Kateg_type.Text);

                    con.Open();
                    insert.ExecuteNonQuery();
                    con.Close();
                }

                LoadGoodTypes();
                ClearFields();
                MessageBox.Show("Тип товара успешно добавлен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления типа товара: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ID_type.Text))
            {
                MessageBox.Show("Выберите тип товара для редактирования!");
                return;
            }

            if (string.IsNullOrWhiteSpace(Kateg_type.Text))
            {
                MessageBox.Show("Введите тип товара!");
                return;
            }

            try
            {
                string updateQuery = @"UPDATE GoodTypes SET good_type_name = @good_type_name WHERE good_type_id = @good_type_id";

                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand update = new SqlCommand(updateQuery, con);
                    update.Parameters.AddWithValue("@good_type_name", Kateg_type.Text);
                    update.Parameters.AddWithValue("@good_type_id", ID_type.Text);

                    con.Open();
                    int rowsAffected = update.ExecuteNonQuery();
                    con.Close();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Тип товара успешно обновлен!");
                    }
                }

                LoadGoodTypes();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления типа товара: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ID_type.Text))
            {
                MessageBox.Show("Выберите тип товара для удаления!");
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить этот тип товара?", "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    string checkQuery = @"SELECT COUNT(*) FROM Goods WHERE type = @good_type_id";
                    string deleteQuery = @"DELETE FROM GoodTypes WHERE good_type_id = @good_type_id";

                    using (SqlConnection con = new SqlConnection(ConnectString))
                    {
                        con.Open();

                        SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                        checkCmd.Parameters.AddWithValue("@good_type_id", ID_type.Text);
                        int goodsCount = (int)checkCmd.ExecuteScalar();

                        if (goodsCount > 0)
                        {
                            if (MessageBox.Show($"Существует {goodsCount} товар(ов) с этим типом. Все равно удалить?",
                                "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.No)
                            {
                                con.Close();
                                return;
                            }
                        }

                        SqlCommand delete = new SqlCommand(deleteQuery, con);
                        delete.Parameters.AddWithValue("@good_type_id", ID_type.Text);

                        int rowsAffected = delete.ExecuteNonQuery();
                        con.Close();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Тип товара успешно удален!");
                        }
                    }

                    LoadGoodTypes();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления типа товара: " + ex.Message);
                }
            }
        }

        private void dataGridTypes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgtype.SelectedItem != null)
            {
                DataRowView row = (DataRowView)dgtype.SelectedItem;
                ID_type.Text = row["good_type_id"].ToString();
                Kateg_type.Text = row["good_type_name"].ToString();
            }
        }

        private void ClearFields()
        {
            ID_type.Clear();
            Kateg_type.Clear();
            dgtype.SelectedItem = null;
        }
    }
}