using System;
using System.Text.Json.Serialization;

namespace WpfAppfinal
{
    public class PetLostData
    {
        [JsonPropertyName("晶片號碼")]
        public string ChipId { get; set; } = string.Empty;

        [JsonPropertyName("寵物名")]
        public string PetName { get; set; } = string.Empty;

        [JsonPropertyName("寵物別")]
        public string PetType { get; set; } = string.Empty;

        [JsonPropertyName("性別")]
        public string Gender { get; set; } = string.Empty;

        [JsonPropertyName("品種")]
        public string Breed { get; set; } = string.Empty;

        [JsonPropertyName("毛色")]
        public string Color { get; set; } = string.Empty;

        [JsonPropertyName("外觀")]
        public string Appearance { get; set; } = string.Empty;

        [JsonPropertyName("特徵")]
        public string Features { get; set; } = string.Empty;

        [JsonPropertyName("遺失時間")]
        public string LostDate { get; set; } = string.Empty;

        [JsonPropertyName("遺失地點")]
        public string LostLocation { get; set; } = string.Empty;

        [JsonPropertyName("飼主姓名")]
        public string OwnerName { get; set; } = string.Empty;

        [JsonPropertyName("連絡電話")]
        public string Phone { get; set; } = string.Empty;

        [JsonPropertyName("EMail")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("PICTURE")]
        public string PictureUrl { get; set; } = string.Empty;

        [JsonIgnore]
        public string City
        {
            get
            {
                if (string.IsNullOrWhiteSpace(LostLocation))
                    return "未填寫";

                string loc = LostLocation.Trim().Replace("台", "臺");
                string[] cities =
                {
                    "臺北市", "新北市", "桃園市", "臺中市", "臺南市", "高雄市",
                    "基隆市", "新竹市", "嘉義市", "新竹縣", "苗栗縣", "彰化縣",
                    "南投縣", "雲林縣", "嘉義縣", "屏東縣", "宜蘭縣", "花蓮縣",
                    "臺東縣", "澎湖縣", "金門縣", "連江縣"
                };

                foreach (var c in cities)
                {
                    if (loc.StartsWith(c, StringComparison.Ordinal))
                        return c;
                }

                return "其他/未標示";
            }
        }

        [JsonIgnore]
        public string LostMonth
        {
            get
            {
                if (string.IsNullOrWhiteSpace(LostDate))
                    return "未知";

                if (DateTime.TryParse(LostDate, out var dt))
                    return dt.ToString("yyyy-MM");

                string trimmed = LostDate.Trim();
                return trimmed.Length >= 7 ? trimmed.Substring(0, 7) : "未知";
            }
        }
    }
}