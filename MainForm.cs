using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
 
namespace CoffeeDomTerminal
{
    public partial class MainForm : Form
    {
        private readonly OrderController controller = new OrderController();
        private InstructionViewer helpViewer;
        private AnimationManager animManager;

        public MainForm()
        {
            InitializeComponent();

            helpViewer = new InstructionViewer(rtfDoc);
            animManager = new AnimationManager(picHint, tmrAnimation);

            PopulateMenuTable();
            KeyPreview = true;

            KeyDown += MainForm_KeyDown;
            tbDrinkCode.KeyPress += tbDrinkCode_KeyPress;
            tbDrinkCode.TextChanged += (s, e) => UpdatePreviewPrice();

            rb120.CheckedChanged += OnVolumeRadioChanged;
            rb180.CheckedChanged += OnVolumeRadioChanged;
            rb200.CheckedChanged += OnVolumeRadioChanged;
            rb210.CheckedChanged += OnVolumeRadioChanged;
            rb250.CheckedChanged += OnVolumeRadioChanged;
            rb300.CheckedChanged += OnVolumeRadioChanged;

            btnAdd.Click += btnAdd_Click;
            btnRemove.Click += btnRemove_Click;
            btnPay.Click += btnPay_Click;
            btnHelp.Click += btnHelp_Click;
            tmrAnimation.Tick += tmrAnimation_Tick;
            lbOrder.SelectedIndexChanged += lbOrder_SelectedIndexChanged;
            cbNote.SelectedIndexChanged += cbNote_SelectedIndexChanged;
            dgvMenu.CellDoubleClick += dgvMenu_CellDoubleClick;
            dgvMenu.CellClick += dgvMenu_CellClick;

            lblStatus.Text = "Дважды кликните по строке в таблице меню или введите код (101–206)";
        }

        private void SetVolumeControlsEnabled(bool enabled)
        {
            rb120.Enabled = enabled;
            rb180.Enabled = enabled;
            rb200.Enabled = enabled;
            rb210.Enabled = enabled;
            rb250.Enabled = enabled;
            rb300.Enabled = enabled;
            cbNote.Enabled = enabled;
        }

        private void cbNote_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbOrder.SelectedIndices.Count == 0) return;

            string newNote = cbNote.Text == "Без пожеланий" ? "" : cbNote.Text;
            var selectedIndices = lbOrder.SelectedIndices.Cast<int>().ToList();
            int updatedDrinks = 0;

            foreach (int idx in selectedIndices)
            {
                if (idx >= 0 && idx < controller.order.Items.Count && !controller.order.Items[idx].Drink.IsSnack)
                {
                    controller.order.Items[idx].Note = newNote;
                    updatedDrinks++;
                }
            }

