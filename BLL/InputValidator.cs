using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace BLL
{
    /// <summary>
    /// Kiểm tra dữ liệu nhập dùng chung cho các Form.
    /// Mọi hàm trả về chuỗi thông báo lỗi; chuỗi rỗng ("") nghĩa là hợp lệ.
    /// </summary>
    public static class InputValidator
    {
        private static readonly Regex PhoneRegex = new Regex(@"^(0|\+84)\d{9}$");
        private static readonly Regex EmailRegex =
            new Regex(@"^[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}$");

        /// <summary>Bắt buộc nhập (và không vượt quá maxLength nếu maxLength &gt; 0).</summary>
        public static string Required(string value, string fieldName, int maxLength = 0)
        {
            if (string.IsNullOrWhiteSpace(value))
                return fieldName + " không được để trống.";
            if (maxLength > 0 && value.Trim().Length > maxLength)
                return fieldName + " không được dài quá " + maxLength + " ký tự.";
            return "";
        }

        /// <summary>Độ dài tối đa (cho trường không bắt buộc).</summary>
        public static string MaxLength(string value, int maxLength, string fieldName)
        {
            if (!string.IsNullOrWhiteSpace(value) && value.Trim().Length > maxLength)
                return fieldName + " không được dài quá " + maxLength + " ký tự.";
            return "";
        }

        /// <summary>Số điện thoại (không bắt buộc): 10 số bắt đầu bằng 0 hoặc +84 và 9 số.</summary>
        public static string Phone(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";
            if (!PhoneRegex.IsMatch(value.Trim()))
                return "Số điện thoại không hợp lệ (ví dụ: 0901234567).";
            return "";
        }

        /// <summary>Email (không bắt buộc).</summary>
        public static string Email(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";
            if (value.Trim().Length > 100) return "Email không được dài quá 100 ký tự.";
            if (!EmailRegex.IsMatch(value.Trim()))
                return "Email không hợp lệ (ví dụ: ten@example.com).";
            return "";
        }

        /// <summary>Kiểm tra giá trị số thực trong khoảng [min, max].</summary>
        public static string InRange(double value, double min, double max, string fieldName)
        {
            if (value < min || value > max)
                return fieldName + " phải nằm trong khoảng từ " + min.ToString(CultureInfo.InvariantCulture) +
                       " đến " + max.ToString(CultureInfo.InvariantCulture) + ".";
            return "";
        }

        /// <summary>Đọc chuỗi thành số thực (chấp nhận dấu . hoặc ,) và kiểm tra khoảng giá trị.</summary>
        public static string NumberInRange(string text, double min, double max, string fieldName, out double value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text))
                return fieldName + " không được để trống.";
            if (!double.TryParse(text.Trim().Replace(',', '.'), NumberStyles.Float,
                    CultureInfo.InvariantCulture, out value))
                return fieldName + " phải là số.";
            return InRange(value, min, max, fieldName);
        }

        /// <summary>Đọc chuỗi thành số nguyên và kiểm tra khoảng giá trị.</summary>
        public static string IntInRange(string text, int min, int max, string fieldName, out int value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text))
                return fieldName + " không được để trống.";
            if (!int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                return fieldName + " phải là số nguyên.";
            return InRange(value, min, max, fieldName);
        }

        /// <summary>Ngày không được lớn hơn ngày hiện tại và không nhỏ hơn năm 1900.</summary>
        public static string DateNotInFuture(DateTime date, string fieldName)
        {
            if (date.Date > DateTime.Today)
                return fieldName + " không được lớn hơn ngày hiện tại.";
            if (date.Year < 1900)
                return fieldName + " không hợp lệ.";
            return "";
        }
    }
}
