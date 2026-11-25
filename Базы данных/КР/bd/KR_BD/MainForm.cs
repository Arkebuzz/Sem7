using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Npgsql;

namespace KR_BD {
    public partial class MainForm : Form {
        class TableTab {
            public string Title;
            public string Table;
            public string Key;
            public string Select;
            public string[] Headers;
            public DataGridView Grid;
            public DataTable Data;
            public bool Loaded;
        }

        string connectionString;
        List<TableTab> tables = new List<TableTab>();

        public MainForm() {
            InitializeComponent();
        }

        public MainForm(string password) : this() {
            connectionString = DB.ConnectionString(password);
            InitTables();
        }

        private void InitTables() {
            AddTable(gridClient, "client", "cl_id",
                "SELECT cl_id, name, phone, status FROM client ORDER BY cl_id",
                new[] { "ИД", "ФИО", "Телефон", "Статус" }
            );

            AddTable(gridRent, "rent", "rt_id",
                "SELECT rt_id, vh_id, cl_id, date, price FROM rent ORDER BY rt_id",
                new[] { "ИД", "СИМ", "Клиент", "Дата", "Цена" }
            );

            AddTable(gridVehicle, "vehicle", "vh_id",
                "SELECT vh_id, number, status, mileage, type, current_place FROM vehicle ORDER BY vh_id",
                new[] { "ИД", "Номер", "Статус", "Пробег", "Тип", "Текущая площадка" }
            );

            AddTable(gridVehicleType, "type_of_vehicles", "tv_id",
                "SELECT tv_id, name, tariff FROM type_of_vehicles ORDER BY tv_id",
                new[] { "ИД", "Название", "Тариф" }
            );

            AddTable(gridParking, "parking_space", "ps_id",
                "SELECT ps_id, name, number_spaces, em_id FROM parking_space ORDER BY ps_id",
                new[] { "ИД", "Название", "Число мест", "Сотрудник" }
            );

            AddTable(gridEmployee, "employee", "em_id",
                "SELECT em_id, name, salary FROM employee ORDER BY em_id",
                new[] { "ИД", "ФИО", "Оклад" }
            );

            AddTable(gridRepairCompany, "repair_company", "rp_id",
                "SELECT rp_id, name, inn FROM repair_company ORDER BY rp_id",
                new[] { "ИД", "Название", "ИНН" }
            );

            AddTable(gridContract, "contract", "ct_id",
                "SELECT ct_id, rp_id, start_date, finish_date FROM contract ORDER BY ct_id",
                new[] { "ИД", "Ремонтная компания", "Дата начала", "Дата окончания" }
            );

            AddTable(gridRepairRequest, "repair_request", "rr_id",
                "SELECT rr_id, details, price, request_date, status, vh_id, ct_id FROM repair_request ORDER BY rr_id",
                new[] { "ИД", "Описание поломки", "Цена ремонта", "Дата запроса", "Статус", "СИМ", "Договор" }
            );

            LoadTable(tables[0]);
        }

        private void AddTable(DataGridView grid, string table, string key, string select, string[] headers) {
            tables.Add(new TableTab {
                Table = table,
                Key = key,
                Select = select,
                Headers = headers,
                Grid = grid,
                Title = ((TabPage)grid.Parent).Text
            });
        }

        private TableTab FindTable(object sender) {
            var button = (Button)sender;
            var page = button.Parent == null ? null : button.Parent.Parent;
            return tables.FirstOrDefault(t => t.Grid.Parent == page);
        }

        // Кнопки работы с данными

