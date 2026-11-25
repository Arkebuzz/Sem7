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
            public string[] ReadOnly;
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
                "SELECT r.rt_id, r.vh_id, v.number AS vehicle_number, r.cl_id, c.name AS client_name, r.date, r.price " +
                "FROM rent r JOIN vehicle v ON v.vh_id = r.vh_id JOIN client c ON c.cl_id = r.cl_id ORDER BY r.rt_id",
                new[] { "ИД", "СИМ ИД", "СИМ", "Клиент ИД", "Клиент", "Дата", "Цена" },
                new[] { "vehicle_number", "client_name" }
            );

            AddTable(gridVehicle, "vehicle", "vh_id",
                "SELECT v.vh_id, v.number, v.status, v.mileage, v.type, t.name AS type_name, v.current_place, p.name AS place_name " +
                "FROM vehicle v JOIN type_of_vehicles t ON t.tv_id = v.type " +
                "LEFT JOIN parking_space p ON p.ps_id = v.current_place ORDER BY v.vh_id",
                new[] { "ИД", "Номер", "Статус", "Пробег", "Тип ИД", "Тип", "Площадка ИД", "Площадка" },
                new[] { "type_name", "place_name" }
            );

            AddTable(gridVehicleType, "type_of_vehicles", "tv_id",
                "SELECT tv_id, name, tariff FROM type_of_vehicles ORDER BY tv_id",
                new[] { "ИД", "Название", "Тариф" }
            );

            AddTable(gridParking, "parking_space", "ps_id",
                "SELECT p.ps_id, p.name, p.number_spaces, p.em_id, e.name AS employee_name " +
                "FROM parking_space p JOIN employee e ON e.em_id = p.em_id ORDER BY p.ps_id",
                new[] { "ИД", "Название", "Число мест", "Сотрудник ИД", "Сотрудник" },
                new[] { "employee_name" }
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
                "SELECT c.ct_id, c.rp_id, rp.name AS company_name, c.start_date, c.finish_date " +
                "FROM contract c JOIN repair_company rp ON rp.rp_id = c.rp_id ORDER BY c.ct_id",
                new[] { "ИД", "Ремонтная компания ИД", "Ремонтная компания", "Дата начала", "Дата окончания" },
                new[] { "company_name" }
            );

            AddTable(gridRepairRequest, "repair_request", "rr_id",
                "SELECT rr.rr_id, rr.details, rr.price, rr.request_date, rr.status, " +
                "rr.vh_id, v.number AS vehicle_number, rr.ct_id, rp.name AS company_name " +
                "FROM repair_request rr JOIN vehicle v ON v.vh_id = rr.vh_id " +
                "JOIN contract c ON c.ct_id = rr.ct_id JOIN repair_company rp ON rp.rp_id = c.rp_id " +
                "ORDER BY rr.rr_id",
                new[] { "ИД", "Описание поломки", "Цена ремонта", "Дата запроса", "Статус", "СИМ ИД", "СИМ", "Договор ИД", "Договор" },
                new[] { "vehicle_number", "company_name" }
            );

            LoadTable(tables[0]);
        }

        private void AddTable(DataGridView grid, string table, string key, string select, string[] headers, string[] readOnly = null) {
            tables.Add(new TableTab {
                Table = table,
                Key = key,
                Select = select,
                Headers = headers,
                ReadOnly = readOnly ?? new string[0],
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
                foreach (var name in table.ReadOnly) {
                    table.Grid.Columns[name].ReadOnly = true;
                }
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

        private void Grid_DataError(object sender, DataGridViewDataErrorEventArgs e) {
            e.ThrowException = false;
            if (e.Context == (DataGridViewDataErrorContexts.Parsing | DataGridViewDataErrorContexts.Commit)) {
                MessageBox.Show(
                    "Введено некорректное значение.",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning
                );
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
                .Where(c => c.ColumnName != table.Key && !table.ReadOnly.Contains(c.ColumnName))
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
                new[] { "СИМ ИД", "СИМ", "Тип", "Описание поломки", "Стоимость ремонта", "Статус заявки" }
            );
        }

        private void BtnReportExpired_Click(object sender, EventArgs e) {
            ShowReport(
                "SELECT * FROM get_expired_contracts()",
                new[] { "Договор ИД", "Ремонтная компания", "Дата начала", "Дата окончания" }
            );
        }

        private void BtnReportOverdue_Click(object sender, EventArgs e) {
            ShowReport(
                "SELECT * FROM get_overdue_rents()",
                new[] { "ИД аренды", "СИМ", "СИМ ИД", "Клиент", "Клиент ИД", "Дата аренды", "Просрочка" }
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
