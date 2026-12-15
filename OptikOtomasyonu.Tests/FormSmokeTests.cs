using System.Reflection;
using System.Runtime.ExceptionServices;
using DevExpress.XtraEditors;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OptikOtomasyonu.Data;
using OptikOtomasyonu.Forms;
using OptikOtomasyonu.Services;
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
                foreach (var form in new XtraForm[] { customers, prescriptions, inventory, sale, reports, assistant })
                {
                    form.Show();
                    Application.DoEvents();
                    Assert.True(form.Visible);
                    Assert.True(form.IsHandleCreated);
                    form.Hide();
                }

                foreach (string name in new[] { "btnKaydet", "btnSil", "btnTemizle", "btnAiOneri" })
                    Assert.NotNull(Field<SimpleButton>(prescriptions, name).Parent);

                reports.Show();
                Application.DoEvents();
                var revenueChart = Field<DevExpress.XtraCharts.ChartControl>(reports, "_chartCiro");
                var stockChart = Field<DevExpress.XtraCharts.ChartControl>(reports, "_chartStok");
                Assert.True(revenueChart.Width > 100 && stockChart.Width > 100,
                    $"Revenue: {revenueChart.Bounds}, Stock: {stockChart.Bounds}, Parent: {revenueChart.Parent?.GetType().Name}");
                Assert.False(revenueChart.Bounds.IntersectsWith(stockChart.Bounds));
                reports.Hide();

                var lens = db.GozlukCamlari.Single();
                lens.CamIndeksi = 1.74;
                sale.Show();
                Field<LookUpEdit>(sale, "lueUrun").EditValue = lens.Id;
                Field<SpinEdit>(sale, "seAdet").Value = 2;
                Field<SpinEdit>(sale, "seIndirim").Value = 30;
                typeof(SatisForm).GetMethod("SepeteEkle_Click", BindingFlags.Instance | BindingFlags.NonPublic)
                    .Invoke(sale, new object[] { null, EventArgs.Empty });
                decimal expected = lens.IndirimliFiyatHesapla(30) * 2;
                Assert.Contains(expected.ToString("N2"), Field<LabelControl>(sale, "lblToplamTutar").Text);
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
}
