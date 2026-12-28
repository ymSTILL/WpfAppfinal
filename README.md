寵物遺失啟事監測與分析系統（WpfAppfinal）

本專案以課程範例 6（AQI 空氣品質監測）的 WPF 架構為基礎改寫，結合政府開放資料（農業部「寵物遺失啟事」data.json 或線上 JSON 來源）與第三方圖表元件 LiveCharts.Wpf，提供條件篩選、多維度統計視覺化、單筆寵物詳情與照片預覽，以及篩選資料存檔（JSON / CSV）功能。

功能特色

多來源資料載入：支援輸入 HTTP/HTTPS JSON 陣列網址讀取；若無連線或使用本機來源，自動讀取 data.json，找不到時可透過檔案對話方塊手動選取。

即時條件篩選：可依寵物別（全部寵物、狗、貓）、縣市下拉選單與關鍵字（比對寵物名、晶片號碼、品種、遺失地點、特徵）即時篩選，並支援一鍵重設。

多維度統計圖表（LiveCharts.Wpf）：

圖表類型：直條圖（Column）、折線圖（Line）、堆疊長條圖（StackedColumn）、圓餅圖（Pie）。

統計維度：縣市分布、寵物別（狗/貓）、品種分布（前 10）、性別分布、遺失月份。

單筆詳情與照片預覽：點選左側 DataGrid 資料列，下方即顯示晶片、品種、毛色、特徵、遺失時間/地點與飼主聯絡資訊，並嘗試載入 PICTURE 網址圖片。

篩選資料匯出：可將目前篩選後的結果匯出為 UTF-8 JSON 或含 UTF-8 BOM 的 CSV（方便 Excel 開啟不亂碼）。

專案結構

WpfAppfinal/
├── PetLostData.cs          # 資料模型與衍生欄位（City、LostMonth）
├── MainWindow.xaml         # WPF 介面配置與 LiveCharts 元件
├── MainWindow.xaml.cs      # 非同步載入、篩選、繪圖、圖片預覽與匯出邏輯
├── data.json               # 寵物遺失啟事資料檔
└── README.md               # 專案說明文件


環境與設定需求

開發環境：Visual Studio（支援 WPF / .NET）。

NuGet 套件：安裝 LiveCharts.Wpf。

資料檔輸出設定：在方案總管對 data.json 按右鍵 → 屬性 → 建置動作 設為 內容（或依專案需求設定），複製到輸出目錄 設為 永遠複製 或 如果較新則複製。

命名空間確認：PetLostData.cs、MainWindow.xaml（x:Class="WpfAppfinal.MainWindow"）與 MainWindow.xaml.cs 皆使用 WpfAppfinal。

操作說明

啟動 WpfAppfinal，確認頂部來源列為 data.json（或填入可用的 JSON 網址）。

點擊 載入資料，左側會顯示篩選後的清單與 JSON 原始內容。

使用寵物別、縣市或關鍵字縮小範圍，右側圖表與狀態列會同步更新。

切換圖表類型與統計維度進行分析，並點選任一筆寵物查看詳細資訊與照片。

點擊 存檔 JSON 或 存檔 CSV，儲存目前篩選出的資料。

繳交與展示資訊

GitHub 儲存庫：[請填入你的 GitHub 連結]

YouTube 展示影片（約 1～2 分鐘，公開）：[請填入你的 YouTube 連結]

文件報告：搭配 WpfAppfinal_寵物遺失啟事專題報告.docx 補上實際執行截圖後轉存 PDF 繳交。
