using System;
using System.Collections.Generic;
using System.Drawing;
using DevExpress.XtraReports.UI;
using TaekReport.KAEK.Models;
using TaekReport.KAEK.Models.RaporModel;

namespace TaekReport.KAEK.InVitro
{
    public partial class rprInvitroFormu : DevExpress.XtraReports.UI.XtraReport
    {
        public rprInvitroFormu()
        {
            InitializeComponent();
            InitReportEnhancements();
        }

        public rprInvitroFormu(List<InVitroBasvuruFormu> o)
        {
            InitializeComponent();
            objectDataSource1.DataSource = o;
            this.DataSource = o;
            InitReportEnhancements();
        }

        private void InitReportEnhancements()
        {
            HideStaticOptionLabels();
            ConfigureSelectedContainers();
            AttachConditionalEvents();
        }

        private void HideStaticOptionLabels()
        {
            XRLabel[] staticLabels = {
                // 3.3 Cihazın Sınıfı (Sınıf A - D)
                lbl450, lbl451, lbl452, lbl453,
                // 3.3 Sınıflandırma Kuralı (statik kurallar)
                lbl458, lbl459, lbl460, lbl461, lbl462, lbl463, lbl464, lbl465, lbl466, lbl467, lbl468, lbl469, lbl470, lbl471, lbl472, lbl473,
                // 4.3 Karşılaştırma Cihazının Sınıfı (Sınıf A - D)
                lbl671, lbl672, lbl673, lbl674,
                // 4.3 Karşılaştırma Cihazının Sınıflandırma Kuralı (statik kurallar)
                lbl678, lbl679, lbl680, lbl681, lbl682, lbl683, lbl684, lbl685, lbl686, lbl687
            };

            foreach (var lbl in staticLabels)
            {
                if (lbl != null)
                {
                    lbl.Visible = false;
                    lbl.ExpressionBindings.Clear();
                    lbl.Text = string.Empty;
                }
            }

            // 5.1 Çalışma Merkezi Bilgisi: Ham JSON basan lbl710 gizlenir, tablo (tblTeam / dd19) başlığın hemen altına hizalanır
            if (lbl710 != null)
            {
                lbl710.Visible = false;
                lbl710.ExpressionBindings.Clear();
                lbl710.Text = string.Empty;
            }
            if (dd18 != null)
            {
                dd18.HeightF = 273.51F;
            }
            XRTableCell[] teamCells = { tc712, tc713, tc714, tc715 };
            foreach (var cell in teamCells)
            {
                if (cell != null)
                {
                    cell.CanGrow = true;
                    cell.WordWrap = true;
                    cell.Multiline = true;
                }
            }
        }

        private void ConfigureSelectedContainers()
        {
            XRLabel[] containers = { lbl449, lbl457, lbl670, lbl677 };
            foreach (var c in containers)
            {
                if (c == null) continue;
                c.ExpressionBindings.Clear();
                c.Borders = DevExpress.XtraPrinting.BorderSide.All;
                c.BorderWidth = 1F;
                c.BorderColor = Color.FromArgb(110, 110, 110);
                c.BackColor = Color.White;
                c.ForeColor = Color.Black;
                c.Font = new Font("Arial", 8.5F, FontStyle.Regular);
                c.Padding = new DevExpress.XtraPrinting.PaddingInfo(6, 6, 4, 4, 100F);
                c.Multiline = true;
                c.WordWrap = true;
                c.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            }
        }

        private InVitroBasvuruFormu GetCurrentFormData()
        {
            var row = GetCurrentRow() as InVitroBasvuruFormu;
            if (row != null) return row;

            var list = DataSource as List<InVitroBasvuruFormu>;
            if (list != null && list.Count > 0) return list[0];

            var odsList = objectDataSource1?.DataSource as List<InVitroBasvuruFormu>;
            if (odsList != null && odsList.Count > 0) return odsList[0];

            return null;
        }

        private static string PickText(string resolvedMetin, string rawValue)
        {
            if (!string.IsNullOrWhiteSpace(resolvedMetin)) return resolvedMetin.Trim();
            if (!string.IsNullOrWhiteSpace(rawValue)) return rawValue.Trim();
            return string.Empty;
        }

