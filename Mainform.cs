using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SQLite;
using MovieBase.Methods;

namespace MovieBase {
  public partial class Mainform : Form {
    private string connectionString = $"Data Source={AppDomain.CurrentDomain.BaseDirectory}Films.db;Version=3;";
    public Mainform() {
      InitializeComponent();
      LoadMovies();
    }
    private void LoadMovies() {
      dgvMovies.DataSource = SQL.ExecuteQuery(connectionString, Queries.SelectAllMovies);
    }
    private void btnAdd_Click(object sender, EventArgs e) {
      var parameters = SQLParameters.ForInsert(txtName.Text, txtAuthor.Text, txtYear.Text);
      SQL.ExecuteNonQuery(connectionString, Queries.InsertMovie, parameters);
      LoadMovies();
    }
    private void dgvMovies_SelectionChanged(object sender, EventArgs e) {
      if (dgvMovies.SelectedRows.Count == 0) return;

      DataGridViewRow row = dgvMovies.SelectedRows[0];
      txtName.Text = row.Cells["name"].Value?.ToString() ?? "";
      txtAuthor.Text = row.Cells["author"].Value?.ToString() ?? "";
      txtYear.Text = row.Cells["year"].Value?.ToString() ?? "";
    }
    private int GetSelectedId() {
      if (dgvMovies.SelectedRows.Count == 0) return -1;
      return Convert.ToInt32(dgvMovies.SelectedRows[0].Cells["id"].Value);
    }
    private void btnChange_Click(object sender, EventArgs e) {
      int id = GetSelectedId();
      if (id == -1) return;

      var parameters = SQLParameters.ForUpdate(id, txtName.Text, txtAuthor.Text, txtYear.Text);
      SQL.ExecuteNonQuery(connectionString, Queries.UpdateMovie, parameters);
      LoadMovies();
    }
    private void btnDelete_Click(object sender, EventArgs e) {
      int id = GetSelectedId();
      if (id == -1) return;

      var parameters = SQLParameters.ForDelete(id);
      SQL.ExecuteNonQuery(connectionString, Queries.DeleteMovie, parameters);
      LoadMovies();
    }
    private void btnSearch_Click(object sender, EventArgs e) {
      var parameters = SQLParameters.ForSearch(txtName.Text, txtAuthor.Text, txtYear.Text);
      dgvMovies.DataSource = SQL.ExecuteQuery(connectionString, Queries.SearchMovies, parameters);
    }
    private void btnClear_Click(object sender, EventArgs e) {
      txtName.Clear();
      txtAuthor.Clear();
      txtYear.Clear();
      LoadMovies();
    }
  }
}