namespace MovieBase
{
    partial class Mainform
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
      this.dgvMovies = new System.Windows.Forms.DataGridView();
      this.btnAdd = new System.Windows.Forms.Button();
      this.btnChange = new System.Windows.Forms.Button();
      this.btnDelete = new System.Windows.Forms.Button();
      this.txtName = new System.Windows.Forms.TextBox();
      this.label1 = new System.Windows.Forms.Label();
      this.btnSearch = new System.Windows.Forms.Button();
      this.label2 = new System.Windows.Forms.Label();
      this.txtAuthor = new System.Windows.Forms.TextBox();
      this.btnClear = new System.Windows.Forms.Button();
      this.label3 = new System.Windows.Forms.Label();
      this.txtYear = new System.Windows.Forms.TextBox();
      ((System.ComponentModel.ISupportInitialize)(this.dgvMovies)).BeginInit();
      this.SuspendLayout();
      // 
      // dgvMovies
      // 
      this.dgvMovies.AllowUserToResizeColumns = false;
      this.dgvMovies.AllowUserToResizeRows = false;
      this.dgvMovies.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
      this.dgvMovies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dgvMovies.Dock = System.Windows.Forms.DockStyle.Right;
      this.dgvMovies.Location = new System.Drawing.Point(231, 0);
      this.dgvMovies.Margin = new System.Windows.Forms.Padding(4);
      this.dgvMovies.Name = "dgvMovies";
      this.dgvMovies.RowHeadersWidth = 51;
      this.dgvMovies.Size = new System.Drawing.Size(833, 641);
      this.dgvMovies.TabIndex = 0;
      this.dgvMovies.SelectionChanged += new System.EventHandler(this.dgvMovies_SelectionChanged);
      // 
      // btnAdd
      // 
      this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.btnAdd.Location = new System.Drawing.Point(13, 424);
      this.btnAdd.Margin = new System.Windows.Forms.Padding(4);
      this.btnAdd.Name = "btnAdd";
      this.btnAdd.Size = new System.Drawing.Size(200, 62);
      this.btnAdd.TabIndex = 1;
      this.btnAdd.Text = "Добавить";
      this.btnAdd.UseVisualStyleBackColor = true;
      this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
      // 
      // btnChange
      // 
      this.btnChange.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.btnChange.Location = new System.Drawing.Point(13, 493);
      this.btnChange.Margin = new System.Windows.Forms.Padding(4);
      this.btnChange.Name = "btnChange";
      this.btnChange.Size = new System.Drawing.Size(200, 62);
      this.btnChange.TabIndex = 2;
      this.btnChange.Text = "Изменить";
      this.btnChange.UseVisualStyleBackColor = true;
      this.btnChange.Click += new System.EventHandler(this.btnChange_Click);
      // 
      // btnDelete
      // 
      this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.btnDelete.Location = new System.Drawing.Point(13, 562);
      this.btnDelete.Margin = new System.Windows.Forms.Padding(4);
      this.btnDelete.Name = "btnDelete";
      this.btnDelete.Size = new System.Drawing.Size(200, 62);
      this.btnDelete.TabIndex = 3;
      this.btnDelete.Text = "Удалить";
      this.btnDelete.UseVisualStyleBackColor = true;
      this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
      // 
      // txtName
      // 
      this.txtName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.txtName.Location = new System.Drawing.Point(16, 54);
      this.txtName.Margin = new System.Windows.Forms.Padding(4);
      this.txtName.Name = "txtName";
      this.txtName.Size = new System.Drawing.Size(208, 28);
      this.txtName.TabIndex = 4;
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label1.Location = new System.Drawing.Point(16, 28);
      this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(97, 24);
      this.label1.TabIndex = 5;
      this.label1.Text = "Название";
      // 
      // btnSearch
      // 
      this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.btnSearch.Location = new System.Drawing.Point(13, 355);
      this.btnSearch.Margin = new System.Windows.Forms.Padding(4);
      this.btnSearch.Name = "btnSearch";
      this.btnSearch.Size = new System.Drawing.Size(200, 62);
      this.btnSearch.TabIndex = 10;
      this.btnSearch.Text = "Найти";
      this.btnSearch.UseVisualStyleBackColor = true;
      this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label2.Location = new System.Drawing.Point(16, 99);
      this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(66, 24);
      this.label2.TabIndex = 12;
      this.label2.Text = "Автор";
      // 
      // txtAuthor
      // 
      this.txtAuthor.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.txtAuthor.Location = new System.Drawing.Point(16, 125);
      this.txtAuthor.Margin = new System.Windows.Forms.Padding(4);
      this.txtAuthor.Name = "txtAuthor";
      this.txtAuthor.Size = new System.Drawing.Size(208, 28);
      this.txtAuthor.TabIndex = 11;
      // 
      // btnClear
      // 
      this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.btnClear.Location = new System.Drawing.Point(13, 285);
      this.btnClear.Margin = new System.Windows.Forms.Padding(4);
      this.btnClear.Name = "btnClear";
      this.btnClear.Size = new System.Drawing.Size(200, 62);
      this.btnClear.TabIndex = 13;
      this.btnClear.Text = "Очистить";
      this.btnClear.UseVisualStyleBackColor = true;
      this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.label3.Location = new System.Drawing.Point(16, 169);
      this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(44, 24);
      this.label3.TabIndex = 14;
      this.label3.Text = "Год";
      // 
      // txtYear
      // 
      this.txtYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
      this.txtYear.Location = new System.Drawing.Point(16, 197);
      this.txtYear.Margin = new System.Windows.Forms.Padding(4);
      this.txtYear.Name = "txtYear";
      this.txtYear.Size = new System.Drawing.Size(208, 28);
      this.txtYear.TabIndex = 15;
      // 
      // Mainform
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(1064, 641);
      this.Controls.Add(this.txtYear);
      this.Controls.Add(this.label3);
      this.Controls.Add(this.btnClear);
      this.Controls.Add(this.label2);
      this.Controls.Add(this.txtAuthor);
      this.Controls.Add(this.btnSearch);
      this.Controls.Add(this.label1);
      this.Controls.Add(this.txtName);
      this.Controls.Add(this.btnDelete);
      this.Controls.Add(this.btnChange);
      this.Controls.Add(this.btnAdd);
      this.Controls.Add(this.dgvMovies);
      this.Margin = new System.Windows.Forms.Padding(4);
      this.MaximumSize = new System.Drawing.Size(1082, 688);
      this.MinimumSize = new System.Drawing.Size(1082, 688);
      this.Name = "Mainform";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Фильмы";
      ((System.ComponentModel.ISupportInitialize)(this.dgvMovies)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMovies;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnChange;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSearch;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.TextBox txtAuthor;
    private System.Windows.Forms.Button btnClear;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.TextBox txtYear;
  }
}

