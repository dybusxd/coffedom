namespace CoffeeDomTerminal
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBrandTitle;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.TableLayoutPanel tlpLeft;
        private System.Windows.Forms.TableLayoutPanel tlpRight;
        private System.Windows.Forms.TableLayoutPanel tlpInputRow;
        private System.Windows.Forms.DataGridView dgvMenu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.TextBox tbDrinkCode;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.PictureBox picHint;
        private System.Windows.Forms.Button btnHelp;
        private System.Windows.Forms.Label lblOrderHeader;
        private System.Windows.Forms.ListBox lbOrder;
        private System.Windows.Forms.GroupBox gbVolume;
        private System.Windows.Forms.RadioButton rb120;
        private System.Windows.Forms.RadioButton rb180;
        private System.Windows.Forms.RadioButton rb200;
        private System.Windows.Forms.RadioButton rb210;
        private System.Windows.Forms.RadioButton rb250;
        private System.Windows.Forms.RadioButton rb300;
        private System.Windows.Forms.ComboBox cbNote;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.RichTextBox rtfDoc;
        private System.Windows.Forms.Timer tmrAnimation;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblBrandSub = new Label();
            lblBrandTitle = new Label();
            tlpMain = new TableLayoutPanel();
            tlpLeft = new TableLayoutPanel();
            dgvMenu = new DataGridView();
            colCode = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            tlpInputRow = new TableLayoutPanel();
            tbDrinkCode = new TextBox();
            btnAdd = new Button();
            picHint = new PictureBox();
            btnHelp = new Button();
            tlpRight = new TableLayoutPanel();
            lblOrderHeader = new Label();
            lbOrder = new ListBox();
            gbVolume = new GroupBox();
            rb120 = new RadioButton();
            rb180 = new RadioButton();
            rb200 = new RadioButton();
            rb210 = new RadioButton();
            rb250 = new RadioButton();
            rb300 = new RadioButton();
            cbNote = new ComboBox();
            btnRemove = new Button();
            lblTotal = new Label();
            btnPay = new Button();
            lblStatus = new Label();
            rtfDoc = new RichTextBox();
            tmrAnimation = new System.Windows.Forms.Timer(components);
            pnlHeader.SuspendLayout();
            tlpMain.SuspendLayout();
            tlpLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMenu).BeginInit();
            tlpInputRow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picHint).BeginInit();
            tlpRight.SuspendLayout();
            gbVolume.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(44, 27, 20);
            pnlHeader.Controls.Add(lblBrandSub);
            pnlHeader.Controls.Add(lblBrandTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(16, 0, 16, 0);
            pnlHeader.Size = new Size(1060, 56);
            pnlHeader.TabIndex = 3;
            // 
            // lblBrandSub
            // 
            lblBrandSub.AutoSize = true;
            lblBrandSub.Dock = DockStyle.Right;
            lblBrandSub.Font = new Font("Segoe UI", 10F);
            lblBrandSub.ForeColor = Color.FromArgb(224, 210, 195);
            lblBrandSub.Location = new Point(639, 0);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(405, 19);
            lblBrandSub.TabIndex = 0;
            lblBrandSub.Text = "Терминал самообслуживания • F1 — Справка • Esc — Отмена";
            lblBrandSub.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblBrandTitle
            // 
            lblBrandTitle.AutoSize = true;
            lblBrandTitle.Dock = DockStyle.Left;
            lblBrandTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblBrandTitle.ForeColor = Color.FromArgb(238, 184, 104);
            lblBrandTitle.Location = new Point(16, 0);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(269, 30);
            lblBrandTitle.TabIndex = 1;
            lblBrandTitle.Text = "КОФЕЙНЯ «КОФЕДОМ»";
            lblBrandTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 2;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            tlpMain.Controls.Add(tlpLeft, 0, 0);
            tlpMain.Controls.Add(tlpRight, 1, 0);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 56);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(12);
            tlpMain.RowCount = 1;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(1060, 590);
            tlpMain.TabIndex = 1;
            // 
            // tlpLeft
            // 
            tlpLeft.ColumnCount = 1;
            tlpLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLeft.Controls.Add(dgvMenu, 0, 0);
            tlpLeft.Controls.Add(tlpInputRow, 0, 1);
            tlpLeft.Controls.Add(picHint, 0, 2);
            tlpLeft.Controls.Add(btnHelp, 0, 3);
            tlpLeft.Dock = DockStyle.Fill;
            tlpLeft.Location = new Point(12, 12);
            tlpLeft.Margin = new Padding(0, 0, 8, 0);
            tlpLeft.Name = "tlpLeft";
            tlpLeft.RowCount = 4;
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 165F));
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tlpLeft.Size = new Size(530, 566);
            tlpLeft.TabIndex = 0;
            // 
            // dgvMenu
            // 
            dgvMenu.AllowUserToAddRows = false;
            dgvMenu.AllowUserToDeleteRows = false;
            dgvMenu.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(252, 248, 242);
            dgvMenu.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvMenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMenu.BackgroundColor = Color.White;
            dgvMenu.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvMenu.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(92, 64, 51);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(92, 64, 51);
            dgvMenu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvMenu.ColumnHeadersHeight = 36;
            dgvMenu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMenu.Columns.AddRange(new DataGridViewColumn[] { colCode, colName, colCategory, colPrice });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(44, 27, 20);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(245, 224, 195);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvMenu.DefaultCellStyle = dataGridViewCellStyle3;
            dgvMenu.Dock = DockStyle.Fill;
            dgvMenu.EnableHeadersVisualStyles = false;
            dgvMenu.GridColor = Color.FromArgb(230, 218, 205);
            dgvMenu.Location = new Point(0, 0);
            dgvMenu.Margin = new Padding(0, 0, 0, 8);
            dgvMenu.MultiSelect = false;
            dgvMenu.Name = "dgvMenu";
            dgvMenu.ReadOnly = true;
            dgvMenu.RowHeadersVisible = false;
            dgvMenu.RowTemplate.Height = 32;
            dgvMenu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMenu.Size = new Size(530, 269);
            dgvMenu.TabIndex = 0;
            // 
            // colCode
            // 
            colCode.FillWeight = 15F;
            colCode.HeaderText = "Код";
            colCode.Name = "colCode";
            colCode.ReadOnly = true;
            // 
            // colName
            // 
            colName.FillWeight = 45F;
            colName.HeaderText = "Наименование";
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.FillWeight = 20F;
            colCategory.HeaderText = "Раздел";
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colPrice
            // 
            colPrice.FillWeight = 20F;
            colPrice.HeaderText = "Цена";
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            // 
            // tlpInputRow
            // 
            tlpInputRow.ColumnCount = 2;
            tlpInputRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpInputRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpInputRow.Controls.Add(tbDrinkCode, 0, 0);
            tlpInputRow.Controls.Add(btnAdd, 1, 0);
            tlpInputRow.Dock = DockStyle.Fill;
            tlpInputRow.Location = new Point(0, 277);
            tlpInputRow.Margin = new Padding(0, 0, 0, 6);
            tlpInputRow.Name = "tlpInputRow";
            tlpInputRow.RowCount = 1;
            tlpInputRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpInputRow.Size = new Size(530, 58);
            tlpInputRow.TabIndex = 1;
            // 
            // tbDrinkCode
            // 
            tbDrinkCode.Dock = DockStyle.Fill;
            tbDrinkCode.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            tbDrinkCode.Location = new Point(0, 8);
            tbDrinkCode.Margin = new Padding(0, 8, 8, 8);
            tbDrinkCode.MaxLength = 3;
            tbDrinkCode.Name = "tbDrinkCode";
            tbDrinkCode.PlaceholderText = "Код (101–206)";
            tbDrinkCode.Size = new Size(204, 36);
            tbDrinkCode.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(198, 125, 62);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Dock = DockStyle.Fill;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(212, 0);
            btnAdd.Margin = new Padding(0);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(318, 58);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "+ Добавить в заказ";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // picHint
            // 
            picHint.BackColor = Color.FromArgb(44, 27, 20);
            picHint.BorderStyle = BorderStyle.FixedSingle;
            picHint.Dock = DockStyle.Fill;
            picHint.Location = new Point(0, 343);
            picHint.Margin = new Padding(0, 2, 0, 6);
            picHint.Name = "picHint";
            picHint.Size = new Size(530, 157);
            picHint.TabIndex = 2;
            picHint.TabStop = false;
            // 
            // btnHelp
            // 
            btnHelp.BackColor = Color.FromArgb(92, 64, 51);
            btnHelp.Cursor = Cursors.Hand;
            btnHelp.Dock = DockStyle.Fill;
            btnHelp.FlatAppearance.BorderSize = 0;
            btnHelp.FlatStyle = FlatStyle.Flat;
            btnHelp.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnHelp.ForeColor = Color.White;
            btnHelp.Location = new Point(0, 506);
            btnHelp.Margin = new Padding(0);
            btnHelp.Name = "btnHelp";
            btnHelp.Size = new Size(530, 60);
            btnHelp.TabIndex = 3;
            btnHelp.Text = "Состав, калорийность и справка";
            btnHelp.UseVisualStyleBackColor = false;
            // 
            // tlpRight
            // 
            tlpRight.ColumnCount = 1;
            tlpRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRight.Controls.Add(lblOrderHeader, 0, 0);
            tlpRight.Controls.Add(lbOrder, 0, 1);
            tlpRight.Controls.Add(gbVolume, 0, 2);
            tlpRight.Controls.Add(btnRemove, 0, 3);
            tlpRight.Controls.Add(lblTotal, 0, 4);
            tlpRight.Controls.Add(btnPay, 0, 5);
            tlpRight.Dock = DockStyle.Fill;
            tlpRight.Location = new Point(558, 12);
            tlpRight.Margin = new Padding(8, 0, 0, 0);
            tlpRight.Name = "tlpRight";
            tlpRight.RowCount = 6;
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 134F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tlpRight.Size = new Size(490, 566);
            tlpRight.TabIndex = 1;
            // 
            // lblOrderHeader
            // 
            lblOrderHeader.BackColor = Color.FromArgb(92, 64, 51);
            lblOrderHeader.Dock = DockStyle.Fill;
            lblOrderHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblOrderHeader.ForeColor = Color.White;
            lblOrderHeader.Location = new Point(0, 0);
            lblOrderHeader.Margin = new Padding(0);
            lblOrderHeader.Name = "lblOrderHeader";
            lblOrderHeader.Padding = new Padding(10, 0, 0, 0);
            lblOrderHeader.Size = new Size(490, 34);
            lblOrderHeader.TabIndex = 0;
            lblOrderHeader.Text = "ВАШ ТЕКУЩИЙ ЗАКАЗ (можно выделить несколько с Ctrl/Shift):";
            lblOrderHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbOrder
            // 
            lbOrder.BackColor = Color.White;
            lbOrder.BorderStyle = BorderStyle.FixedSingle;
            lbOrder.Dock = DockStyle.Fill;
            lbOrder.Font = new Font("Segoe UI", 11F);
            lbOrder.IntegralHeight = false;
            lbOrder.ItemHeight = 20;
            lbOrder.Location = new Point(0, 34);
            lbOrder.Margin = new Padding(0, 0, 0, 6);
            lbOrder.Name = "lbOrder";
            lbOrder.SelectionMode = SelectionMode.MultiExtended;
            lbOrder.Size = new Size(490, 214);
            lbOrder.TabIndex = 1;
            // 
            // gbVolume
            // 
            gbVolume.BackColor = Color.FromArgb(255, 250, 243);
            gbVolume.Controls.Add(rb120);
            gbVolume.Controls.Add(rb180);
            gbVolume.Controls.Add(rb200);
            gbVolume.Controls.Add(rb210);
            gbVolume.Controls.Add(rb250);
            gbVolume.Controls.Add(rb300);
            gbVolume.Controls.Add(cbNote);
            gbVolume.Dock = DockStyle.Fill;
            gbVolume.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbVolume.ForeColor = Color.FromArgb(44, 27, 20);
            gbVolume.Location = new Point(0, 254);
            gbVolume.Margin = new Padding(0, 0, 0, 6);
            gbVolume.Name = "gbVolume";
            gbVolume.Size = new Size(490, 128);
            gbVolume.TabIndex = 2;
            gbVolume.TabStop = false;
            gbVolume.Text = "Объём стаканчика и пожелание к позиции:";
            // 
            // rb120
            // 
            rb120.AutoSize = true;
            rb120.Location = new Point(14, 24);
            rb120.Name = "rb120";
            rb120.Size = new Size(110, 21);
            rb120.TabIndex = 0;
            rb120.Text = "120 мл (-30р)";
            // 
            // rb180
            // 
            rb180.AutoSize = true;
            rb180.Location = new Point(168, 24);
            rb180.Name = "rb180";
            rb180.Size = new Size(110, 21);
            rb180.TabIndex = 1;
            rb180.Text = "180 мл (-15р)";
            // 
            // rb200
            // 
            rb200.AutoSize = true;
            rb200.Checked = true;
            rb200.Location = new Point(322, 24);
            rb200.Name = "rb200";
            rb200.Size = new Size(111, 21);
            rb200.TabIndex = 2;
            rb200.TabStop = true;
            rb200.Text = "200 мл (база)";
            // 
            // rb210
            // 
            rb210.AutoSize = true;
            rb210.Location = new Point(14, 52);
            rb210.Name = "rb210";
            rb210.Size = new Size(114, 21);
            rb210.TabIndex = 3;
            rb210.Text = "210 мл (+10р)";
            // 
            // rb250
            // 
            rb250.AutoSize = true;
            rb250.Location = new Point(168, 52);
            rb250.Name = "rb250";
            rb250.Size = new Size(114, 21);
            rb250.TabIndex = 4;
            rb250.Text = "250 мл (+25р)";
            // 
            // rb300
            // 
            rb300.AutoSize = true;
            rb300.Location = new Point(322, 52);
            rb300.Name = "rb300";
            rb300.Size = new Size(114, 21);
            rb300.TabIndex = 5;
            rb300.Text = "300 мл (+50р)";
            // 
            // cbNote
            // 
            cbNote.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cbNote.Font = new Font("Segoe UI", 10F);
            cbNote.Items.AddRange(new object[] { "Без пожеланий", "Без сахара", "С корицей", "Ванильный сироп", "Карамельный сироп", "Без пенки", "Погорячее", "На вынос с крышкой", "Подогреть выпечку" });
            cbNote.Location = new Point(14, 84);
            cbNote.Name = "cbNote";
            cbNote.Size = new Size(462, 25);
            cbNote.TabIndex = 6;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.FromArgb(192, 57, 43);
            btnRemove.Cursor = Cursors.Hand;
            btnRemove.Dock = DockStyle.Fill;
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRemove.ForeColor = Color.White;
            btnRemove.Location = new Point(0, 388);
            btnRemove.Margin = new Padding(0, 0, 0, 6);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(490, 52);
            btnRemove.TabIndex = 3;
            btnRemove.Text = "Удалить выбранные позиции (Del / Backspace)";
            btnRemove.UseVisualStyleBackColor = false;
            // 
            // lblTotal
            // 
            lblTotal.BackColor = Color.FromArgb(245, 238, 228);
            lblTotal.BorderStyle = BorderStyle.FixedSingle;
            lblTotal.Dock = DockStyle.Fill;
            lblTotal.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(44, 27, 20);
            lblTotal.Location = new Point(0, 446);
            lblTotal.Margin = new Padding(0, 0, 0, 6);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(490, 50);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "ИТОГО: 0 руб.";
            lblTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnPay
            // 
            btnPay.BackColor = Color.FromArgb(39, 174, 96);
            btnPay.Cursor = Cursors.Hand;
            btnPay.Dock = DockStyle.Fill;
            btnPay.FlatAppearance.BorderSize = 0;
            btnPay.FlatStyle = FlatStyle.Flat;
            btnPay.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            btnPay.ForeColor = Color.White;
            btnPay.Location = new Point(0, 502);
            btnPay.Margin = new Padding(0);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(490, 64);
            btnPay.TabIndex = 5;
            btnPay.Text = "ОПЛАТИТЬ ЗАКАЗ";
            btnPay.UseVisualStyleBackColor = false;
            // 
            // lblStatus
            // 
            lblStatus.BackColor = Color.FromArgb(44, 27, 20);
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(238, 184, 104);
            lblStatus.Location = new Point(0, 646);
            lblStatus.Name = "lblStatus";
            lblStatus.Padding = new Padding(16, 0, 0, 0);
            lblStatus.Size = new Size(1060, 34);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Готов к работе";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // rtfDoc
            // 
            rtfDoc.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            rtfDoc.BackColor = Color.FromArgb(255, 250, 243);
            rtfDoc.BorderStyle = BorderStyle.FixedSingle;
            rtfDoc.Font = new Font("Segoe UI", 9.5F);
            rtfDoc.ForeColor = Color.FromArgb(44, 27, 20);
            rtfDoc.Location = new Point(20, 260);
            rtfDoc.Name = "rtfDoc";
            rtfDoc.ReadOnly = true;
            rtfDoc.Size = new Size(460, 310);
            rtfDoc.TabIndex = 0;
            rtfDoc.Text = "";
            rtfDoc.Visible = false;
            // 
            // tmrAnimation
            // 
            tmrAnimation.Interval = 200;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 240);
            ClientSize = new Size(1060, 680);
            Controls.Add(rtfDoc);
            Controls.Add(tlpMain);
            Controls.Add(lblStatus);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(960, 640);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Терминал заказа кофеен «КофеДом»";
            WindowState = FormWindowState.Maximized;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tlpMain.ResumeLayout(false);
            tlpLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMenu).EndInit();
            tlpInputRow.ResumeLayout(false);
            tlpInputRow.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picHint).EndInit();
            tlpRight.ResumeLayout(false);
            gbVolume.ResumeLayout(false);
            gbVolume.PerformLayout();
            ResumeLayout(false);
        }
    }
}
