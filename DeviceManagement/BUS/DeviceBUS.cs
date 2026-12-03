
using System;
using System.Data;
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
        private readonly DeviceDAL dal = new DeviceDAL();

        public static readonly CultureInfo Vi =
            CultureInfo.GetCultureInfo("vi-VN");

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

        public BindingList<DeviceDTO> GetAll()
        {
            return dal.GetAll();
        }

        // ==================================
        // KIỂM TRA DỮ LIỆU NHẬP
        // ==================================

        public Dictionary<string, string> Validate(
            DeviceEditorDTO editor, out DeviceDTO device)
        {
            var errors = new Dictionary<string, string>();

            device = null;

            string name = (editor.DeviceName ?? "").Trim();

            if (string.IsNullOrWhiteSpace(name) ||
                name.Length > 200)
            {
                errors["DeviceName"] =
                    "Tên thiết bị phải từ 1 đến 200 ký tự!";
            }

            if (editor.CategoryIndex < 0 ||
                editor.CategoryIndex >= Categories.Length)
            {
                errors["Category"] =
                    "Vui lòng chọn loại thiết bị!";
            }

            decimal price;

            NumberStyles style =
                NumberStyles.AllowLeadingWhite |
                NumberStyles.AllowTrailingWhite |
                NumberStyles.AllowLeadingSign |
                NumberStyles.AllowDecimalPoint;

            if (!decimal.TryParse(
                    editor.PriceText, style, Vi, out price)
                || price < 0
                || price > 9999999999999999.99m
                || decimal.Round(price, 2) != price)
            {
                errors["Price"] =
                    "Đơn giá không hợp lệ hoặc nhỏ hơn 0!";
            }

            if (editor.Quantity < 0 ||
                editor.Quantity > int.MaxValue ||
                decimal.Truncate(editor.Quantity)
                    != editor.Quantity)
            {
                errors["Quantity"] =
                    "Số lượng tồn không hợp lệ!";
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

        // ==================================
        // KIỂM TRA NGHIỆP VỤ
        // ==================================

        public void EnsureValid(DeviceDTO device)
        {
            if (device == null)
                throw new ArgumentNullException(nameof(device));

            if (string.IsNullOrWhiteSpace(device.DeviceName) ||
                device.DeviceName.Length > 200)
                throw new Exception("Tên thiết bị không hợp lệ!");

            if (!Categories.Contains(device.Category))
                throw new Exception("Loại thiết bị không hợp lệ!");

            if (device.Price < 0 ||
                device.Price > 9999999999999999.99m ||
                decimal.Round(device.Price, 2) != device.Price)
                throw new Exception("Đơn giá không hợp lệ!");

            if (device.Quantity < 0)
                throw new Exception("Số lượng không hợp lệ!");
        }

        public int Add(DeviceDTO device)
        {
            EnsureValid(device);

            return dal.Insert(device);
        }

        public bool Update(
            DeviceDTO device, bool saveImage = false)
        {
            EnsureValid(device);

            if (device.DeviceId <= 0)
                throw new Exception("Mã thiết bị không hợp lệ!");

            return dal.Update(device, saveImage);
        }

        public bool Delete(int id)
        {
            if (id <= 0)
                throw new Exception("Mã thiết bị không hợp lệ!");

            return dal.Delete(id);
        }

        // ==================================
        // IMPORT CSV VÀO DATABASE
        // ==================================

        public void ImportProducts(List<DeviceDTO> products)
        {
            foreach (DeviceDTO product in products)
                EnsureValid(product);

            dal.ImportProducts(products);
        }

        // ==================================
        // NHẬP XUẤT KHO
        // ==================================

        public void MoveStock(
            int deviceId, string type, int quantity)
        {
            if (deviceId <= 0)
                throw new Exception("Vui lòng chọn sản phẩm!");

            if (quantity <= 0)
                throw new Exception("Số lượng phải lớn hơn 0!");

            if (type != "IN" && type != "OUT")
                throw new Exception("Loại giao dịch không hợp lệ!");

            dal.MoveStock(deviceId, type, quantity);
        }

        public DataTable GetMovements()
        {
            return dal.GetMovements();
        }

        // ==================================
        // THỐNG KÊ DOANH THU
        // ==================================

        public List<RevenueDTO> GetRevenue()
        {
            return dal.GetRevenue();
        }
    }
}
