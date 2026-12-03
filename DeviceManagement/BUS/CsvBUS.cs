
using DeviceManagement.DTO;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms.VisualStyles;

namespace DeviceManagement.BUS
{
    public class CsvBUS
    {
        private readonly DeviceBUS deviceBUS = new DeviceBUS();

        private static readonly string[] Headers =
        {
            "DeviceId",
            "DeviceName",
            "Category",
            "Price",
            "Quantity",
            "ImagePath"
        };

        // ==================================
        // 1. EXPORT CSV
        // ==================================

        public void Export(
            string filePath, IEnumerable<DeviceDTO> devices)
        {
            using (var writer = new StreamWriter(
                filePath, false, new UTF8Encoding(true)))
            {
                writer.WriteLine(string.Join(",", Headers));

                foreach (DeviceDTO device in devices)
                {
                    string[] fields =
                    {
                        device.DeviceId.ToString(
                            CultureInfo.InvariantCulture),

                        device.DeviceName,

                        device.Category,

                        device.Price.ToString(
                            CultureInfo.InvariantCulture),

                        device.Quantity.ToString(
                            CultureInfo.InvariantCulture),

                        device.ImagePath ?? ""
                    };

                    writer.WriteLine(
                        string.Join(",", fields.Select(Escape)));
                }
            }
        }

        private string Escape(string value)
        {
            value = value ?? "";

            return "\"" +
                value.Replace("\"", "\"\"") + "\"";
        }

        // ==================================
        // 2. ĐỌC FILE CSV
        // ==================================

        public List<DeviceDTO> ReadCsv(string filePath)
        {
            var products = new List<DeviceDTO>();

            using (var parser = new TextFieldParser(
                filePath, Encoding.UTF8, true))
            {
                parser.TextFieldType = FieldType.Delimited;

                parser.SetDelimiters(",");

                parser.HasFieldsEnclosedInQuotes = true;

                if (parser.EndOfData)
                    throw new Exception("File CSV đang trống!");

                string[] headers = parser.ReadFields();

                if (headers == null ||
                    !headers.SequenceEqual(
                        Headers, StringComparer.OrdinalIgnoreCase))
                {
                    throw new Exception(
                        "Tiêu đề CSV không đúng định dạng!");
                }

                int row = 1;

                while (!parser.EndOfData)
                {
                    row++;

                    string[] fields = parser.ReadFields();

                    if (fields == null || fields.Length != 6)
                        throw new Exception(
                            "Bản ghi " + row + " phải có 6 cột!");

                    decimal price;
                    int quantity;

                    if (!decimal.TryParse(
                        fields[3],
                        NumberStyles.AllowDecimalPoint |
                        NumberStyles.AllowLeadingSign,
                        CultureInfo.InvariantCulture,
                        out price))
                    {
                        throw new Exception(
                            "Bản ghi " + row + ": Đơn giá không hợp lệ!");
                    }

                    if (!int.TryParse(
                        fields[4],
                        NumberStyles.Integer,
                        CultureInfo.InvariantCulture,
                        out quantity))
                    {
                        throw new Exception(
                            "Bản ghi " + row + ": Số lượng không hợp lệ!");
                    }

                    // Bỏ qua ID trong CSV.
                    // PostgreSQL sẽ sinh ID mới.

                    var product = new DeviceDTO
                    {
                        DeviceName = fields[1].Trim(),
                        Category = fields[2].Trim(),
                        Price = price,
                        Quantity = quantity,
                        ImagePath = fields[5]
                    };

                    try
                    {
                        deviceBUS.EnsureValid(product);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(
                            "Bản ghi " + row + ": " + ex.Message);
                    }

                    products.Add(product);
                }
            }

            return products;
        }
    }
}
