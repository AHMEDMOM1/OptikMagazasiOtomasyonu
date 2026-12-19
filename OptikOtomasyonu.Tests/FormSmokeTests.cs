using System.Reflection;
using System.Runtime.ExceptionServices;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Forms;
using OptikOtomasyonu.Services;
using OptikOtomasyonu.Ui;
using Xunit;

namespace OptikOtomasyonu.Tests;

public class FormSmokeTests
{
    [Fact]
    public void AllOperationFormsRenderAndCartMatchesPersistedPrice()
    {
        Exception failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                UserLookAndFeel.Default.SetSkinStyle("WXI");
                using var connection = new SqliteConnection("Data Source=:memory:");
                connection.Open();
                using var db = new OptikDbContext(new DbContextOptionsBuilder<OptikDbContext>().UseSqlite(connection).Options);
                VeritabaniBaslatici.BaslatVeOrnekVeriEkle(db);
                using var ai = new GeminiOptikAsistanServisi();
                var products = new UrunYonetimServisi(db);
                var sales = new SatisServisi(db);
                using var customers = new MusteriForm(db);
                using var prescriptions = new ReceteForm(db, ai);
                using var inventory = new UrunStokForm(db, products);
                using var sale = new SatisForm(db, sales);
                using var reports = new RaporGrafikForm(db, products, sales);
                using var assistant = new AiAsistanForm(db, ai, sales);
                using var settings = new AyarlarForm(db);
                foreach (var form in new XtraForm[] { customers, prescriptions, inventory, sale, reports, assistant, settings })
                {
                    form.Show();
                    Application.DoEvents();
                    Assert.True(form.Visible);
                    Assert.True(form.IsHandleCreated);
                    Assert.False(string.IsNullOrWhiteSpace(form.Text));
                    form.Hide();
                }

                foreach (string name in new[] { "_kaydet", "_sil", "_ai" })
                    Assert.NotNull(Field<SimpleButton>(prescriptions, name).Parent);

                Assert.NotNull(Field<DevExpress.XtraGrid.Views.Grid.GridView>(customers, "_view"));
                Assert.Equal("Kare", OptikTema.DisplayFaceShape("Kare"));
                Assert.Equal("Kare", OptikTema.StoredFaceShape("Square"));
                Assert.Equal("Kredi kartı", OptikTema.DisplayPayment("Kredi Kartı"));
                Assert.Equal("Çerçeveler", OptikTema.DisplayCategory("Cerceve"));
                var originalCulture = System.Globalization.CultureInfo.CurrentCulture;
                try
                {
                    System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.GetCultureInfo("en-AE");
                    Assert.Equal("₺8.040,00", OptikTema.FormatMoney(8040m));
                }
                finally { System.Globalization.CultureInfo.CurrentCulture = originalCulture; }

                reports.Show();
                Application.DoEvents();
                var revenueChart = Field<DevExpress.XtraCharts.ChartControl>(reports, "_chartCiro");
                var stockChart = Field<DevExpress.XtraCharts.ChartControl>(reports, "_chartStok");
                Assert.True(revenueChart.Width > reports.ClientSize.Width / 3 && stockChart.Width > reports.ClientSize.Width / 3,
                    $"Revenue: {revenueChart.Bounds}, Stock: {stockChart.Bounds}, Parent: {revenueChart.Parent?.GetType().Name}");
                Assert.True(revenueChart.Height > 200 && stockChart.Height > 200);
                Assert.False(revenueChart.Bounds.IntersectsWith(stockChart.Bounds));
                reports.Hide();

                assistant.Show();
                Application.DoEvents();
                Assert.True(Field<MemoEdit>(assistant, "meAiCevap").Height > 150);
                assistant.Hide();

                var lens = db.GozlukCamlari.Single();
                lens.CamIndeksi = 1.74;
                db.SaveChanges();
                sale.Show();
                Field<LookUpEdit>(sale, "_urun").EditValue = lens.Id;
                Field<SpinEdit>(sale, "_adet").Value = 2;
                Field<SpinEdit>(sale, "_indirim").Value = 30;
                typeof(SatisForm).GetMethod("SepeteEkle", BindingFlags.Instance | BindingFlags.NonPublic)
                    .Invoke(sale, Array.Empty<object>());
                decimal expected = lens.IndirimliFiyatHesapla(30) * 2;
                Assert.Equal(expected.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("tr-TR")),
                    Field<LabelControl>(sale, "_genelToplam").Text);
                sales.SatisOlustur(db.Musteriler.First().Id, null, "Nakit", new() { (lens.Id, 2, 30m) });
                Assert.Equal(expected, db.Satislar.OrderBy(s => s.Id).Last().ToplamTutar);
                sale.Hide();
            }
            catch (Exception ex) { failure = ex; }
        });
        thread.IsBackground = true;
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(60)), "UI smoke test timed out.");
        if (failure != null) ExceptionDispatchInfo.Capture(failure).Throw();
    }

    private static T Field<T>(object form, string name) => (T)form.GetType()
        .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(form);

    [Fact]
    public void DashboardNavigationOpensEveryWorkspaceAndRefreshesOverview()
    {
        Exception failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                UserLookAndFeel.Default.SetSkinStyle("WXI");
                using var connection = new SqliteConnection("Data Source=:memory:");
                connection.Open();
                using var db = new OptikDbContext(new DbContextOptionsBuilder<OptikDbContext>().UseSqlite(connection).Options);
                using var dashboard = new AnaForm(db);
                dashboard.WindowState = FormWindowState.Normal;
                dashboard.Size = dashboard.MinimumSize;
                dashboard.Show();
                Application.DoEvents();
                Assert.Equal("2", Field<LabelControl>(dashboard, "_musteriDegeri").Text);

                var destinations = new (string Text, Type Form)[]
                {
                    ("Müşteriler", typeof(MusteriForm)), ("Reçeteler", typeof(ReceteForm)),
                    ("Ürün & Stok", typeof(UrunStokForm)), ("Satış & Kasa", typeof(SatisForm)),
                    ("Raporlar", typeof(RaporGrafikForm)), ("AI Optik Asistanı", typeof(AiAsistanForm)),
                    ("Ayarlar", typeof(AyarlarForm))
                };
                foreach (var destination in destinations)
                {
                    var button = Descendants(dashboard).OfType<SimpleButton>()
                        .Single(b => b.Text == destination.Text);
                    bool opened = false;
                    int ticks = 0;
                    using var timer = new System.Windows.Forms.Timer { Interval = 50 };
                    timer.Tick += (_, _) =>
                    {
                        var form = dashboard.OwnedForms.FirstOrDefault(f => f.GetType() == destination.Form && f.Visible);
                        if (form != null)
                        {
                            opened = true;
                            form.Close();
                            timer.Stop();
                        }
                        else if (++ticks > 100)
                        {
                            timer.Stop();
                            foreach (var open in Application.OpenForms.Cast<Form>().Where(f => f != dashboard).ToArray())
                                open.Close();
                        }
                    };
                    timer.Start();
                    button.PerformClick();
                    Assert.True(opened, $"Navigation did not open {destination.Text}.");
                    Assert.True(dashboard.Enabled);
                    Assert.Empty(dashboard.OwnedForms);
                    Assert.Equal("2", Field<LabelControl>(dashboard, "_musteriDegeri").Text);
                }
                Assert.Equal(2, db.Musteriler.Count());
                Assert.Single(db.Satislar);
                dashboard.Close();
            }
            catch (Exception ex) { failure = ex; }
        });
        thread.IsBackground = true;
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(60)), "Dashboard navigation test timed out.");
        if (failure != null) ExceptionDispatchInfo.Capture(failure).Throw();
    }

    private static IEnumerable<Control> Descendants(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            yield return control;
            foreach (Control child in Descendants(control)) yield return child;
        }
    }
}
