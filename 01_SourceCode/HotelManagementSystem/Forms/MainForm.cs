using HotelManagementSystem.Interfaces;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Forms;

// Tek Sorumluluk (SRP) ve Dependency Inversion (DIP):
// MainForm yalnızca arayüzü ve kullanıcı etkileşimini yönetir; iş kurallarını interface servislerine devreder.
public class MainForm : Form
{
    private readonly IRoomService _roomService;
    private readonly ICustomerService _customerService;
    private readonly IReservationService _reservationService;

    private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };
    private readonly StatusStrip _statusStrip = new();
    private readonly ToolStripStatusLabel _statusLabel = new("Sistem hazır.");

    // Dashboard kontrolleri
    private readonly Label _lblTotalRooms = new();
    private readonly Label _lblAvailableRooms = new();
    private readonly Label _lblOccupiedRooms = new();
    private readonly Label _lblTotalCustomers = new();
    private readonly Label _lblActiveReservations = new();
    private readonly Label _lblTodayCheckInOut = new();
    private readonly ListBox _lstEvents = new();

    // Oda Türü kontrolleri
    private readonly DataGridView _dgvRoomTypes = CreateGrid();
    private readonly TextBox _txtRtName = new();
    private readonly TextBox _txtRtDesc = new();
    private readonly NumericUpDown _nudRtRate = new() { Maximum = 100000, Minimum = 1, Value = 1500 };

    // Oda kontrolleri
    private readonly DataGridView _dgvRooms = CreateGrid();
    private readonly TextBox _txtRoomNo = new();
    private readonly ComboBox _cmbRoomType = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _nudCapacity = new() { Minimum = 1, Maximum = 20, Value = 2 };
    private readonly NumericUpDown _nudNightlyRate = new() { Minimum = 1, Maximum = 100000, Value = 1500 };
    private readonly ComboBox _cmbRoomStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList };

    // Müşteri kontrolleri
    private readonly DataGridView _dgvCustomers = CreateGrid();
    private readonly DataGridView _dgvCustomerHistory = CreateGrid();
    private readonly TextBox _txtCustSearch = new();
    private readonly TextBox _txtFirstName = new();
    private readonly TextBox _txtLastName = new();
    private readonly TextBox _txtPhone = new();
    private readonly TextBox _txtEmail = new();
    private readonly TextBox _txtIdentity = new();
    private readonly CheckBox _chkVip = new() { Text = "VIP Müşteri (%10 İndirim)", AutoSize = true };

    // Rezervasyon kontrolleri
    private readonly DataGridView _dgvReservations = CreateGrid();
    private readonly ComboBox _cmbResCustomer = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker _dtpCheckIn = new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today };
    private readonly DateTimePicker _dtpCheckOut = new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(2) };
    private readonly NumericUpDown _nudGuestCount = new() { Minimum = 1, Maximum = 20, Value = 1 };
    private readonly ComboBox _cmbAvailableRooms = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label _lblCalculatedPrice = new() { AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.DarkGreen };

    // Check-in / Check-out kontrolleri
    private readonly DataGridView _dgvPendingCheckIn = CreateGrid();
    private readonly DataGridView _dgvActiveStays = CreateGrid();
    private readonly NumericUpDown _nudExtraCharge = new() { Minimum = 0, Maximum = 100000, DecimalPlaces = 2 };
    private readonly ComboBox _cmbAfterOutStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList };

    // Ödeme kontrolleri
    private readonly DataGridView _dgvPayments = CreateGrid();
    private readonly ComboBox _cmbPayReservation = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label _lblPaySummary = new() { AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
    private readonly NumericUpDown _nudPayAmount = new() { Minimum = 1, Maximum = 1000000, DecimalPlaces = 2, Value = 500 };
    private readonly ComboBox _cmbPayMethod = new() { DropDownStyle = ComboBoxStyle.DropDownList };

    // Raporlama kontrolleri
    private readonly DateTimePicker _dtpRepStart = new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(-7) };
    private readonly DateTimePicker _dtpRepEnd = new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(30) };
    private readonly DataGridView _dgvRepReservations = CreateGrid();
    private readonly DataGridView _dgvRepRoomDist = CreateGrid();
    private readonly Label _lblRepIncome = new() { AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

    public MainForm(IRoomService roomService, ICustomerService customerService, IReservationService reservationService)
    {
        _roomService = roomService;
        _customerService = customerService;
        _reservationService = reservationService;

        Text = "Otel Rezervasyon ve Yönetim Sistemi";
        Size = new Size(1120, 720);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);

        // Delegate/Event aboneliği: İşlem olduğunda bildirim al ve ekranları yenile
        _reservationService.ReservationChanged += OnReservationChanged;

        _statusStrip.Items.Add(_statusLabel);
        Controls.Add(_tabs);
        Controls.Add(_statusStrip);

        BuildDashboardTab();
        BuildRoomTypeTab();
        BuildRoomTab();
        BuildCustomerTab();
        BuildReservationTab();
        BuildCheckInOutTab();
        BuildPaymentTab();
        BuildReportTab();

        _tabs.SelectedIndexChanged += (_, _) => RefreshAll();
        RefreshAll();
    }

    // Event dinleyicisi (Delegate/Event örneği)
    private void OnReservationChanged(string message)
    {
        _statusLabel.Text = message;
        _lstEvents.Items.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {message}");
        RefreshDashboard();
    }

    // --- 1. ANA SAYFA (DASHBOARD) ---
    private void BuildDashboardTab()
    {
        var tab = new TabPage("Ana Sayfa");
        var layout = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 3, RowCount = 2, Height = 220, Padding = new Padding(12) };
        for (int i = 0; i < 3; i++) layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));
        for (int i = 0; i < 2; i++) layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

        layout.Controls.Add(CreateCard("Toplam Oda", _lblTotalRooms, Color.SteelBlue), 0, 0);
        layout.Controls.Add(CreateCard("Müsait Oda", _lblAvailableRooms, Color.SeaGreen), 1, 0);
        layout.Controls.Add(CreateCard("Dolu Oda", _lblOccupiedRooms, Color.IndianRed), 2, 0);
        layout.Controls.Add(CreateCard("Toplam Müşteri", _lblTotalCustomers, Color.SlateBlue), 0, 1);
        layout.Controls.Add(CreateCard("Aktif Rezervasyon", _lblActiveReservations, Color.DarkOrange), 1, 1);
        layout.Controls.Add(CreateCard("Bugün Giriş / Çıkış", _lblTodayCheckInOut, Color.Teal), 2, 1);

        var grpEvents = new GroupBox { Text = "Son İşlem Bildirimleri (Event Akışı)", Dock = DockStyle.Fill, Padding = new Padding(10) };
        _lstEvents.Dock = DockStyle.Fill;
        grpEvents.Controls.Add(_lstEvents);

        tab.Controls.Add(grpEvents);
        tab.Controls.Add(layout);
        _tabs.TabPages.Add(tab);
    }

    private static Panel CreateCard(string title, Label valueLabel, Color color)
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = color, Margin = new Padding(8), Padding = new Padding(12) };
        var lblTitle = new Label { Text = title, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), Dock = DockStyle.Top, Height = 28 };
        valueLabel.ForeColor = Color.White;
        valueLabel.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        valueLabel.Dock = DockStyle.Fill;
        valueLabel.TextAlign = ContentAlignment.MiddleCenter;
        panel.Controls.Add(valueLabel);
        panel.Controls.Add(lblTitle);
        return panel;
    }

    // --- 2. ODA TÜRÜ YÖNETİMİ ---
    private void BuildRoomTypeTab()
    {
        var tab = new TabPage("Oda Türleri");
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 75, Padding = new Padding(8) };

        top.Controls.Add(Labeled("Tür Adı:", _txtRtName, 130));
        top.Controls.Add(Labeled("Açıklama:", _txtRtDesc, 220));
        top.Controls.Add(Labeled("Taban Ücret (TL):", _nudRtRate, 110));

        var btnAdd = new Button { Text = "Ekle", Width = 80, Height = 30 };
        var btnUpd = new Button { Text = "Güncelle", Width = 85, Height = 30 };
        var btnDel = new Button { Text = "Sil", Width = 80, Height = 30 };

        btnAdd.Click += (_, _) => RunSafe(() =>
        {
            _roomService.AddRoomType(_txtRtName.Text, _txtRtDesc.Text, _nudRtRate.Value);
            RefreshAll();
            MessageBox.Show("Oda türü eklendi.", "Bilgi");
        });

        btnUpd.Click += (_, _) => RunSafe(() =>
        {
            int id = GetSelectedInt(_dgvRoomTypes, "RoomTypeId");
            _roomService.UpdateRoomType(id, _txtRtName.Text, _txtRtDesc.Text, _nudRtRate.Value);
            RefreshAll();
            MessageBox.Show("Oda türü güncellendi.", "Bilgi");
        });

        btnDel.Click += (_, _) => RunSafe(() =>
        {
            int id = GetSelectedInt(_dgvRoomTypes, "RoomTypeId");
            _roomService.DeleteRoomType(id);
            RefreshAll();
            MessageBox.Show("Oda türü silindi.", "Bilgi");
        });

        _dgvRoomTypes.SelectionChanged += (_, _) =>
        {
            if (_dgvRoomTypes.CurrentRow?.DataBoundItem is RoomType rt)
            {
                _txtRtName.Text = rt.TypeName;
                _txtRtDesc.Text = rt.Description;
                _nudRtRate.Value = rt.BaseRate;
            }
        };

        top.Controls.AddRange(new Control[] { btnAdd, btnUpd, btnDel });
        tab.Controls.Add(_dgvRoomTypes);
        tab.Controls.Add(top);
        _tabs.TabPages.Add(tab);
    }

    // --- 3. ODA YÖNETİMİ ---
    private void BuildRoomTab()
    {
        var tab = new TabPage("Odalar");
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 80, Padding = new Padding(8) };

        _cmbRoomStatus.DataSource = Enum.GetValues(typeof(RoomStatus));
        top.Controls.Add(Labeled("Oda No:", _txtRoomNo, 85));
        top.Controls.Add(Labeled("Oda Türü:", _cmbRoomType, 160));
        top.Controls.Add(Labeled("Kapasite:", _nudCapacity, 70));
        top.Controls.Add(Labeled("Gecelik Ücret:", _nudNightlyRate, 100));
        top.Controls.Add(Labeled("Durum:", _cmbRoomStatus, 100));

        var btnAdd = new Button { Text = "Ekle", Width = 75, Height = 30 };
        var btnUpd = new Button { Text = "Güncelle", Width = 80, Height = 30 };
        var btnDel = new Button { Text = "Sil", Width = 75, Height = 30 };

        btnAdd.Click += (_, _) => RunSafe(() =>
        {
            var rt = (RoomType)(_cmbRoomType.SelectedItem ?? throw new InvalidOperationException("Oda türü seçiniz."));
            var status = (RoomStatus)_cmbRoomStatus.SelectedItem!;
            _roomService.AddRoom(_txtRoomNo.Text, rt.RoomTypeId, (int)_nudCapacity.Value, _nudNightlyRate.Value, status);
            RefreshAll();
            MessageBox.Show("Oda eklendi.", "Bilgi");
        });

        btnUpd.Click += (_, _) => RunSafe(() =>
        {
            int id = GetSelectedInt(_dgvRooms, "RoomId");
            var rt = (RoomType)(_cmbRoomType.SelectedItem ?? throw new InvalidOperationException("Oda türü seçiniz."));
            var status = (RoomStatus)_cmbRoomStatus.SelectedItem!;
            _roomService.UpdateRoom(id, _txtRoomNo.Text, rt.RoomTypeId, (int)_nudCapacity.Value, _nudNightlyRate.Value, status);
            RefreshAll();
            MessageBox.Show("Oda güncellendi.", "Bilgi");
        });

        btnDel.Click += (_, _) => RunSafe(() =>
        {
            int id = GetSelectedInt(_dgvRooms, "RoomId");
            _roomService.DeleteRoom(id);
            RefreshAll();
            MessageBox.Show("Oda silindi.", "Bilgi");
        });

        _dgvRooms.SelectionChanged += (_, _) =>
        {
            if (_dgvRooms.CurrentRow == null) return;
            int id = Convert.ToInt32(_dgvRooms.CurrentRow.Cells["RoomId"].Value);
            var room = _roomService.GetRoomById(id);
            if (room == null) return;
            _txtRoomNo.Text = room.RoomNumber;
            _nudCapacity.Value = room.Capacity;
            _nudNightlyRate.Value = room.NightlyRate;
            _cmbRoomStatus.SelectedItem = room.RoomStatus;
            for (int i = 0; i < _cmbRoomType.Items.Count; i++)
            {
                if (((RoomType)_cmbRoomType.Items[i]!).RoomTypeId == room.RoomTypeId)
                    _cmbRoomType.SelectedIndex = i;
            }
        };

        top.Controls.AddRange(new Control[] { btnAdd, btnUpd, btnDel });
        tab.Controls.Add(_dgvRooms);
        tab.Controls.Add(top);
        _tabs.TabPages.Add(tab);
    }

    // --- 4. MÜŞTERİ YÖNETİMİ ---
    private void BuildCustomerTab()
    {
        var tab = new TabPage("Müşteriler");
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 115, Padding = new Padding(8) };

        top.Controls.Add(Labeled("Ad:", _txtFirstName, 110));
        top.Controls.Add(Labeled("Soyad:", _txtLastName, 110));
        top.Controls.Add(Labeled("Telefon:", _txtPhone, 115));
        top.Controls.Add(Labeled("E-posta:", _txtEmail, 150));
        top.Controls.Add(Labeled("Kimlik/Pasaport:", _txtIdentity, 120));
        top.Controls.Add(_chkVip);

        var btnAdd = new Button { Text = "Ekle", Width = 75, Height = 28 };
        var btnUpd = new Button { Text = "Güncelle", Width = 80, Height = 28 };
        var btnDel = new Button { Text = "Sil", Width = 75, Height = 28 };
        var btnSearch = new Button { Text = "Ara", Width = 65, Height = 28 };

        top.Controls.AddRange(new Control[] { btnAdd, btnUpd, btnDel, Labeled("Arama:", _txtCustSearch, 140), btnSearch });

        btnAdd.Click += (_, _) => RunSafe(() =>
        {
            _customerService.AddCustomer(_txtFirstName.Text, _txtLastName.Text, _txtPhone.Text, _txtEmail.Text, _txtIdentity.Text, _chkVip.Checked);
            RefreshAll();
            MessageBox.Show("Müşteri eklendi.", "Bilgi");
        });

        btnUpd.Click += (_, _) => RunSafe(() =>
        {
            int id = GetSelectedInt(_dgvCustomers, "CustomerId");
            _customerService.UpdateCustomer(id, _txtFirstName.Text, _txtLastName.Text, _txtPhone.Text, _txtEmail.Text, _txtIdentity.Text, _chkVip.Checked);
            RefreshAll();
            MessageBox.Show("Müşteri güncellendi.", "Bilgi");
        });

        btnDel.Click += (_, _) => RunSafe(() =>
        {
            int id = GetSelectedInt(_dgvCustomers, "CustomerId");
            _customerService.DeleteCustomer(id);
            RefreshAll();
            MessageBox.Show("Müşteri silindi.", "Bilgi");
        });

        btnSearch.Click += (_, _) => RefreshCustomers(_txtCustSearch.Text);

        _dgvCustomers.SelectionChanged += (_, _) =>
        {
            if (_dgvCustomers.CurrentRow == null) return;
            int id = Convert.ToInt32(_dgvCustomers.CurrentRow.Cells["CustomerId"].Value);
            var cust = _customerService.GetCustomerById(id);
            if (cust == null) return;

            _txtFirstName.Text = cust.FirstName;
            _txtLastName.Text = cust.LastName;
            _txtPhone.Text = cust.Phone;
            _txtEmail.Text = cust.Email;
            _txtIdentity.Text = cust.IdentityNo;
            _chkVip.Checked = cust is VipCustomer;

            // Müşteri rezervasyon geçmişini göster
            _dgvCustomerHistory.DataSource = _customerService.GetCustomerReservations(id)
                .Select(r => new
                {
                    r.ReservationId,
                    Oda = _roomService.GetRoomById(r.RoomId)?.RoomNumber ?? "-",
                    Giris = r.CheckInDate.ToShortDateString(),
                    Cikis = r.CheckOutDate.ToShortDateString(),
                    Gece = r.Nights,
                    Tutar = $"{r.TotalAmount:N2} TL",
                    Durum = r.ReservationStatus
                }).ToList();
        };

        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 260 };
        split.Panel1.Controls.Add(_dgvCustomers);
        var grpHist = new GroupBox { Text = "Seçili Müşterinin Rezervasyon / Konaklama Geçmişi", Dock = DockStyle.Fill };
        grpHist.Controls.Add(_dgvCustomerHistory);
        split.Panel2.Controls.Add(grpHist);

        tab.Controls.Add(split);
        tab.Controls.Add(top);
        _tabs.TabPages.Add(tab);
    }

    // --- 5. REZERVASYON YÖNETİMİ ---
    private void BuildReservationTab()
    {
        var tab = new TabPage("Rezervasyonlar");
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 120, Padding = new Padding(8) };

        top.Controls.Add(Labeled("Müşteri:", _cmbResCustomer, 220));
        top.Controls.Add(Labeled("Giriş Tarihi:", _dtpCheckIn, 110));
        top.Controls.Add(Labeled("Çıkış Tarihi:", _dtpCheckOut, 110));
        top.Controls.Add(Labeled("Konuk:", _nudGuestCount, 65));

        var btnFindRooms = new Button { Text = "Uygun Odaları Listele", Width = 155, Height = 30 };
        var btnCreate = new Button { Text = "Rezervasyon Oluştur", Width = 150, Height = 30 };
        var btnCancel = new Button { Text = "Seçiliyi İptal Et", Width = 125, Height = 30 };

        top.Controls.Add(btnFindRooms);
        top.Controls.Add(Labeled("Uygun Oda:", _cmbAvailableRooms, 260));
        top.Controls.Add(_lblCalculatedPrice);
        top.Controls.Add(btnCreate);
        top.Controls.Add(btnCancel);

        btnFindRooms.Click += (_, _) => RunSafe(() =>
        {
            var rooms = _reservationService.GetAvailableRooms(_dtpCheckIn.Value, _dtpCheckOut.Value, (int)_nudGuestCount.Value);
            _cmbAvailableRooms.DataSource = rooms;
            UpdateCalculatedPrice();
            if (rooms.Count == 0)
                MessageBox.Show("Seçilen kriterlere uygun boş oda bulunamadı.", "Bilgi");
        });

        _cmbAvailableRooms.SelectedIndexChanged += (_, _) => UpdateCalculatedPrice();
        _cmbResCustomer.SelectedIndexChanged += (_, _) => UpdateCalculatedPrice();

        btnCreate.Click += (_, _) => RunSafe(() =>
        {
            var cust = (Customer)(_cmbResCustomer.SelectedItem ?? throw new InvalidOperationException("Müşteri seçiniz."));
            var room = (Room)(_cmbAvailableRooms.SelectedItem ?? throw new InvalidOperationException("Önce uygun bir oda listeleyip seçiniz."));
            _reservationService.CreateReservation(cust.CustomerId, room.RoomId, _dtpCheckIn.Value, _dtpCheckOut.Value, (int)_nudGuestCount.Value);
            RefreshAll();
            MessageBox.Show("Rezervasyon başarıyla oluşturuldu.", "Bilgi");
        });

        btnCancel.Click += (_, _) => RunSafe(() =>
        {
            int id = GetSelectedInt(_dgvReservations, "ReservationId");
            _reservationService.CancelReservation(id);
            RefreshAll();
            MessageBox.Show("Rezervasyon iptal edildi.", "Bilgi");
        });

        tab.Controls.Add(_dgvReservations);
        tab.Controls.Add(top);
        _tabs.TabPages.Add(tab);
    }

    private void UpdateCalculatedPrice()
    {
        try
        {
            if (_cmbResCustomer.SelectedItem is Customer c && _cmbAvailableRooms.SelectedItem is Room r)
            {
                decimal price = _reservationService.CalculatePrice(c.CustomerId, r.RoomId, _dtpCheckIn.Value, _dtpCheckOut.Value);
                int nights = (_dtpCheckOut.Value.Date - _dtpCheckIn.Value.Date).Days;
                _lblCalculatedPrice.Text = $"Hesaplanan Tutar: {price:N2} TL ({nights} gece)";
            }
            else
            {
                _lblCalculatedPrice.Text = "Hesaplanan Tutar: -";
            }
        }
        catch
        {
            _lblCalculatedPrice.Text = "Hesaplanan Tutar: Geçersiz tarih";
        }
    }

    // --- 6. CHECK-IN / CHECK-OUT ---
    private void BuildCheckInOutTab()
    {
        var tab = new TabPage("Check-in / Check-out");
        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 260 };

        var grpIn = new GroupBox { Text = "Check-in Bekleyen Aktif Rezervasyonlar", Dock = DockStyle.Fill };
        var pnlIn = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42 };
        var btnCheckIn = new Button { Text = "Seçili Rezervasyona Check-in Yap", Width = 230, Height = 30 };
        btnCheckIn.Click += (_, _) => RunSafe(() =>
        {
            int resId = GetSelectedInt(_dgvPendingCheckIn, "ReservationId");
            _reservationService.CheckIn(resId);
            RefreshAll();
            MessageBox.Show("Check-in tamamlandı. Oda durumu 'Dolu' olarak güncellendi.", "Bilgi");
        });
        pnlIn.Controls.Add(btnCheckIn);
        grpIn.Controls.Add(_dgvPendingCheckIn);
        grpIn.Controls.Add(pnlIn);

        var grpOut = new GroupBox { Text = "Aktif Konaklamalar (Check-out)", Dock = DockStyle.Fill };
        var pnlOut = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58 };
        _cmbAfterOutStatus.Items.AddRange(new object[] { RoomStatus.Musait, RoomStatus.Bakimda });
        _cmbAfterOutStatus.SelectedIndex = 0;

        var btnCheckOut = new Button { Text = "Check-out Tamamla", Width = 155, Height = 30 };
        btnCheckOut.Click += (_, _) => RunSafe(() =>
        {
            int stayId = GetSelectedInt(_dgvActiveStays, "StayId");
            var nextStatus = (RoomStatus)_cmbAfterOutStatus.SelectedItem!;
            _reservationService.CheckOut(stayId, _nudExtraCharge.Value, nextStatus);
            _nudExtraCharge.Value = 0;
            RefreshAll();
            MessageBox.Show("Check-out tamamlandı.", "Bilgi");
        });

        pnlOut.Controls.Add(Labeled("Ek Ücret (TL):", _nudExtraCharge, 100));
        pnlOut.Controls.Add(Labeled("Çıkış Sonrası Oda Durumu:", _cmbAfterOutStatus, 130));
        pnlOut.Controls.Add(btnCheckOut);

        grpOut.Controls.Add(_dgvActiveStays);
        grpOut.Controls.Add(pnlOut);

        split.Panel1.Controls.Add(grpIn);
        split.Panel2.Controls.Add(grpOut);
        tab.Controls.Add(split);
        _tabs.TabPages.Add(tab);
    }

    // --- 7. ÖDEME / ÜCRET TAKİBİ ---
    private void BuildPaymentTab()
    {
        var tab = new TabPage("Ödemeler");
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 110, Padding = new Padding(8) };

        _cmbPayMethod.DataSource = Enum.GetValues(typeof(PaymentMethod));
        top.Controls.Add(Labeled("Rezervasyon:", _cmbPayReservation, 320));
        top.Controls.Add(Labeled("Tutar (TL):", _nudPayAmount, 100));
        top.Controls.Add(Labeled("Yöntem:", _cmbPayMethod, 110));

        var btnPay = new Button { Text = "Ödeme Kaydet", Width = 120, Height = 30 };
        btnPay.Click += (_, _) => RunSafe(() =>
        {
            if (_cmbPayReservation.SelectedValue is not int resId)
                throw new InvalidOperationException("Rezervasyon seçiniz.");

            var method = (PaymentMethod)_cmbPayMethod.SelectedItem!;
            _reservationService.AddPayment(resId, _nudPayAmount.Value, method);
            RefreshAll();
            MessageBox.Show("Ödeme kaydedildi.", "Bilgi");
        });

        _cmbPayReservation.SelectedIndexChanged += (_, _) => UpdatePaymentSummary();
        top.Controls.Add(btnPay);
        top.Controls.Add(_lblPaySummary);

        tab.Controls.Add(_dgvPayments);
        tab.Controls.Add(top);
        _tabs.TabPages.Add(tab);
    }

    private void UpdatePaymentSummary()
    {
        if (_cmbPayReservation.SelectedValue is not int resId) return;
        var res = _reservationService.GetAllReservations().FirstOrDefault(r => r.ReservationId == resId);
        if (res == null) return;

        decimal paid = _reservationService.GetPaidAmount(resId);
        decimal remaining = _reservationService.GetRemainingAmount(resId);
        PaymentStatus status = _reservationService.GetReservationPaymentStatus(resId);
        _lblPaySummary.Text = $"Toplam: {res.TotalAmount:N2} TL  |  Ödenen: {paid:N2} TL  |  Kalan: {remaining:N2} TL  |  Durum: {status}";
    }

    // --- 8. RAPORLAMA ---
    private void BuildReportTab()
    {
        var tab = new TabPage("Raporlar");
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 65, Padding = new Padding(8) };

        top.Controls.Add(Labeled("Başlangıç:", _dtpRepStart, 115));
        top.Controls.Add(Labeled("Bitiş:", _dtpRepEnd, 115));
        var btnRun = new Button { Text = "Raporları Güncelle", Width = 140, Height = 30 };
        btnRun.Click += (_, _) => RunSafe(RefreshReports);
        top.Controls.Add(btnRun);
        top.Controls.Add(_lblRepIncome);

        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 260 };
        var grp1 = new GroupBox { Text = "Rapor 1: Tarih Aralığına Göre Rezervasyonlar (Filtreleme & Sıralama)", Dock = DockStyle.Fill };
        grp1.Controls.Add(_dgvRepReservations);

        var grp2 = new GroupBox { Text = "Rapor 2: Oda Türlerine ve Durumlarına Göre Dağılım (Gruplama)", Dock = DockStyle.Fill };
        grp2.Controls.Add(_dgvRepRoomDist);

        split.Panel1.Controls.Add(grp1);
        split.Panel2.Controls.Add(grp2);

        tab.Controls.Add(split);
        tab.Controls.Add(top);
        _tabs.TabPages.Add(tab);
    }

    // --- VERİ YENİLEME METOTLARI ---
    private void RefreshAll()
    {
        RefreshDashboard();
        RefreshRoomTypes();
        RefreshRooms();
        RefreshCustomers(_txtCustSearch.Text);
        RefreshReservations();
        RefreshCheckInOut();
        RefreshPayments();
        RefreshReports();
    }

    private void RefreshDashboard()
    {
        var rooms = _roomService.GetAllRooms();
        var customers = _customerService.GetAllCustomers();
        var reservations = _reservationService.GetAllReservations();
        var today = DateTime.Today;

        _lblTotalRooms.Text = rooms.Count.ToString();
        _lblAvailableRooms.Text = rooms.Count(r => r.RoomStatus == RoomStatus.Musait).ToString();
        _lblOccupiedRooms.Text = rooms.Count(r => r.RoomStatus == RoomStatus.Dolu).ToString();
        _lblTotalCustomers.Text = customers.Count.ToString();
        _lblActiveReservations.Text = reservations.Count(r => r.ReservationStatus == ReservationStatus.Aktif || r.ReservationStatus == ReservationStatus.CheckInYapildi).ToString();

        int todayIn = reservations.Count(r => r.CheckInDate.Date == today && r.ReservationStatus != ReservationStatus.IptalEdildi);
        int todayOut = reservations.Count(r => r.CheckOutDate.Date == today && r.ReservationStatus != ReservationStatus.IptalEdildi);
        _lblTodayCheckInOut.Text = $"{todayIn} / {todayOut}";
    }

    private void RefreshRoomTypes()
    {
        var list = _roomService.GetAllRoomTypes();
        _dgvRoomTypes.DataSource = list;
        _cmbRoomType.DataSource = list.ToList();
    }

    private void RefreshRooms()
    {
        _dgvRooms.DataSource = _roomService.GetAllRooms().Select(r => new
        {
            r.RoomId,
            OdaNo = r.RoomNumber,
            OdaTuru = _roomService.GetRoomTypeName(r.RoomTypeId),
            Kapasite = r.Capacity,
            GecelikUcret = $"{r.NightlyRate:N2} TL",
            Durum = r.RoomStatus
        }).ToList();
    }

    private void RefreshCustomers(string keyword)
    {
        var list = _customerService.SearchCustomers(keyword);
        _dgvCustomers.DataSource = list.Select(c => new
        {
            c.CustomerId,
            AdSoyad = c.FullName,
            Tip = c.CustomerType,
            Telefon = c.Phone,
            Eposta = c.Email,
            KimlikNo = c.IdentityNo,
            Ozet = c.GetSummary()
        }).ToList();

        _cmbResCustomer.DataSource = _customerService.GetAllCustomers();
    }

    private void RefreshReservations()
    {
        _dgvReservations.DataSource = _reservationService.GetAllReservations().Select(r => new
        {
            r.ReservationId,
            Musteri = _customerService.GetCustomerById(r.CustomerId)?.FullName ?? "-",
            OdaNo = _roomService.GetRoomById(r.RoomId)?.RoomNumber ?? "-",
            Giris = r.CheckInDate.ToShortDateString(),
            Cikis = r.CheckOutDate.ToShortDateString(),
            Konuk = r.GuestCount,
            Tutar = $"{r.TotalAmount:N2} TL",
            Durum = r.ReservationStatus,
            Odeme = _reservationService.GetReservationPaymentStatus(r.ReservationId)
        }).ToList();
    }

    private void RefreshCheckInOut()
    {
        _dgvPendingCheckIn.DataSource = _reservationService.GetAllReservations()
            .Where(r => r.ReservationStatus == ReservationStatus.Aktif)
            .Select(r => new
            {
                r.ReservationId,
                Musteri = _customerService.GetCustomerById(r.CustomerId)?.FullName ?? "-",
                OdaNo = _roomService.GetRoomById(r.RoomId)?.RoomNumber ?? "-",
                Giris = r.CheckInDate.ToShortDateString(),
                Cikis = r.CheckOutDate.ToShortDateString(),
                Tutar = $"{r.TotalAmount:N2} TL"
            }).ToList();

        _dgvActiveStays.DataSource = _reservationService.GetActiveStays().Select(s =>
        {
            var res = _reservationService.GetAllReservations().First(r => r.ReservationId == s.ReservationId);
            return new
            {
                s.StayId,
                s.ReservationId,
                Musteri = _customerService.GetCustomerById(res.CustomerId)?.FullName ?? "-",
                OdaNo = _roomService.GetRoomById(res.RoomId)?.RoomNumber ?? "-",
                GirisZamani = s.ActualCheckIn.ToString("g"),
                ToplamTutar = $"{res.TotalAmount:N2} TL",
                KalanBorc = $"{_reservationService.GetRemainingAmount(res.ReservationId):N2} TL"
            };
        }).ToList();
    }

    private void RefreshPayments()
    {
        var items = _reservationService.GetAllReservations()
            .Where(r => r.ReservationStatus != ReservationStatus.IptalEdildi)
            .Select(r => new
            {
                r.ReservationId,
                Display = $"#{r.ReservationId} - {_customerService.GetCustomerById(r.CustomerId)?.FullName} (Oda {_roomService.GetRoomById(r.RoomId)?.RoomNumber})"
            }).ToList();

        _cmbPayReservation.DisplayMember = "Display";
        _cmbPayReservation.ValueMember = "ReservationId";
        _cmbPayReservation.DataSource = items;

        _dgvPayments.DataSource = _reservationService.GetAllPayments().Select(p => new
        {
            p.PaymentId,
            p.ReservationId,
            Tutar = $"{p.Amount:N2} TL",
            Tarih = p.PaymentDate.ToString("g"),
            Yontem = p.PaymentMethod,
            Durum = p.PaymentStatus
        }).ToList();

        UpdatePaymentSummary();
    }

    private void RefreshReports()
    {
        // Rapor 1: Tarih aralığına göre rezervasyonlar (Filtreleme & Sıralama)
        var filtered = _reservationService.GetReservationsByDateRange(_dtpRepStart.Value, _dtpRepEnd.Value);
        _dgvRepReservations.DataSource = filtered.Select(r => new
        {
            r.ReservationId,
            Musteri = _customerService.GetCustomerById(r.CustomerId)?.FullName ?? "-",
            OdaNo = _roomService.GetRoomById(r.RoomId)?.RoomNumber ?? "-",
            Giris = r.CheckInDate.ToShortDateString(),
            Cikis = r.CheckOutDate.ToShortDateString(),
            Tutar = $"{r.TotalAmount:N2} TL",
            Durum = r.ReservationStatus
        }).ToList();

        // Rapor 2: Oda türlerine göre gruplama ve durum dağılımı (GroupBy)
        var rooms = _roomService.GetAllRooms();
        _dgvRepRoomDist.DataSource = rooms
            .GroupBy(r => _roomService.GetRoomTypeName(r.RoomTypeId))
            .Select(g => new
            {
                OdaTuru = g.Key,
                ToplamOda = g.Count(),
                Musait = g.Count(r => r.RoomStatus == RoomStatus.Musait),
                Rezerve = g.Count(r => r.RoomStatus == RoomStatus.Rezerve),
                Dolu = g.Count(r => r.RoomStatus == RoomStatus.Dolu),
                Bakimda = g.Count(r => r.RoomStatus == RoomStatus.Bakimda),
                OrtalamaUcret = $"{g.Average(r => r.NightlyRate):N2} TL"
            }).ToList();

        // Rapor 3: Gelir Özeti
        var validRes = _reservationService.GetAllReservations().Where(r => r.ReservationStatus != ReservationStatus.IptalEdildi).ToList();
        decimal totalBilled = validRes.Sum(r => r.TotalAmount);
        decimal totalPaid = _reservationService.GetAllPayments().Sum(p => p.Amount);
        decimal totalRemaining = totalBilled - totalPaid;

        _lblRepIncome.Text = $"Gelir Özeti  |  Toplam Tutar: {totalBilled:N2} TL  |  Tahsil Edilen: {totalPaid:N2} TL  |  Kalan Alacak: {totalRemaining:N2} TL";
    }

    // --- YARDIMCI METOTLAR ---
    private static DataGridView CreateGrid() => new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = Color.White
    };

    private static Panel Labeled(string caption, Control input, int width)
    {
        var p = new Panel { Width = width + 8, Height = 50, Margin = new Padding(4, 2, 4, 2) };
        var lbl = new Label { Text = caption, Dock = DockStyle.Top, Height = 18 };
        input.Dock = DockStyle.Top;
        p.Controls.Add(input);
        p.Controls.Add(lbl);
        return p;
    }

    private static int GetSelectedInt(DataGridView grid, string columnName)
    {
        if (grid.CurrentRow == null)
            throw new InvalidOperationException("Lütfen tablodan bir kayıt seçiniz.");
        return Convert.ToInt32(grid.CurrentRow.Cells[columnName].Value);
    }

    // İstisna yönetimi (Exception Handling): Hataları kullanıcıya anlaşılır mesajla gösterir
    private static void RunSafe(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
