namespace BazaDannih
{
    partial class Form1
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnDeleteEvent = new System.Windows.Forms.Button();
            this.btnAddEvent = new System.Windows.Forms.Button();
            this.btnSaveEvents = new System.Windows.Forms.Button();
            this.btnLoadEvents = new System.Windows.Forms.Button();
            this.dataGridViewEvents = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnDeleteCity = new System.Windows.Forms.Button();
            this.btnAddCity = new System.Windows.Forms.Button();
            this.btnSaveCities = new System.Windows.Forms.Button();
            this.btnLoadCities = new System.Windows.Forms.Button();
            this.dataGridViewCities = new System.Windows.Forms.DataGridView();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.dataGridViewReport = new System.Windows.Forms.DataGridView();
            this.btnRunReport = new System.Windows.Forms.Button();
            this.txtCityName = new System.Windows.Forms.TextBox();
            this.lblCityName = new System.Windows.Forms.Label();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.dataGridViewProcedure = new System.Windows.Forms.DataGridView();
            this.btnRunProcedure = new System.Windows.Forms.Button();
            this.txtProcedureCity = new System.Windows.Forms.TextBox();
            this.lblProcedureCity = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEvents)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCities)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReport)).BeginInit();
            this.tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProcedure)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 450);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.panel1);
            this.tabPage1.Controls.Add(this.dataGridViewEvents);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(792, 421);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Мероприятия";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnDeleteEvent);
            this.panel1.Controls.Add(this.btnAddEvent);
            this.panel1.Controls.Add(this.btnSaveEvents);
            this.panel1.Controls.Add(this.btnLoadEvents);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(3, 309);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(786, 109);
            this.panel1.TabIndex = 1;
            // 
            // btnDeleteEvent
            // 
            this.btnDeleteEvent.Location = new System.Drawing.Point(456, 26);
            this.btnDeleteEvent.Name = "btnDeleteEvent";
            this.btnDeleteEvent.Size = new System.Drawing.Size(141, 56);
            this.btnDeleteEvent.TabIndex = 3;
            this.btnDeleteEvent.Text = "Удалить";
            this.btnDeleteEvent.UseVisualStyleBackColor = true;
            this.btnDeleteEvent.Click += new System.EventHandler(this.btnDeleteEvent_Click);
            // 
            // btnAddEvent
            // 
            this.btnAddEvent.Location = new System.Drawing.Point(309, 26);
            this.btnAddEvent.Name = "btnAddEvent";
            this.btnAddEvent.Size = new System.Drawing.Size(141, 56);
            this.btnAddEvent.TabIndex = 2;
            this.btnAddEvent.Text = "Добавить";
            this.btnAddEvent.UseVisualStyleBackColor = true;
            this.btnAddEvent.Click += new System.EventHandler(this.btnAddEvent_Click);
            // 
            // btnSaveEvents
            // 
            this.btnSaveEvents.Location = new System.Drawing.Point(162, 26);
            this.btnSaveEvents.Name = "btnSaveEvents";
            this.btnSaveEvents.Size = new System.Drawing.Size(141, 56);
            this.btnSaveEvents.TabIndex = 1;
            this.btnSaveEvents.Text = "Сохранить";
            this.btnSaveEvents.UseVisualStyleBackColor = true;
            this.btnSaveEvents.Click += new System.EventHandler(this.btnSaveEvents_Click);
            // 
            // btnLoadEvents
            // 
            this.btnLoadEvents.Location = new System.Drawing.Point(15, 26);
            this.btnLoadEvents.Name = "btnLoadEvents";
            this.btnLoadEvents.Size = new System.Drawing.Size(141, 56);
            this.btnLoadEvents.TabIndex = 0;
            this.btnLoadEvents.Text = "Загрузить";
            this.btnLoadEvents.UseVisualStyleBackColor = true;
            this.btnLoadEvents.Click += new System.EventHandler(this.btnLoadEvents_Click);
            // 
            // dataGridViewEvents
            // 
            this.dataGridViewEvents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewEvents.Dock = System.Windows.Forms.DockStyle.Top;
            this.dataGridViewEvents.Location = new System.Drawing.Point(3, 3);
            this.dataGridViewEvents.Name = "dataGridViewEvents";
            this.dataGridViewEvents.RowHeadersWidth = 51;
            this.dataGridViewEvents.RowTemplate.Height = 24;
            this.dataGridViewEvents.Size = new System.Drawing.Size(786, 300);
            this.dataGridViewEvents.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.panel2);
            this.tabPage2.Controls.Add(this.dataGridViewCities);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(792, 421);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Города";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnDeleteCity);
            this.panel2.Controls.Add(this.btnAddCity);
            this.panel2.Controls.Add(this.btnSaveCities);
            this.panel2.Controls.Add(this.btnLoadCities);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(3, 309);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(786, 109);
            this.panel2.TabIndex = 1;
            // 
            // btnDeleteCity
            // 
            this.btnDeleteCity.Location = new System.Drawing.Point(457, 23);
            this.btnDeleteCity.Name = "btnDeleteCity";
            this.btnDeleteCity.Size = new System.Drawing.Size(140, 57);
            this.btnDeleteCity.TabIndex = 3;
            this.btnDeleteCity.Text = "Удалить";
            this.btnDeleteCity.UseVisualStyleBackColor = true;
            this.btnDeleteCity.Click += new System.EventHandler(this.btnDeleteCity_Click);
            // 
            // btnAddCity
            // 
            this.btnAddCity.Location = new System.Drawing.Point(311, 23);
            this.btnAddCity.Name = "btnAddCity";
            this.btnAddCity.Size = new System.Drawing.Size(140, 57);
            this.btnAddCity.TabIndex = 2;
            this.btnAddCity.Text = "Добавить";
            this.btnAddCity.UseVisualStyleBackColor = true;
            this.btnAddCity.Click += new System.EventHandler(this.btnAddCity_Click);
            // 
            // btnSaveCities
            // 
            this.btnSaveCities.Location = new System.Drawing.Point(165, 23);
            this.btnSaveCities.Name = "btnSaveCities";
            this.btnSaveCities.Size = new System.Drawing.Size(140, 57);
            this.btnSaveCities.TabIndex = 1;
            this.btnSaveCities.Text = "Сохранить";
            this.btnSaveCities.UseVisualStyleBackColor = true;
            this.btnSaveCities.Click += new System.EventHandler(this.btnSaveCities_Click);
            // 
            // btnLoadCities
            // 
            this.btnLoadCities.Location = new System.Drawing.Point(19, 23);
            this.btnLoadCities.Name = "btnLoadCities";
            this.btnLoadCities.Size = new System.Drawing.Size(140, 57);
            this.btnLoadCities.TabIndex = 0;
            this.btnLoadCities.Text = "Загрузить";
            this.btnLoadCities.UseVisualStyleBackColor = true;
            this.btnLoadCities.Click += new System.EventHandler(this.btnLoadCities_Click);
            // 
            // dataGridViewCities
            // 
            this.dataGridViewCities.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCities.Dock = System.Windows.Forms.DockStyle.Top;
            this.dataGridViewCities.Location = new System.Drawing.Point(3, 3);
            this.dataGridViewCities.Name = "dataGridViewCities";
            this.dataGridViewCities.RowHeadersWidth = 51;
            this.dataGridViewCities.RowTemplate.Height = 24;
            this.dataGridViewCities.Size = new System.Drawing.Size(786, 300);
            this.dataGridViewCities.TabIndex = 0;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.dataGridViewReport);
            this.tabPage3.Controls.Add(this.btnRunReport);
            this.tabPage3.Controls.Add(this.txtCityName);
            this.tabPage3.Controls.Add(this.lblCityName);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(792, 421);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "SQL Отчёт";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // dataGridViewReport
            // 
            this.dataGridViewReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewReport.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dataGridViewReport.Location = new System.Drawing.Point(3, 34);
            this.dataGridViewReport.Name = "dataGridViewReport";
            this.dataGridViewReport.RowHeadersWidth = 51;
            this.dataGridViewReport.RowTemplate.Height = 24;
            this.dataGridViewReport.Size = new System.Drawing.Size(786, 384);
            this.dataGridViewReport.TabIndex = 3;
            // 
            // btnRunReport
            // 
            this.btnRunReport.Location = new System.Drawing.Point(236, 5);
            this.btnRunReport.Name = "btnRunReport";
            this.btnRunReport.Size = new System.Drawing.Size(158, 23);
            this.btnRunReport.TabIndex = 2;
            this.btnRunReport.Text = "Выполнить запрос";
            this.btnRunReport.UseVisualStyleBackColor = true;
            this.btnRunReport.Click += new System.EventHandler(this.btnRunReport_Click);
            // 
            // txtCityName
            // 
            this.txtCityName.Location = new System.Drawing.Point(121, 6);
            this.txtCityName.Name = "txtCityName";
            this.txtCityName.Size = new System.Drawing.Size(100, 22);
            this.txtCityName.TabIndex = 1;
            // 
            // lblCityName
            // 
            this.lblCityName.AutoSize = true;
            this.lblCityName.Location = new System.Drawing.Point(8, 9);
            this.lblCityName.Name = "lblCityName";
            this.lblCityName.Size = new System.Drawing.Size(107, 16);
            this.lblCityName.TabIndex = 0;
            this.lblCityName.Text = "Введите город:";
            this.lblCityName.Click += new System.EventHandler(this.label1_Click);
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.dataGridViewProcedure);
            this.tabPage4.Controls.Add(this.btnRunProcedure);
            this.tabPage4.Controls.Add(this.txtProcedureCity);
            this.tabPage4.Controls.Add(this.lblProcedureCity);
            this.tabPage4.Location = new System.Drawing.Point(4, 25);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(792, 421);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Процедура";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // dataGridViewProcedure
            // 
            this.dataGridViewProcedure.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewProcedure.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dataGridViewProcedure.Location = new System.Drawing.Point(3, 38);
            this.dataGridViewProcedure.Name = "dataGridViewProcedure";
            this.dataGridViewProcedure.RowHeadersWidth = 51;
            this.dataGridViewProcedure.RowTemplate.Height = 24;
            this.dataGridViewProcedure.Size = new System.Drawing.Size(786, 380);
            this.dataGridViewProcedure.TabIndex = 3;
            // 
            // btnRunProcedure
            // 
            this.btnRunProcedure.Location = new System.Drawing.Point(336, 9);
            this.btnRunProcedure.Name = "btnRunProcedure";
            this.btnRunProcedure.Size = new System.Drawing.Size(157, 23);
            this.btnRunProcedure.TabIndex = 2;
            this.btnRunProcedure.Text = "Вызвать процедуру";
            this.btnRunProcedure.UseVisualStyleBackColor = true;
            this.btnRunProcedure.Click += new System.EventHandler(this.btnRunProcedure_Click);
            // 
            // txtProcedureCity
            // 
            this.txtProcedureCity.Location = new System.Drawing.Point(221, 9);
            this.txtProcedureCity.Name = "txtProcedureCity";
            this.txtProcedureCity.Size = new System.Drawing.Size(100, 22);
            this.txtProcedureCity.TabIndex = 1;
            // 
            // lblProcedureCity
            // 
            this.lblProcedureCity.AutoSize = true;
            this.lblProcedureCity.Location = new System.Drawing.Point(6, 12);
            this.lblProcedureCity.Name = "lblProcedureCity";
            this.lblProcedureCity.Size = new System.Drawing.Size(209, 16);
            this.lblProcedureCity.TabIndex = 0;
            this.lblProcedureCity.Text = "Введите город для процедуры:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEvents)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCities)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReport)).EndInit();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProcedure)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dataGridViewEvents;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.Button btnDeleteEvent;
        private System.Windows.Forms.Button btnAddEvent;
        private System.Windows.Forms.Button btnSaveEvents;
        private System.Windows.Forms.Button btnLoadEvents;
        private System.Windows.Forms.DataGridView dataGridViewCities;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnDeleteCity;
        private System.Windows.Forms.Button btnAddCity;
        private System.Windows.Forms.Button btnSaveCities;
        private System.Windows.Forms.Button btnLoadCities;
        private System.Windows.Forms.Label lblCityName;
        private System.Windows.Forms.DataGridView dataGridViewReport;
        private System.Windows.Forms.Button btnRunReport;
        private System.Windows.Forms.TextBox txtCityName;
        private System.Windows.Forms.DataGridView dataGridViewProcedure;
        private System.Windows.Forms.Button btnRunProcedure;
        private System.Windows.Forms.TextBox txtProcedureCity;
        private System.Windows.Forms.Label lblProcedureCity;
    }
}

