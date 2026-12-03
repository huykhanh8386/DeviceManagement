
using System;
using System.Linq;
using System.Globalization;
using System.Collections.Generic;
using System.ComponentModel;
using DeviceManagement.DAL;
using DeviceManagement.DTO;

namespace DeviceManagement.BUS
{
    public class DeviceBUS
    {
        private readonly DeviceDAL deviceDAL =new DeviceDAL();
        public static readonly CultureInfo Vi =CultureInfo.GetCultureInfo("vi-VN");
        public static readonly string[] Categories =
        {
            "Laptop",
            "Điện thoại",
            "Máy tính bảng",
            "Màn hình",
            "Phụ kiện",
            "Tivi",
            "Thiết bị gia dụng",
            "Khác"
        };

        // 1. LẤY DANH SÁCH THIẾT BỊ
        public BindingList<DeviceDTO> GetAll()
        {
            return deviceDAL.GetAll();
        }

        // 2. KIỂM TRA DỮ LIỆU NHẬP
        public Dictionary<string, string> Validate(
            DeviceEditorDTO editor,
            out DeviceDTO device)
        {
            Dictionary<string, string> errors = new Dictionary<string, string>();
            device = null;
            string name =(editor.DeviceName ?? "").Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                errors["DeviceName"] ="Tên thiết bị không được để trống!";
            }
            else if (name.Length > 200)
            {
                errors["DeviceName"] = "Tên thiết bị tối đa 200 ký tự!";
            }

            if (editor.CategoryIndex < 0 ||
                editor.CategoryIndex >= Categories.Length)
            {
                errors["Category"] ="Vui lòng chọn loại thiết bị!";
            }

            decimal price;

            NumberStyles style =
                NumberStyles.AllowLeadingSign |
                NumberStyles.AllowLeadingWhite |
                NumberStyles.AllowTrailingWhite |
                NumberStyles.AllowDecimalPoint;

            if (!decimal.TryParse(
                    editor.PriceText,
                    style,
                    Vi,
                    out price)
                || price < 0
                || price > 9999999999999999.99m
                || decimal.Round(price, 2) != price)
            {
                errors["Price"] = "Đơn giá phải là số không âm, "+ "tối đa 2 chữ số thập phân!";
            }
            if (editor.Quantity < 0 ||
                editor.Quantity > int.MaxValue ||
                decimal.Truncate(editor.Quantity)
                    != editor.Quantity)
            {
                errors["Quantity"] = "Số lượng không hợp lệ!";
            }

            if (errors.Count == 0)
            {
                device = new DeviceDTO
                {
                    DeviceName = name,
                    Category = Categories[editor.CategoryIndex],
                    Price = price,
                    Quantity = (int)editor.Quantity
                };
            }

            return errors;
        }

        // 3. KIỂM TRA NGHIỆP VỤ

        private void EnsureValid(DeviceDTO device)
        {
            if (device == null)
            {
                throw new ArgumentNullException( nameof(device));
            }
            if (string.IsNullOrWhiteSpace(device.DeviceName)|| device.DeviceName.Length > 200)
            {
                throw new ArgumentException("Tên thiết bị không hợp lệ!");
            }

            if (!Categories.Contains(device.Category))
            {
                throw new ArgumentException("Loại thiết bị không hợp lệ!");
            }

            if (device.Price < 0 ||
                device.Price > 9999999999999999.99m ||
                decimal.Round(device.Price, 2) != device.Price)
            {
                throw new ArgumentException("Đơn giá không hợp lệ!");
            }
            if (device.Quantity < 0)
            {
                throw new ArgumentException("Số lượng không hợp lệ!");
            }
        }
        // 4. THÊM THIẾT BỊ
        public int Add(DeviceDTO device)
        {
            EnsureValid(device);
            return deviceDAL.Insert(device);
        }
        // 5. CẬP NHẬT THIẾT BỊ
        public bool Update(DeviceDTO device)
        {
            EnsureValid(device);
            if (device.DeviceId <= 0)
            {
                throw new ArgumentException("Mã thiết bị không hợp lệ!");
            }
            return deviceDAL.Update(device);
        }

        // 6. XÓA THIẾT BỊ
        public bool Delete(int deviceId)
        {
            if (deviceId <= 0)
            {
                throw new ArgumentException("Mã thiết bị không hợp lệ!");
            }
            return deviceDAL.Delete(deviceId);
        }
    }
}