        private void BtnAdd_Click(object sender, EventArgs e) {
            var table = FindTable(sender);
            if (table != null) {
                AddRow(table);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e) {
            var table = FindTable(sender);
            if (table != null) {
                DeleteRows(table);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e) {
            var table = FindTable(sender);
            if (table != null) {
                SaveTable(table);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e) {
            var table = FindTable(sender);
            if (table != null) {
                LoadTable(table);
            }
        }

        private void Tabs_SelectedIndexChanged(object sender, EventArgs e) {
            var table = tables.FirstOrDefault(t => t.Grid.Parent == tabs.SelectedTab);
            if (table != null && !table.Loaded) {
                LoadTable(table);
            }
        }

        // Работа с таблицами

        private void LoadTable(TableTab table) {
            try {
                var data = new DataTable();
                using (var connection = new NpgsqlConnection(connectionString))
                using (var adapter = new NpgsqlDataAdapter(table.Select, connection)) {
                    adapter.Fill(data);
                }

                foreach (DataColumn column in data.Columns) {
                    column.AllowDBNull = true;
                }

                table.Data = data;
                table.Grid.DataSource = data;
                table.Loaded = true;

                StyleGrid(table.Grid, table.Headers);
                table.Grid.Columns[table.Key].ReadOnly = true;
            } catch (Exception ex) {
                MessageBox.Show(
                    "Не удалось загрузить таблицу «" + table.Title + "»:\r\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error
                );
            }
        }

        private static void StyleGrid(DataGridView grid, string[] headers) {
            for (int i = 0; i < grid.Columns.Count && i < headers.Length; i++) {
                grid.Columns[i].HeaderText = headers[i];
            }
            foreach (DataGridViewColumn column in grid.Columns) {
                if (column.ValueType == typeof(DateTime)) {
                    column.DefaultCellStyle.Format = "dd.MM.yyyy";
                }
            }
        }

        private void AddRow(TableTab table) {
            if (table.Data == null) {
                return;
            }

            table.Grid.EndEdit();
            table.Data.Rows.Add();

            var lastRow = table.Grid.Rows[table.Grid.Rows.Count - 1];
            for (int i = 0; i < table.Grid.Columns.Count; i++) {
                if (!table.Grid.Columns[i].ReadOnly) {
                    table.Grid.CurrentCell = lastRow.Cells[i];
                    table.Grid.BeginEdit(true);
                    break;
                }
            }
        }

        private void DeleteRows(TableTab table) {
            if (table.Data == null) {
                return;
            }

            table.Grid.EndEdit();
            foreach (DataGridViewRow gridRow in table.Grid.SelectedRows) {
                if (gridRow.DataBoundItem is DataRowView rowView && rowView.Row.RowState != DataRowState.Deleted) {
                    rowView.Delete();
                }
            }
        }

        private void SaveTable(TableTab table) {
            if (table.Data == null) {
                return;
            }

            if (!table.Grid.EndEdit()) {
                return;
            }

            var columns = table.Data.Columns.Cast<DataColumn>()
                .Where(c => c.ColumnName != table.Key)
                .ToList();

            try {
                using (var connection = new NpgsqlConnection(connectionString)) {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction()) {
                        foreach (DataRow row in table.Data.Rows) {
                            switch (row.RowState) {
                                case DataRowState.Added:
                                    InsertRow(connection, transaction, table, columns, row);
                                    break;
                                case DataRowState.Modified:
                                    UpdateRow(connection, transaction, table, columns, row);
                                    break;
                                case DataRowState.Deleted:
                                    DeleteRow(connection, transaction, table, row);
                                    break;
                            }
                        }
                        transaction.Commit();
                    }
                }
            } catch (Exception ex) {
                MessageBox.Show(
                    "Не удалось сохранить изменения:\r\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error
                );
                return;
            }

            LoadTable(table);
            MessageBox.Show(
                "Данные сохранены.", "Сохранение",
                MessageBoxButtons.OK, MessageBoxIcon.Information
            );
        }

        private static void InsertRow(
            NpgsqlConnection connection, NpgsqlTransaction transaction,
            TableTab table, List<DataColumn> columns, DataRow row
        ) {
            var names = string.Join(", ", columns.Select(c => c.ColumnName));
            var values = string.Join(", ", columns.Select((c, i) => "@p" + i));

            using (var command = new NpgsqlCommand(
                "INSERT INTO " + table.Table + " (" + names + ") VALUES (" + values + ")", connection, transaction
            )) {
                for (int i = 0; i < columns.Count; i++) {
                    command.Parameters.AddWithValue("@p" + i, row[columns[i]]);
                }
                command.ExecuteNonQuery();
            }
        }

        private static void UpdateRow(
            NpgsqlConnection connection, NpgsqlTransaction transaction,
            TableTab table, List<DataColumn> columns, DataRow row
        ) {
            var sets = string.Join(", ", columns.Select((c, i) => c.ColumnName + " = @p" + i));

            using (var command = new NpgsqlCommand(
                "UPDATE " + table.Table + " SET " + sets + " WHERE " + table.Key + " = @key", connection, transaction
            )) {
                for (int i = 0; i < columns.Count; i++) {
                    command.Parameters.AddWithValue("@p" + i, row[columns[i]]);
                }
                command.Parameters.AddWithValue("@key", row[table.Key]);
                command.ExecuteNonQuery();
            }
        }

        private static void DeleteRow(
            NpgsqlConnection connection, NpgsqlTransaction transaction,
            TableTab table, DataRow row
        ) {
            using (var command = new NpgsqlCommand(
                "DELETE FROM " + table.Table + " WHERE " + table.Key + " = @key", connection, transaction
            )) {
                command.Parameters.AddWithValue("@key", row[table.Key, DataRowVersion.Original]);
                command.ExecuteNonQuery();
            }
        }

        // Формирование отчетов

        private void BtnReportBlocked_Click(object sender, EventArgs e) {
            ShowReport(
                "SELECT * FROM get_blocked_clients()",
                new[] { "ИД", "ФИО", "Телефон", "Статус" }
            );
        }

        private void BtnReportRepair_Click(object sender, EventArgs e) {
            ShowReport(
                "SELECT * FROM get_vehicles_for_repair()",
                new[] { "ИД СИМ", "Номер СИМ", "Тип СИМ", "Описание поломки", "Стоимость ремонта", "Статус заявки" }
            );
        }

        private void BtnReportExpired_Click(object sender, EventArgs e) {
            ShowReport(
                "SELECT * FROM get_expired_contracts()",
                new[] { "ИД договора", "Ремонтная компания", "Дата начала", "Дата окончания" }
            );
        }

        private void ShowReport(string sql, string[] headers) {
            try {
                var data = new DataTable();
                using (var connection = new NpgsqlConnection(connectionString))
                using (var adapter = new NpgsqlDataAdapter(sql, connection)) {
                    adapter.Fill(data);
                }

                gridReports.DataSource = data;
                StyleGrid(gridReports, headers);
            } catch (Exception ex) {
                MessageBox.Show(
                    "Не удалось сформировать отчёт:\r\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error
                );
            }
        }
    }
}
