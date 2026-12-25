using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Media;
using System.Windows.Forms;

namespace CoffeeDomTerminal
{
    public class Drink
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal BasePrice { get; set; }
        public bool IsSnack { get; set; }
    }

    public class OrderItem
    {
        public Drink Drink { get; set; }
        public int Volume { get; set; }
        public string Note { get; set; }

        public decimal Price
        {
            get
            {
                if (Drink.IsSnack)
                    return Drink.BasePrice;

                decimal delta = Volume switch
                {
                    120 => -30m,
                    180 => -15m,
                    200 => 0m,
                    210 => 10m,
                    250 => 25m,
                    300 => 50m,
                    _ => 0m
                };
                return Math.Max(50m, Drink.BasePrice + delta);
            }
        }

        public override string ToString()
        {
            string notePart = string.IsNullOrWhiteSpace(Note) ? "" : " [" + Note.Trim() + "]";
            if (Drink.IsSnack)
                return "[Закуска] " + Drink.Name + notePart + " — " + Price + " руб.";
            return "[Напиток] " + Drink.Name + " (" + Volume + " мл)" + notePart + " — " + Price + " руб.";
        }
    }

    public class DrinkCatalog
    {
        public List<Drink> Drinks { get; } = new List<Drink>
        {
            new Drink { Code = "101", Name = "Эспрессо", Category = "Напиток", BasePrice = 120, IsSnack = false },
            new Drink { Code = "102", Name = "Американо", Category = "Напиток", BasePrice = 150, IsSnack = false },
            new Drink { Code = "103", Name = "Капучино", Category = "Напиток", BasePrice = 190, IsSnack = false },
            new Drink { Code = "104", Name = "Латте", Category = "Напиток", BasePrice = 210, IsSnack = false },
            new Drink { Code = "105", Name = "Раф Ванильный", Category = "Напиток", BasePrice = 240, IsSnack = false },
            new Drink { Code = "106", Name = "Флэт Уайт", Category = "Напиток", BasePrice = 220, IsSnack = false },
            new Drink { Code = "107", Name = "Моккачино", Category = "Напиток", BasePrice = 230, IsSnack = false },
            new Drink { Code = "108", Name = "Какао с маршмеллоу", Category = "Напиток", BasePrice = 180, IsSnack = false },
            new Drink { Code = "109", Name = "Матча Латте", Category = "Напиток", BasePrice = 250, IsSnack = false },
            new Drink { Code = "110", Name = "Горячий шоколад", Category = "Напиток", BasePrice = 200, IsSnack = false },
            new Drink { Code = "201", Name = "Круассан миндальный", Category = "Выпечка", BasePrice = 160, IsSnack = true },
            new Drink { Code = "202", Name = "Сырники со сметаной", Category = "Десерт", BasePrice = 210, IsSnack = true },
            new Drink { Code = "203", Name = "Чизкейк Нью-Йорк", Category = "Десерт", BasePrice = 240, IsSnack = true },
            new Drink { Code = "204", Name = "Сэндвич с курицей и песто", Category = "Закуска", BasePrice = 260, IsSnack = true },
            new Drink { Code = "205", Name = "Маффин шоколадный", Category = "Выпечка", BasePrice = 140, IsSnack = true },
            new Drink { Code = "206", Name = "Синнабон с корицей", Category = "Выпечка", BasePrice = 190, IsSnack = true }
        };

        public Drink Find(string code) => Drinks.FirstOrDefault(d => d.Code == code?.Trim());
    }
 
    public class Order
    {
        public List<OrderItem> Items { get; } = new List<OrderItem>();
        public int OrderNumber { get; private set; } = 100;

        public void AddItem(Drink d, int vol, string note = "") =>
            Items.Add(new OrderItem { Drink = d, Volume = vol, Note = note });

        public void RemoveItem(int index) { if (index >= 0 && index < Items.Count) Items.RemoveAt(index); }
        public decimal ComputeTotal() => Items.Sum(i => i.Price);
        public void Clear() => Items.Clear();
        public int GenerateNextNumber() => ++OrderNumber;
    }

    public interface IPayment
    {
        bool Pay(decimal amount);
    }

    public class CardPayment : IPayment
    {
        public bool Pay(decimal amount) => amount > 0;
    }

    public class CashPayment : IPayment
    {
        public bool Pay(decimal amount) => amount > 0;
    }

    public class TicketPrinter
    {
        public string Print(Order order, int number) =>
            "Заказ №" + number + " на сумму " + order.ComputeTotal() + " руб. готов! Заберите заказ на стойке выдачи.";
    }

    public class ReceiptForm : Form
    {
        public ReceiptForm(Order order, int orderNumber)
        {
            Text = "КофеДом — Заказ готов";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(255, 250, 243);
            ClientSize = new Size(440, 480);

            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Color.FromArgb(44, 27, 20)
            };

            var lblTitle = new Label
            {
                Text = "КОФЕЙНЯ «КОФЕДОМ»",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(238, 184, 104),
                Dock = DockStyle.Top,
                Height = 36,
                TextAlign = ContentAlignment.BottomCenter
            };

            var lblSub = new Label
            {
                Text = "ВАШ ЗАКАЗ ГОТОВ К ВЫДАЧЕ",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(224, 210, 195),
                Dock = DockStyle.Bottom,
                Height = 28,
                TextAlign = ContentAlignment.TopCenter
            };

            pnlTop.Controls.Add(lblSub);
            pnlTop.Controls.Add(lblTitle);

            var lblNumberBox = new Label
            {
                Text = $"№ {orderNumber}",
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 27, 20),
                BackColor = Color.FromArgb(245, 224, 195),
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(24, 84),
                Size = new Size(392, 64),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblItemsHeader = new Label
            {
                Text = "Состав вашего заказа:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(92, 64, 51),
                Location = new Point(24, 158),
                AutoSize = true
            };

            var lbItems = new ListBox
            {
                Location = new Point(24, 182),
                Size = new Size(392, 160),
                Font = new Font("Segoe UI", 10F),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(44, 27, 20),
                BorderStyle = BorderStyle.FixedSingle,
                SelectionMode = SelectionMode.None
            };

            foreach (var item in order.Items)
            {
                lbItems.Items.Add("• " + item);
            }

            var lblTotal = new Label
            {
                Text = $"ОПЛАЧЕНО: {order.ComputeTotal()} руб.",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(39, 174, 96),
                Location = new Point(24, 352),
                Size = new Size(392, 34),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var btnClose = new Button
            {
                Text = "Забрать чек и продолжить",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                BackColor = Color.FromArgb(198, 125, 62),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Location = new Point(24, 400),
                Size = new Size(392, 54)
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => Close();

            Controls.Add(btnClose);
            Controls.Add(lblTotal);
            Controls.Add(lbItems);
            Controls.Add(lblItemsHeader);
            Controls.Add(lblNumberBox);
            Controls.Add(pnlTop);

            AcceptButton = btnClose;
        }
    }

    public class AudioNotifier
    {
        private void PlaySafe(string fileName, bool sync = false)
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "media", fileName);
            if (!File.Exists(path)) return;
            try
            {
                using var player = new SoundPlayer(path);
                if (sync) player.PlaySync();
                else player.Play();
            }
            catch { }
        }

        public void PlayBeep() => PlaySafe("beep.wav");
        public void PlayReady() => PlaySafe("ready.wav", true);
        public void PlayError() => PlaySafe("error.wav");
    }

    public class InstructionViewer
    {
        private readonly RichTextBox viewer;
        private string currentFile = "";

        public InstructionViewer(RichTextBox viewer) => this.viewer = viewer;

        public void LoadDocument(string path)
        {
            if (File.Exists(path))
                viewer.Text = File.ReadAllText(path);
            else
                viewer.Text = "Файл справки не найден: " + path;
        }

        public void ToggleHelp(string fileName)
        {
            if (viewer.Visible && currentFile == fileName)
            {
                viewer.Visible = false;
                return;
            }
            currentFile = fileName;
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "help", fileName);
            LoadDocument(fullPath);
            viewer.Visible = true;
            viewer.BringToFront();
        }
    }
    public class AnimationManager
    {
        private readonly PictureBox pic;
        private readonly System.Windows.Forms.Timer timer;
        private readonly List<Image> frames = new List<Image>();
        private int frameIndex = 0;
        private int ticksLeft = 0;
        private int totalTicks = 18;
        private string currentDrinkName = "";
        private bool isBrewing = false;
        public AnimationManager(PictureBox pic, System.Windows.Forms.Timer timer)
        {
            this.pic = pic;
            this.timer = timer;
            LoadFrames();
            pic.SizeChanged += (s, e) =>
            {
                if (isBrewing) DrawBrewingFrame(ticksLeft, totalTicks);
                else DrawIdleBanner();
            };
            DrawIdleBanner();
        }
        private void LoadFrames()
        {
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "media", "coffee_frames");
            if (Directory.Exists(dir))
            {
                foreach (var file in Directory.GetFiles(dir, "*.png").OrderBy(f => f))
                    frames.Add(Image.FromFile(file));
            }
        }
        public void DrawIdleBanner()
        {
            if (pic.Width <= 10 || pic.Height <= 10) return;
            if (frames.Count > 0)
            {
                pic.SizeMode = PictureBoxSizeMode.Zoom;
                pic.Image = frames[0];
                return;
            }
            pic.SizeMode = PictureBoxSizeMode.Normal;
            int w = pic.Width;
            int h = pic.Height;
            var bmp = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(44, 27, 20));
                using var borderPen = new Pen(Color.FromArgb(92, 64, 51), 2f);
                g.DrawRectangle(borderPen, 6, 6, w - 13, h - 13);
                int cy = h / 2;
                int contentWidth = Math.Min(w - 40, 560);
                int startX = Math.Max(20, (w - contentWidth) / 2);
                using var cupBrush = new SolidBrush(Color.FromArgb(245, 236, 224));
                using var sleeveBrush = new SolidBrush(Color.FromArgb(198, 125, 62));
                using var lidBrush = new SolidBrush(Color.FromArgb(220, 205, 188));
                g.FillPolygon(cupBrush, new[] { new Point(startX + 10, cy - 36), new Point(startX + 72, cy - 36), new Point(startX + 63, cy + 50), new Point(startX + 19, cy + 50) });
                g.FillPolygon(sleeveBrush, new[] { new Point(startX + 13, cy - 10), new Point(startX + 69, cy - 10), new Point(startX + 66, cy + 28), new Point(startX + 16, cy + 28) });
                g.FillRectangle(lidBrush, startX + 6, cy - 48, 70, 12);
                int textX = startX + 96;
                using var titleFont = new Font("Segoe UI", 14.5F, FontStyle.Bold);
                using var subFont = new Font("Segoe UI", 10.5F, FontStyle.Regular);
                using var goldBrush = new SolidBrush(Color.FromArgb(238, 184, 104));
                using var textBrush = new SolidBrush(Color.FromArgb(240, 230, 220));
                g.DrawString("КОФЕЙНЯ «КОФЕДОМ»", titleFont, goldBrush, textX, cy - 46);
                g.DrawString("Свежеобжаренный кофе и авторская выпечка", subFont, textBrush, textX, cy - 12);
                g.DrawString("Двойной клик по меню или ввод кода добавит позицию в заказ", subFont, textBrush, textX, cy + 16);
            }
            var oldImg = pic.Image;
            pic.Image = bmp;
            if (frames.Count == 0) oldImg?.Dispose();
        }
        private void DrawBrewingFrame(int step, int maxSteps)
        {
            if (pic.Width <= 10 || pic.Height <= 10) return;
            pic.SizeMode = PictureBoxSizeMode.Normal;
            int w = pic.Width;
            int h = pic.Height;
            var bmp = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(56, 34, 24));
                using var borderPen = new Pen(Color.FromArgb(238, 184, 104), 2f);
                g.DrawRectangle(borderPen, 6, 6, w - 13, h - 13);
                int cy = h / 2;
                int startX = 36;
                float progress = (float)(maxSteps - step) / maxSteps;
                int fillHeight = (int)(76 * progress);
                using var glassPen = new Pen(Color.FromArgb(238, 184, 104), 2.5f);
                using var coffeeBrush = new SolidBrush(Color.FromArgb(139, 78, 36));
                using var foamBrush = new SolidBrush(Color.FromArgb(245, 228, 204));
                int cupTop = cy - 34;
                int cupBottom = cy + 44;
                if (fillHeight > 0)
                {
                    g.FillRectangle(coffeeBrush, startX, cupBottom - fillHeight, 50, fillHeight);
                    int foamY = Math.Max(cupTop + 1, cupBottom - fillHeight - 6);
                    g.FillRectangle(foamBrush, startX, foamY, 50, 7);
                }
                g.DrawRectangle(glassPen, startX, cupTop, 50, 78);
                using var steamPen = new Pen(Color.FromArgb(180, 255, 255, 255), 2.2f);
                int shift = (step % 2 == 0) ? -4 : 4;
                g.DrawBezier(steamPen, startX + 14, cupTop - 6, startX + 14 + shift, cupTop - 16, startX + 14 - shift, cupTop - 26, startX + 14, cupTop - 36);
                g.DrawBezier(steamPen, startX + 34, cupTop - 6, startX + 34 - shift, cupTop - 16, startX + 34 + shift, cupTop - 26, startX + 34, cupTop - 36);
                int contentX = startX + 80;
                using var titleFont = new Font("Segoe UI", 14F, FontStyle.Bold);
                using var subFont = new Font("Segoe UI", 11F);
                using var goldBrush = new SolidBrush(Color.FromArgb(238, 184, 104));
                using var whiteBrush = new SolidBrush(Color.White);
                string dots = new string('.', (step % 3) + 1);
                g.DrawString("ГОТОВИМ ВАШ ЗАКАЗ" + dots, titleFont, goldBrush, contentX, cy - 42);
                g.DrawString(currentDrinkName, subFont, whiteBrush, contentX, cy - 10);
                int barY = cy + 20, barW = Math.Max(150, w - contentX - 36), barH = 24;
                g.DrawRectangle(glassPen, contentX, barY, barW, barH);
                g.FillRectangle(goldBrush, contentX + 2, barY + 2, (int)((barW - 4) * progress), barH - 4);
            }
            var oldImg = pic.Image;
            pic.Image = bmp;
            if (frames.Count == 0) oldImg?.Dispose();
        }
        public void StartBrewingAnim(string drinkInfo, Action onComplete)
        {
            isBrewing = true;
            currentDrinkName = drinkInfo;
            ticksLeft = totalTicks;
            pic.Visible = true;
            timer.Tag = onComplete;
            timer.Start();
        }
        public void Tick()
        {
            if (frames.Count > 0)
            {
                pic.SizeMode = PictureBoxSizeMode.Zoom;
                frameIndex = (frameIndex + 1) % frames.Count;
                pic.Image = frames[frameIndex];
            }
            else
            {
                DrawBrewingFrame(ticksLeft, totalTicks);
            }
            ticksLeft--;
            if (ticksLeft <= 0)
            {
                timer.Stop();
                isBrewing = false;
                DrawIdleBanner();
                (timer.Tag as Action)?.Invoke();
            }
        }
    }
    public class OrderController
    {
        public Order order { get; } = new Order();
        public DrinkCatalog Catalog { get; } = new DrinkCatalog();
        public AudioNotifier Audio { get; } = new AudioNotifier();
        public TicketPrinter Printer { get; } = new TicketPrinter();
        public bool AddDrinkByCode(string code, int volume, string note = "")
        {
            var drink = Catalog.Find(code);
            if (drink == null)
            {
                Audio.PlayError();
                return false;
            }
            order.AddItem(drink, volume, note);
            Audio.PlayBeep();
            return true;
        }
        public void RemoveDrink(int index)
        {
            order.RemoveItem(index);
            Audio.PlayBeep();
        }
        public bool IncreaseVolume(int index)
        {
            if (index >= 0 && index < order.Items.Count && !order.Items[index].Drink.IsSnack)
            {
                int cur = order.Items[index].Volume;
                int next = cur switch
                {
                    120 => 180,
                    180 => 200,
                    200 => 210,
                    210 => 250,
                    250 => 300,
                    _ => 300
                };
                if (next == cur) return false;
                order.Items[index].Volume = next;
                Audio.PlayBeep();
                return true;
            }
            return false;
        }
    }
}
