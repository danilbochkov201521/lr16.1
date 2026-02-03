using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lr16._1
{

    public partial class Form1 : Form
    {
        private DataInterface data;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            openFileDlg.InitialDirectory = Application.StartupPath;
            if (openFileDlg.ShowDialog() == DialogResult.OK)
            {
                ShowData(openFileDlg.FileName);
            }
        }

        private void ShowData(string datapath)
        {
            try
            {
                data = DataStorage.DataCreator(datapath);
                if (data == null)
                {
                    MessageBox.Show("Не удалось создать объект хранения данных.");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных: " + ex.Message);
                return;
            }

            dgvRaw.DataSource = data.GetRawDataItems();
            dgvRaw.ReadOnly = true;

            dgvSummary.DataSource = data.GetSummaryDataItems();
            dgvSummary.ReadOnly = true;
        }
        class RawDataItem
        {
            public string Name { get; set; }
            public int Group { get; set; }
            public string Part { get; set; }
            public float Price { get; set; }
            public float Count { get; set; }
            public float Sum
            {
                get { return Count * Price; }
            }
        }

        class SummaryDataItem
        {
            public string GroupName { get; set; }
            public float GroupSum { get; set; }
        }

        class Utils
        {
            private static Dictionary<int, string> dict;
            static Utils()
            {
                if (dict == null)
                {
                    dict = new Dictionary<int, string>();
                    dict.Add(0, "Продукты");
                    dict.Add(1, "Бытовая химия");
                    dict.Add(2, "Одежда");
                    dict.Add(3, "Фрукты");
                    dict.Add(4, "Полиграфия");

                }
            }

            public static String GetGroupByNumber(int number)
            {
                if (dict.ContainsKey(number))
                { return dict[number]; }
                else { return "???"; }
            }
        }

        interface DataInterface
        {
            List<RawDataItem> GetRawDataItems();
            List<SummaryDataItem> GetSummaryDataItems();
        }

        class DataStorage : DataInterface
        {
            public bool IsReady
            {
                get
                {
                    if (rawdata == null) return false; else return true;
                }
            }
            private List<RawDataItem> rawdata;
            private List<SummaryDataItem> sumdata;
            private char devider = '%';
            private DataStorage() { }

            private void BuildSummary()
            {
                var tmp = new Dictionary<int, float>();
                if (rawdata != null)
                {
                    foreach (var item in rawdata)
                    {
                        if (tmp.ContainsKey(item.Group))
                        {
                            tmp[item.Group] += item.Sum;
                        }
                        else
                        {
                            tmp[item.Group] = item.Sum;
                        }
                    }
                }

                sumdata = new List<SummaryDataItem>();
                foreach (var kvp in tmp)
                {
                    sumdata.Add(new SummaryDataItem()
                    {
                        GroupName = Utils.GetGroupByNumber(kvp.Key),
                        GroupSum = kvp.Value
                    });
                }
            }

            private bool InitData(string datapath)
            {
                rawdata = new List<RawDataItem>();

                try
                {
                    using (var sr = new StreamReader(datapath, Encoding.UTF8))
                    {
                        string line;
                        while ((line = sr.ReadLine()) != null)
                        {
                            var items = line.Split(devider);
                            if (items.Length < 5) continue;
                            try
                            {
                                var item = new RawDataItem()
                                {
                                    Name = items[0].Trim(),
                                    Part = items[1].Trim(),
                                    Group = Convert.ToInt32(items[2].Trim()),
                                    Price = Convert.ToSingle(items[3].Trim()),
                                    Count = Convert.ToSingle(items[4].Trim())
                                };
                                rawdata.Add(item);
                            }
                            catch (FormatException)
                            {

                                continue;
                            }
                        }
                    }

                    BuildSummary();

                }
                catch (IOException)
                {
                    return false;
                }

                return true;
            }

            public static DataStorage DataCreator(string path)
            {
                DataStorage d = new DataStorage();
                if (d.InitData(path))
                {
                    return d;
                }
                else
                {
                    return null;
                }
            }
            public List<RawDataItem> GetRawDataItems()
            {
                if (this.IsReady)
                    return rawdata;
                else
                    return null;
            }
            public List<SummaryDataItem> GetSummaryDataItems()
            {
                if (this.IsReady)
                    return sumdata;
                else
                    return null;
            }
        }

    }
}

