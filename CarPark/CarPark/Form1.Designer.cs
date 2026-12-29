namespace CarPark
{
    partial class MainForm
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
            this.labelBrand = new System.Windows.Forms.Label();
            this.textBrand = new System.Windows.Forms.TextBox();
            this.labelSpeed = new System.Windows.Forms.Label();
            this.numericMaxSpeed = new System.Windows.Forms.NumericUpDown();
            this.labelBody = new System.Windows.Forms.Label();
            this.comboBoxBodyType = new System.Windows.Forms.ComboBox();
            this.buttonUpgrade = new System.Windows.Forms.Button();
            this.buttonClear = new System.Windows.Forms.Button();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.listBoxCars = new System.Windows.Forms.ListBox();
            this.labelDetails = new System.Windows.Forms.Label();
            this.labelPower = new System.Windows.Forms.Label();
            this.numericEnginePower = new System.Windows.Forms.NumericUpDown();
            this.buttonCreateFleet = new System.Windows.Forms.Button();
            this.labellFleetName = new System.Windows.Forms.Label();
            this.textBoxFleetName = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericMaxSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericEnginePower)).BeginInit();
            this.SuspendLayout();
            // 
            // labelBrand
            // 
            this.labelBrand.AutoSize = true;
            this.labelBrand.Location = new System.Drawing.Point(20, 20);
            this.labelBrand.Name = "labelBrand";
            this.labelBrand.Size = new System.Drawing.Size(40, 13);
            this.labelBrand.TabIndex = 0;
            this.labelBrand.Text = "Марка";
            // 
            // textBrand
            // 
            this.textBrand.Location = new System.Drawing.Point(120, 20);
            this.textBrand.Name = "textBrand";
            this.textBrand.Size = new System.Drawing.Size(100, 20);
            this.textBrand.TabIndex = 1;
            // 
            // labelSpeed
            // 
            this.labelSpeed.AutoSize = true;
            this.labelSpeed.Location = new System.Drawing.Point(20, 60);
            this.labelSpeed.Name = "labelSpeed";
            this.labelSpeed.Size = new System.Drawing.Size(90, 13);
            this.labelSpeed.TabIndex = 2;
            this.labelSpeed.Text = "Макс. скорость:";
            // 
            // numericMaxSpeed
            // 
            this.numericMaxSpeed.Location = new System.Drawing.Point(150, 60);
            this.numericMaxSpeed.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numericMaxSpeed.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericMaxSpeed.Name = "numericMaxSpeed";
            this.numericMaxSpeed.Size = new System.Drawing.Size(120, 20);
            this.numericMaxSpeed.TabIndex = 3;
            this.numericMaxSpeed.Value = new decimal(new int[] {
            200,
            0,
            0,
            0});
            // 
            // labelBody
            // 
            this.labelBody.AutoSize = true;
            this.labelBody.Location = new System.Drawing.Point(20, 140);
            this.labelBody.Name = "labelBody";
            this.labelBody.Size = new System.Drawing.Size(67, 13);
            this.labelBody.TabIndex = 4;
            this.labelBody.Text = "Тип кузова:";
            // 
            // comboBoxBodyType
            // 
            this.comboBoxBodyType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxBodyType.FormattingEnabled = true;
            this.comboBoxBodyType.Location = new System.Drawing.Point(150, 140);
            this.comboBoxBodyType.Name = "comboBoxBodyType";
            this.comboBoxBodyType.Size = new System.Drawing.Size(121, 21);
            this.comboBoxBodyType.TabIndex = 5;
            // 
            // buttonUpgrade
            // 
            this.buttonUpgrade.Location = new System.Drawing.Point(260, 180);
            this.buttonUpgrade.Name = "buttonUpgrade";
            this.buttonUpgrade.Size = new System.Drawing.Size(75, 23);
            this.buttonUpgrade.TabIndex = 6;
            this.buttonUpgrade.Text = "Улучшить";
            this.buttonUpgrade.UseVisualStyleBackColor = true;
            this.buttonUpgrade.Click += new System.EventHandler(this.buttonUpgrade_Click_1);
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(392, 180);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(159, 23);
            this.buttonClear.TabIndex = 7;
            this.buttonClear.Text = "Очистить список";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click_1);
            // 
            // buttonAdd
            // 
            this.buttonAdd.Location = new System.Drawing.Point(20, 180);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(182, 23);
            this.buttonAdd.TabIndex = 8;
            this.buttonAdd.Text = "Добавить автомобиль";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click_1);
            // 
            // listBoxCars
            // 
            this.listBoxCars.FormattingEnabled = true;
            this.listBoxCars.Location = new System.Drawing.Point(20, 220);
            this.listBoxCars.Name = "listBoxCars";
            this.listBoxCars.Size = new System.Drawing.Size(279, 186);
            this.listBoxCars.TabIndex = 9;
            this.listBoxCars.SelectedIndexChanged += new System.EventHandler(this.listBoxCars_SelectedIndexChanged);
            // 
            // labelDetails
            // 
            this.labelDetails.AutoSize = true;
            this.labelDetails.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelDetails.Location = new System.Drawing.Point(433, 293);
            this.labelDetails.Name = "labelDetails";
            this.labelDetails.Size = new System.Drawing.Size(37, 15);
            this.labelDetails.TabIndex = 10;
            this.labelDetails.Text = "label1";
            // 
            // labelPower
            // 
            this.labelPower.AutoSize = true;
            this.labelPower.Location = new System.Drawing.Point(430, 59);
            this.labelPower.Name = "labelPower";
            this.labelPower.Size = new System.Drawing.Size(63, 13);
            this.labelPower.TabIndex = 11;
            this.labelPower.Text = "Мощность:";
            // 
            // numericEnginePower
            // 
            this.numericEnginePower.Location = new System.Drawing.Point(573, 60);
            this.numericEnginePower.Name = "numericEnginePower";
            this.numericEnginePower.Size = new System.Drawing.Size(120, 20);
            this.numericEnginePower.TabIndex = 12;
            // 
            // buttonCreateFleet
            // 
            this.buttonCreateFleet.Location = new System.Drawing.Point(604, 261);
            this.buttonCreateFleet.Name = "buttonCreateFleet";
            this.buttonCreateFleet.Size = new System.Drawing.Size(157, 23);
            this.buttonCreateFleet.TabIndex = 13;
            this.buttonCreateFleet.Text = "Создать автопарк";
            this.buttonCreateFleet.UseVisualStyleBackColor = true;
            this.buttonCreateFleet.Click += new System.EventHandler(this.buttonCreateFleet_Click);
            // 
            // labellFleetName
            // 
            this.labellFleetName.AutoSize = true;
            this.labellFleetName.Location = new System.Drawing.Point(506, 227);
            this.labellFleetName.Name = "labellFleetName";
            this.labellFleetName.Size = new System.Drawing.Size(116, 13);
            this.labellFleetName.TabIndex = 14;
            this.labellFleetName.Text = "Название автопарка:";
            // 
            // textBoxFleetName
            // 
            this.textBoxFleetName.Location = new System.Drawing.Point(628, 220);
            this.textBoxFleetName.Name = "textBoxFleetName";
            this.textBoxFleetName.Size = new System.Drawing.Size(100, 20);
            this.textBoxFleetName.TabIndex = 15;
            this.textBoxFleetName.TabStop = false;
            this.textBoxFleetName.Text = "Центральный";
            // 
            // btnSave
            // 
            this.btnSave.AutoSize = true;
            this.btnSave.Location = new System.Drawing.Point(573, 345);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 16;
            this.btnSave.Text = "Загрузить";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(392, 345);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(75, 23);
            this.btnLoad.TabIndex = 17;
            this.btnLoad.Text = "Сохранить";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.textBoxFleetName);
            this.Controls.Add(this.labellFleetName);
            this.Controls.Add(this.buttonCreateFleet);
            this.Controls.Add(this.numericEnginePower);
            this.Controls.Add(this.labelPower);
            this.Controls.Add(this.labelDetails);
            this.Controls.Add(this.listBoxCars);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.buttonUpgrade);
            this.Controls.Add(this.comboBoxBodyType);
            this.Controls.Add(this.labelBody);
            this.Controls.Add(this.numericMaxSpeed);
            this.Controls.Add(this.labelSpeed);
            this.Controls.Add(this.textBrand);
            this.Controls.Add(this.labelBrand);
            this.Name = "MainForm";
            this.Text = "Автопарк";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericMaxSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericEnginePower)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelBrand;
        private System.Windows.Forms.TextBox textBrand;
        private System.Windows.Forms.Label labelSpeed;
        private System.Windows.Forms.NumericUpDown numericMaxSpeed;
        private System.Windows.Forms.Label labelBody;
        private System.Windows.Forms.ComboBox comboBoxBodyType;
        private System.Windows.Forms.Button buttonUpgrade;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.ListBox listBoxCars;
        private System.Windows.Forms.Label labelDetails;
        private System.Windows.Forms.Label labelPower;
        private System.Windows.Forms.NumericUpDown numericEnginePower;
        private System.Windows.Forms.Button buttonCreateFleet;
        private System.Windows.Forms.Label labellFleetName;
        private System.Windows.Forms.TextBox textBoxFleetName;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnLoad;
    }
}