        private void AttachConditionalEvents()
        {
            // 3.3 Cihazın Sınıfı & Sınıflandırma Kuralı (sadece seçili olanı göster)
            if (lbl449 != null)
            {
                lbl449.BeforePrint += (s, e) =>
                {
                    var d = GetCurrentFormData();
                    lbl449.Text = PickText(d?.CihazSinifiMetin, d?.InVitroFormu?.CIHAZSINIFI);
                };
            }
            if (lbl457 != null)
            {
                lbl457.BeforePrint += (s, e) =>
                {
                    var d = GetCurrentFormData();
                    lbl457.Text = PickText(d?.SiniflandirmaKuraliMetin, d?.InVitroFormu?.SINIFLANDIRMAKURALI);
                };
            }

            // 4.3 Karşılaştırma Cihazının Sınıfı & Sınıflandırma Kuralı (sadece KARSILASTIRMAVARMI == 1 ise ve sadece seçili olanı göster)
            if (lbl670 != null)
            {
                lbl670.BeforePrint += (s, e) =>
                {
                    var d = GetCurrentFormData();
                    lbl670.Text = (d?.InVitroFormu?.KARSILASTIRMAVARMI == 1)
                        ? PickText(d?.KarsilastirmaCihazSinifMetin, d?.InVitroFormu?.KARSILASTIRMACIHAZ_SINIF)
                        : string.Empty;
                };
            }
            if (lbl677 != null)
            {
                lbl677.BeforePrint += (s, e) =>
                {
                    var d = GetCurrentFormData();
                    lbl677.Text = (d?.InVitroFormu?.KARSILASTIRMAVARMI == 1)
                        ? PickText(d?.KarsilastirmaCihazKuralMetin, d?.InVitroFormu?.KARSILASTIRMACIHAZ_KURAL)
                        : string.Empty;
                };
            }

            // 5.2 Etik Kurul Kararı: Sadece EKK001 ("Etik kurul kararı var") seçili ise Karar No ve Karar Tarihi basılsın
            Action<XRLabel> clearIfNotEkk001 = (lbl) =>
            {
                if (lbl == null) return;
                lbl.BeforePrint += (s, e) =>
                {
                    var d = GetCurrentFormData();
                    var karar = d?.InVitroFormu?.ETIKKURULKARARI ?? "";
                    if (karar.IndexOf("EKK001", StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        lbl.Text = string.Empty;
                    }
                };
            };
            clearIfNotEkk001(lbl724);
            clearIfNotEkk001(lbl726);

            // Karşılaştırma yoksa (KARSILASTIRMAVARMI != 1) alt checkbox ve alanları temizle
            XRCheckBox[] karsilastirmaChecks = { chk626, chk628, chk634, chk636, chk639, chk641, chk645, chk647, chk696, chk698 };
            foreach (var chk in karsilastirmaChecks)
            {
                if (chk == null) continue;
                chk.BeforePrint += (s, e) =>
                {
                    var d = GetCurrentFormData();
                    if (d?.InVitroFormu?.KARSILASTIRMAVARMI != 1)
                    {
                        chk.Checked = false;
                    }
                };
            }

            // Karşılaştırma cihazı CE işaretli değilse CE kapsamı checkboxlarını temizle
            XRCheckBox[] karsiCeKapsamChecks = { chk639, chk641 };
            foreach (var chk in karsiCeKapsamChecks)
            {
                if (chk == null) continue;
                chk.BeforePrint += (s, e) =>
                {
                    var d = GetCurrentFormData();
                    if (d?.InVitroFormu?.KARSILASTIRMAVARMI != 1 || d?.InVitroFormu?.KARSILASTIRMACIHAZ_CEVARMI != 1)
                    {
                        chk.Checked = false;
                    }
                };
            }

            XRLabel[] karsilastirmaLabels = { lbl651, lbl654, lbl659, lbl661, lbl664, lbl667, lbl690, lbl693, lbl701 };
            foreach (var lbl in karsilastirmaLabels)
            {
                if (lbl == null) continue;
                lbl.BeforePrint += (s, e) =>
                {
                    var d = GetCurrentFormData();
                    if (d?.InVitroFormu?.KARSILASTIRMAVARMI != 1)
                    {
                        lbl.Text = string.Empty;
                    }
                };
            }

            // CE İşareti yoksa CE kapsamı checkboxlarını temizle
            XRCheckBox[] ceKapsamChecks = { chk508, chk510, chk512 };
            foreach (var chk in ceKapsamChecks)
            {
                if (chk == null) continue;
                chk.BeforePrint += (s, e) =>
                {
                    var d = GetCurrentFormData();
                    if (d?.InVitroFormu?.CEISARETILIMI != 1)
                    {
                        chk.Checked = false;
                    }
                };
            }

            // Diğer Evet/Hayır alanları seçili değilse bağlı metin alanlarını boşalt
            Action<XRLabel, Func<InVitroBasvuruFormu, bool>> clearUnless = (lbl, condition) =>
            {
                if (lbl == null) return;
                lbl.BeforePrint += (s, e) =>
                {
                    var d = GetCurrentFormData();
                    if (d == null || !condition(d))
                    {
                        lbl.Text = string.Empty;
                    }
                };
            };

            clearUnless(lbl342, d => d.InVitroFormu?.CihazINVITROBIRLIKTEMI == 1);
            clearUnless(lbl350, d => d.InVitroFormu?.CihazBESERIBIRLIKTEMI == 1);
            clearUnless(lbl535, d => d.InVitroFormu?.ONCEKIABARASTIRMASIVARMI == 1);
            clearUnless(lbl544, d => d.InVitroFormu?.ULUSALBILIMSELFIKIRVARMI == 1);
            clearUnless(lbl651, d => d.InVitroFormu?.KARSILASTIRMAVARMI == 1 && d.InVitroFormu?.KARSILASTIRMACIHAZ_UTSVARMI == 1);
            clearUnless(lbl701, d => d.InVitroFormu?.KARSILASTIRMAVARMI == 1 && d.InVitroFormu?.KARSICIHAZ_TIBBIMADDEVARMI == 1);

            XRLabel[] yasalTemsilciLabels = { lbl58, lbl60, lbl62, lbl64, lbl66, lbl68, lbl70, lbl76, lbl78, lbl80 };
            foreach (var lbl in yasalTemsilciLabels)
            {
                clearUnless(lbl, d => d.InVitroFormu?.YASALTEMSILCIVARMI == 1);
            }

            // 6.1 Belgeler: Tarih ve Versiyon numaralarını her belge için alt alta satır olarak doldur
            BindDocRows(dr774, dc774, dl776, dl778, d => d?.ArastirmaProtokolFormu != null ? new List<DOSYABILGILERI> { d.ArastirmaProtokolFormu } : null);
            BindDocRows(dr784, dc784, dl786, dl788, d => d?.listBGOF);
            BindDocRows(dr791, dc791, dl793, dl795, d => d?.listOlguRaporFormu);
            BindDocRows(dr800, dc800, dl802, dl804, d => d?.listArastirmaciBrosuru);
        }

        private void BindDocRows(
            XRTableRow row,
            XRTableCell cell,
            XRLabel lblTarihVal,
            XRLabel lblVersiyonVal,
            Func<InVitroBasvuruFormu, List<DOSYABILGILERI>> listSelector)
        {
            if (cell == null) return;

            cell.CanGrow = true;
            if (lblTarihVal != null)
                lblTarihVal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            if (lblVersiyonVal != null)
                lblVersiyonVal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;

            cell.BeforePrint += (s, e) =>
            {
                for (int idx = cell.Controls.Count - 1; idx >= 0; idx--)
                {
                    if (cell.Controls[idx].Tag as string == "dynDocRow")
                    {
                        cell.Controls.RemoveAt(idx);
                    }
                }

                var items = listSelector(GetCurrentFormData());
                if (items == null || items.Count == 0)
                {
                    if (lblTarihVal != null) lblTarihVal.Text = string.Empty;
                    if (lblVersiyonVal != null) lblVersiyonVal.Text = string.Empty;
                    if (row != null) row.HeightF = 24F;
                    return;
                }

                if (lblTarihVal != null) lblTarihVal.Text = (items[0]?.TARIH ?? "").Trim();
                if (lblVersiyonVal != null) lblVersiyonVal.Text = (items[0]?.VERSION ?? "").Trim();

                for (int i = 1; i < items.Count; i++)
                {
                    float y = 3F + (i * 24F);
                    var doc = items[i];

                    cell.Controls.AddRange(new XRControl[]
                    {
                        CreateDocRowLabel("Tarih:", 4F, y, 40F, false),
                        CreateDocRowLabel((doc?.TARIH ?? "").Trim(), 48F, y, 95F, true),
                        CreateDocRowLabel("Versiyon numarası:", 156F, y, 130F, false),
                        CreateDocRowLabel((doc?.VERSION ?? "").Trim(), 290F, y, 95F, true)
                    });
                }

                if (row != null)
                {
                    row.HeightF = Math.Max(24F, (items.Count * 24F) + 4F);
                }
            };
        }

        private static XRLabel CreateDocRowLabel(string text, float x, float y, float width, bool boxed)
        {
            var lbl = new XRLabel
            {
                Tag = "dynDocRow",
                Text = text,
                CanGrow = false,
                Font = new System.Drawing.Font("Calibri", 10F),
                LocationFloat = new DevExpress.Utils.PointFloat(x, y),
                SizeF = new System.Drawing.SizeF(width, 18F),
                TextAlignment = boxed
                    ? DevExpress.XtraPrinting.TextAlignment.MiddleCenter
                    : DevExpress.XtraPrinting.TextAlignment.MiddleLeft
            };

            if (boxed)
            {
                lbl.Borders = DevExpress.XtraPrinting.BorderSide.All;
                lbl.BorderWidth = 1.5F;
                lbl.BorderColor = System.Drawing.Color.Black;
            }
            else
            {
                lbl.Borders = DevExpress.XtraPrinting.BorderSide.None;
            }

            return lbl;
        }
    }
}