            if (updatedDrinks > 0)
            {
                UpdateOrderView();
                foreach (int idx in selectedIndices)
                {
                    if (idx < lbOrder.Items.Count)
                        lbOrder.SetSelected(idx, true);
                }

                lblStatus.Text = string.IsNullOrEmpty(newNote)
                    ? "Пожелания у выделенных напитков убраны"
                    : $"Пожелание «{newNote}» применено к напиткам ({updatedDrinks} шт.)";
            }
            else
            {
                lblStatus.Text = "Пожелания можно указывать только для напитков!";
            }
        }

        private void OnVolumeRadioChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton rb && !rb.Checked) return;

            int vol = GetSelectedVolume();
            PopulateMenuTable();
            UpdatePreviewPrice();

            if (lbOrder.SelectedIndices.Count > 0)
            {
                var selectedIndices = lbOrder.SelectedIndices.Cast<int>().ToList();
                bool changed = false;

                foreach (int idx in selectedIndices)
                {
                    if (idx >= 0 && idx < controller.order.Items.Count && !controller.order.Items[idx].Drink.IsSnack)
                    {
                        controller.order.Items[idx].Volume = vol;
                        changed = true;
                    }
                }

                if (changed)
                {
                    UpdateOrderView();
                    foreach (int idx in selectedIndices)
                    {
                        if (idx < lbOrder.Items.Count)
                            lbOrder.SetSelected(idx, true);
                    }
                    lblStatus.Text = $"Объём ({vol} мл) применён к выделенным напиткам";
                }
            }
        }

        private void PopulateMenuTable()
        {
            int selectedRow = dgvMenu.CurrentCell?.RowIndex ?? -1;
            int vol = GetSelectedVolume();

            dgvMenu.Rows.Clear();
            foreach (var item in controller.Catalog.Drinks)
            {
                var temp = new OrderItem { Drink = item, Volume = vol };
                string priceText = item.IsSnack
                    ? item.BasePrice + " руб."
                    : temp.Price + " руб. (" + vol + " мл)";
                dgvMenu.Rows.Add(item.Code, item.Name, item.Category, priceText);
            }

            if (selectedRow >= 0 && selectedRow < dgvMenu.Rows.Count)
            {
                dgvMenu.Rows[selectedRow].Selected = true;
                dgvMenu.CurrentCell = dgvMenu.Rows[selectedRow].Cells[0];
            }
        }

        private int GetSelectedVolume()
        {
            if (rb120.Checked) return 120;
            if (rb180.Checked) return 180;
            if (rb210.Checked) return 210;
            if (rb250.Checked) return 250;
            if (rb300.Checked) return 300;
            return 200;
        }

        private void UpdatePreviewPrice()
        {
            var drink = controller.Catalog.Find(tbDrinkCode.Text);
            if (drink == null)
            {
                SetVolumeControlsEnabled(true);
                btnAdd.Text = "+ Добавить в заказ";
                return;
            }

            SetVolumeControlsEnabled(!drink.IsSnack);
            var previewItem = new OrderItem { Drink = drink, Volume = GetSelectedVolume() };
            btnAdd.Text = $"+ Добавить ({previewItem.Price} руб.)";
        }

        private void dgvMenu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string code = dgvMenu.Rows[e.RowIndex].Cells[0].Value?.ToString();
                if (!string.IsNullOrEmpty(code))
                {
                    tbDrinkCode.Text = code;
                    UpdatePreviewPrice();
                }
            }
        }

        private void dgvMenu_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string code = dgvMenu.Rows[e.RowIndex].Cells[0].Value?.ToString();
                if (!string.IsNullOrEmpty(code))
                {
                    tbDrinkCode.Text = code;
                    AddSelectedDrink();
                }
            }
        }

        private void UpdateOrderView()
        {
            lbOrder.Items.Clear();
            foreach (var item in controller.order.Items)
                lbOrder.Items.Add(item);

            lblTotal.Text = "ИТОГО: " + controller.order.ComputeTotal() + " руб.";
        }

        private void AddSelectedDrink()
        {
            int volume = GetSelectedVolume();
            string note = cbNote.Text == "Без пожеланий" ? "" : cbNote.Text;
            string code = tbDrinkCode.Text;

            var drink = controller.Catalog.Find(code);
            if (drink != null && drink.IsSnack)
                note = "";

            if (controller.AddDrinkByCode(code, volume, note))
            {
                var addedItem = controller.order.Items[controller.order.Items.Count - 1];
                lblStatus.Text = "[OK] Добавлено в заказ: " + addedItem;
                tbDrinkCode.Clear();
                cbNote.SelectedIndex = 0;
                UpdatePreviewPrice();
                UpdateOrderView();
                if (lbOrder.Items.Count > 0)
                {
                    lbOrder.ClearSelected();
                    lbOrder.SetSelected(lbOrder.Items.Count - 1, true);
                }
            }
            else
            {
                lblStatus.Text = "Ошибка: введите код из таблицы (101–110 напитки, 201–206 закуски)!";
            }
        }

        private void lbOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            int count = lbOrder.SelectedIndices.Count;
            if (count == 0)
            {
                SetVolumeControlsEnabled(true);
                return;
            }

            bool hasAnyDrink = lbOrder.SelectedIndices.Cast<int>()
                .Any(idx => idx >= 0 && idx < controller.order.Items.Count && !controller.order.Items[idx].Drink.IsSnack);

            SetVolumeControlsEnabled(hasAnyDrink);

            if (count == 1 && lbOrder.SelectedItem is OrderItem item)
                lblStatus.Text = "Выбрано в заказе: " + item;
            else if (count > 1)
                lblStatus.Text = $"Выбрано позиций в заказе: {count} шт. (нажмите Del или Backspace для удаления)";
        }

        private void btnAdd_Click(object sender, EventArgs e) => AddSelectedDrink();

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lbOrder.SelectedIndices.Count > 0)
            {
                var indicesToRemove = lbOrder.SelectedIndices.Cast<int>().OrderByDescending(i => i).ToList();
                int removedCount = indicesToRemove.Count;

                foreach (int idx in indicesToRemove)
                {
                    controller.order.RemoveItem(idx);
                }

                controller.Audio.PlayBeep();
                UpdateOrderView();
                lblStatus.Text = removedCount == 1
? "Позиция удалена из заказа"
: $"Удалено позиций из заказа: {removedCount} шт.";
            }
            else
            {
                controller.Audio.PlayError();
                lblStatus.Text = "Выберите одну или несколько позиций в списке справа для удаления";
            }
        }
        private void btnPay_Click(object sender, EventArgs e)
        {
            if (controller.order.Items.Count == 0)
            {
                controller.Audio.PlayError();
                lblStatus.Text = "Заказ пуст! Выберите напиток или закуску из таблицы.";
                return;
            }
            IPayment payment = new CardPayment();
            if (!payment.Pay(controller.order.ComputeTotal())) return;
            tlpMain.Enabled = false;
            string firstDrink = controller.order.Items[0].Drink.Name;
            if (controller.order.Items.Count > 1)
                firstDrink += " и ещё " + (controller.order.Items.Count - 1) + " поз.";
            lblStatus.Text = "Оплата принята! Готовим ваш заказ...";
            animManager.StartBrewingAnim(firstDrink, () =>
            {
                int num = controller.order.GenerateNextNumber();
                controller.Audio.PlayReady();
                using (var receipt = new ReceiptForm(controller.order, num))
                {
                    receipt.ShowDialog(this);
                }
                controller.order.Clear();
                UpdateOrderView();
                lblStatus.Text = "Готов к новому заказу";
                tlpMain.Enabled = true;
            });
        }
        private void btnHelp_Click(object sender, EventArgs e)
        {
            helpViewer.ToggleHelp("composition.txt");
        }
        private void tbDrinkCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }
        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (!tlpMain.Enabled) return;
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    if (ActiveControl is not Button)
                    {
                        AddSelectedDrink();
                        e.Handled = true;
                        e.SuppressKeyPress = true;
                    }
                    break;
                case Keys.Delete:
                case Keys.Back:
                    if (!tbDrinkCode.Focused && !cbNote.Focused)
                    {
                        btnRemove.PerformClick();
                        e.Handled = true;
                        e.SuppressKeyPress = true;
                    }
                    break;
                case Keys.F1:
                    helpViewer.ToggleHelp("instruction.txt");
                    e.Handled = true;
                    break;
                case Keys.Escape:
                    if (rtfDoc.Visible) rtfDoc.Visible = false;
                    else
                    {
                        controller.order.Clear();
                        UpdateOrderView();
                        lblStatus.Text = "Заказ отменён";
                    }
                    e.Handled = true;
                    break;
                case Keys.Add:
                case Keys.Oemplus:
                    if (!cbNote.Focused && lbOrder.SelectedIndices.Count > 0)
                    {
                        var selectedIndices = lbOrder.SelectedIndices.Cast<int>().ToList();
                        bool anyIncreased = false;
                        foreach (int idx in selectedIndices)
                        {
                            if (controller.IncreaseVolume(idx))
                                anyIncreased = true;
                        }
                        if (anyIncreased)
                        {
                            UpdateOrderView();
                            foreach (int idx in selectedIndices)
                            {
                                if (idx < lbOrder.Items.Count)
                                    lbOrder.SetSelected(idx, true);
                            }
                            lblStatus.Text = "Объём напитков увеличен";
                        }
                        e.Handled = true;
                    }
                    break;
            }
        }
        private void tmrAnimation_Tick(object sender, EventArgs e) => animManager.Tick();
    }
}
