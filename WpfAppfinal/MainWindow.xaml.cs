using LiveCharts;
using LiveCharts.Wpf;
using Microsoft.Win32;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace WpfAppfinal
{
    public partial class MainWindow : Window
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private List<PetLostData> _allPets = new();
        private List<PetLostData> _filteredPets = new();

        private string _selectedChartType = "Column";
        private string _selectedChartTypeName = "直條圖 (Column)";
        private string _selectedDimensionKey = "City";
        private string _selectedDimensionName = "縣市分布";

        private readonly Dictionary<string, string> _dimensions = new()
        {
            { "City", "縣市分布" },
            { "PetType", "寵物別 (狗/貓)" },
            { "Breed", "品種分布 (前10)" },
            { "Gender", "性別分布" },
            { "LostMonth", "遺失月份" }
        };

        public MainWindow()
        {
            InitializeComponent();
            UrlTextBox.Text = "data.json";
            InitializeDimensionRadioButtons();
        }

        private void InitializeDimensionRadioButtons()
        {
            DimensionWrapPanel.Children.Clear();
            foreach (var dim in _dimensions)
            {
                RadioButton rb = new RadioButton
                {
                    Content = dim.Value,
                    Tag = dim.Key,
                    GroupName = "DimensionGroup",
                    Margin = new Thickness(8, 4, 14, 4),
                    FontSize = 13,
                    IsChecked = dim.Key == _selectedDimensionKey
                };
                rb.Checked += DimensionRadioButton_Checked;
                DimensionWrapPanel.Children.Add(rb);
            }
        }

        private async void LoadDataButton_Click(object sender, RoutedEventArgs e)
        {
            string source = UrlTextBox.Text.Trim();
            LoadDataButton.IsEnabled = false;
            LoadingOverlay.Visibility = Visibility.Visible;
            StatusTextBlock.Text = "正在讀取寵物遺失資料...";

            try
            {
                var (data, rawJson, sourceLabel) = await LoadPetDataAsync(source);
                _allPets = data;
                ContentTextBox.Text = rawJson;

                PopulateCityFilter();
                ApplyFilterAndRefresh();

                StatusTextBlock.Text = $"[{sourceLabel}] 共載入 {_allPets.Count} 筆資料 | 篩選後 {_filteredPets.Count} 筆";
            }
            catch (Exception ex)
            {
                ContentTextBox.Text = $"讀取發生錯誤：\n{ex.Message}";
                StatusTextBlock.Text = $"讀取失敗：{ex.Message}";
            }
            finally
            {
                LoadingOverlay.Visibility = Visibility.Collapsed;
                LoadDataButton.IsEnabled = true;
            }
        }

        private async Task<(List<PetLostData> Data, string RawJson, string Source)> LoadPetDataAsync(string source)
        {
            if (Uri.TryCreate(source, UriKind.Absolute, out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                try
                {
                    string json = await _httpClient.GetStringAsync(uri);
                    if (json.TrimStart().StartsWith("["))
                    {
                        var list = JsonSerializer.Deserialize<List<PetLostData>>(json, _jsonOptions) ?? new();
                        return (list, JsonSerializer.Serialize(list, _jsonOptions), "即時 API/網址");
                    }
                }
                catch
                {
                    StatusTextBlock.Text = "網址無法連線，改讀取本機 data.json...";
                }
            }

            string localPath = string.IsNullOrWhiteSpace(source) || source.StartsWith("http", StringComparison.OrdinalIgnoreCase)
                ? "data.json"
                : source;

            if (File.Exists(localPath))
            {
                string raw = await File.ReadAllTextAsync(localPath);
                var list = JsonSerializer.Deserialize<List<PetLostData>>(raw, _jsonOptions) ?? new();
                return (list, JsonSerializer.Serialize(list, _jsonOptions), $"本機 {Path.GetFileName(localPath)}");
            }

            LoadingOverlay.Visibility = Visibility.Collapsed;
            var dlg = new OpenFileDialog
            {
                Title = "請選擇寵物遺失 data.json",
                Filter = "JSON 檔案 (*.json)|*.json|所有檔案 (*.*)|*.*",
                FileName = "data.json"
            };
            if (dlg.ShowDialog() == true)
            {
                string raw = await File.ReadAllTextAsync(dlg.FileName);
                var list = JsonSerializer.Deserialize<List<PetLostData>>(raw, _jsonOptions) ?? new();
                return (list, JsonSerializer.Serialize(list, _jsonOptions), $"手動選取 {Path.GetFileName(dlg.FileName)}");
            }

            throw new FileNotFoundException("未找到也未選取 data.json。");
        }

        private void PopulateCityFilter()
        {
            string current = CityComboBox.SelectedItem?.ToString() ?? "全部縣市";
            var cities = _allPets.Select(p => p.City).Distinct().OrderBy(c => c).ToList();
            cities.Insert(0, "全部縣市");
            CityComboBox.ItemsSource = cities;
            CityComboBox.SelectedItem = cities.Contains(current) ? current : "全部縣市";
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            if (!IsLoaded) return;
            ApplyFilterAndRefresh();
        }

        private void ResetFilter_Click(object sender, RoutedEventArgs e)
        {
            PetTypeComboBox.SelectedIndex = 0;
            if (CityComboBox.Items.Count > 0) CityComboBox.SelectedIndex = 0;
            KeywordTextBox.Text = string.Empty;
            ApplyFilterAndRefresh();
        }

        private void ApplyFilterAndRefresh()
        {
            string petType = (PetTypeComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "全部寵物";
            string city = CityComboBox.SelectedItem?.ToString() ?? "全部縣市";
            string keyword = KeywordTextBox.Text.Trim();

            _filteredPets = _allPets.Where(p =>
                (petType == "全部寵物" || p.PetType == petType) &&
                (city == "全部縣市" || p.City == city) &&
                (string.IsNullOrEmpty(keyword) ||
                 p.PetName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                 p.ChipId.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                 p.Breed.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                 p.LostLocation.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                 p.Features.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            ).ToList();

            PetDataGrid.ItemsSource = _filteredPets;
            UpdateChart();
            StatusTextBlock.Text = $"共 {_allPets.Count} 筆 | 篩選後 {_filteredPets.Count} 筆 | 圖表：{_selectedChartTypeName} | 維度：{_selectedDimensionName}";
        }

        private void ChartTypeRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && rb.Tag is string type)
            {
                _selectedChartType = type;
                _selectedChartTypeName = rb.Content?.ToString() ?? type;
                if (IsLoaded) UpdateChart();
            }
        }

        private void DimensionRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && rb.Tag is string dim)
            {
                _selectedDimensionKey = dim;
                _selectedDimensionName = rb.Content?.ToString() ?? dim;
                if (IsLoaded) UpdateChart();
            }
        }

        private void UpdateChart()
        {
            if (_filteredPets.Count == 0)
            {
                PetCartesianChart.Series = new SeriesCollection();
                PetPieChart.Series = new SeriesCollection();
                return;
            }

            var grouped = _filteredPets
                .GroupBy(p => _selectedDimensionKey switch
                {
                    "PetType" => string.IsNullOrWhiteSpace(p.PetType) ? "未填寫" : p.PetType,
                    "Breed" => string.IsNullOrWhiteSpace(p.Breed) ? "未填寫" : p.Breed,
                    "Gender" => string.IsNullOrWhiteSpace(p.Gender) ? "未填寫" : p.Gender,
                    "LostMonth" => p.LostMonth,
                    _ => p.City
                })
                .OrderByDescending(g => g.Count())
                .Take(12)
                .ToList();

            if (_selectedChartType == "Pie")
            {
                PetCartesianChart.Visibility = Visibility.Collapsed;
                PetPieChart.Visibility = Visibility.Visible;

                var pieSeries = new SeriesCollection();
                foreach (var g in grouped)
                {
                    pieSeries.Add(new PieSeries
                    {
                        Title = g.Key,
                        Values = new ChartValues<int> { g.Count() },
                        DataLabels = true
                    });
                }
                PetPieChart.Series = pieSeries;
                return;
            }

            PetPieChart.Visibility = Visibility.Collapsed;
            PetCartesianChart.Visibility = Visibility.Visible;

            PetCartesianChart.AxisX[0].Labels = grouped.Select(g => g.Key).ToList();
            var values = new ChartValues<int>(grouped.Select(g => g.Count()));

            Series series = _selectedChartType switch
            {
                "StackedColumn" => new StackedColumnSeries { Title = _selectedDimensionName, Values = values },
                "Line" => new LineSeries { Title = _selectedDimensionName, Values = values, PointGeometrySize = 8, LineSmoothness = 0.2 },
                _ => new ColumnSeries { Title = _selectedDimensionName, Values = values }
            };

            PetCartesianChart.Series = new SeriesCollection { series };
        }

        private void PetDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PetDataGrid.SelectedItem is not PetLostData pet) return;

            DetailTextBox.Text =
                $"晶片號碼：{pet.ChipId} ｜ 寵物名：{pet.PetName} ｜ 寵物別：{pet.PetType}（{pet.Gender}）\n" +
                $"品種：{pet.Breed} ｜ 毛色：{pet.Color} ｜ 外觀：{pet.Appearance}\n" +
                $"遺失時間：{pet.LostDate} ｜ 遺失地點：{pet.LostLocation}\n" +
                $"特徵：{pet.Features}\n" +
                $"飼主：{pet.OwnerName} ｜ 電話：{pet.Phone} ｜ Email：{pet.Email}";

            if (Uri.TryCreate(pet.PictureUrl, UriKind.Absolute, out var imgUri))
            {
                try
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = imgUri;
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    PetImage.Source = bitmap;
                }
                catch
                {
                    PetImage.Source = null;
                }
            }
            else
            {
                PetImage.Source = null;
            }
        }

        private async void ExportJsonButton_Click(object sender, RoutedEventArgs e)
        {
            if (_filteredPets.Count == 0)
            {
                MessageBox.Show("目前沒有可存檔的篩選資料。", "提示");
                return;
            }

            var dlg = new SaveFileDialog
            {
                Title = "儲存篩選後的寵物遺失資料 (JSON)",
                Filter = "JSON 檔案 (*.json)|*.json",
                FileName = $"pet_lost_filtered_{DateTime.Now:yyyyMMdd_HHmm}.json"
            };
            if (dlg.ShowDialog() == true)
            {
                string json = JsonSerializer.Serialize(_filteredPets, _jsonOptions);
                await File.WriteAllTextAsync(dlg.FileName, json, Encoding.UTF8);
                StatusTextBlock.Text = $"已匯出 {_filteredPets.Count} 筆資料至 {dlg.FileName}";
            }
        }

        private async void ExportCsvButton_Click(object sender, RoutedEventArgs e)
        {
            if (_filteredPets.Count == 0)
            {
                MessageBox.Show("目前沒有可存檔的篩選資料。", "提示");
                return;
            }

            var dlg = new SaveFileDialog
            {
                Title = "儲存篩選後的寵物遺失資料 (CSV)",
                Filter = "CSV 檔案 (*.csv)|*.csv",
                FileName = $"pet_lost_filtered_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };
            if (dlg.ShowDialog() == true)
            {
                var sb = new StringBuilder();
                sb.AppendLine("晶片號碼,寵物名,寵物別,性別,品種,毛色,外觀,遺失時間,縣市,遺失地點,特徵,飼主姓名,連絡電話,EMail,PICTURE");
                foreach (var p in _filteredPets)
                {
                    sb.AppendLine(string.Join(",",
                        Csv(p.ChipId), Csv(p.PetName), Csv(p.PetType), Csv(p.Gender),
                        Csv(p.Breed), Csv(p.Color), Csv(p.Appearance), Csv(p.LostDate),
                        Csv(p.City), Csv(p.LostLocation), Csv(p.Features), Csv(p.OwnerName),
                        Csv(p.Phone), Csv(p.Email), Csv(p.PictureUrl)));
                }
                await File.WriteAllTextAsync(dlg.FileName, sb.ToString(), new UTF8Encoding(true));
                StatusTextBlock.Text = $"已匯出 {_filteredPets.Count} 筆 CSV 至 {dlg.FileName}";
            }
        }

        private static string Csv(string value) =>
            $"\"{(value ?? string.Empty).Replace("\"", "\"\"")}\"";
    }
}