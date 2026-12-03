
using System;
using System.Data;
using System.Collections.Generic;
using System.ComponentModel;
using Npgsql;
using NpgsqlTypes;
using DeviceManagement.DTO;

namespace DeviceManagement.DAL
{
    public class DeviceDAL
    {
        // ==================================
        // 1. LẤY DANH SÁCH THIẾT BỊ
        // ==================================

        public BindingList<DeviceDTO> GetAll()
        {
            var devices = new BindingList<DeviceDTO>();

            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT device_id, device_name,
                           category, price, quantity, image_path
                    FROM devices
                    ORDER BY device_id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        devices.Add(new DeviceDTO
                        {
                            DeviceId = reader.GetInt32(0),
                            DeviceName = reader.GetString(1),
                            Category = reader.GetString(2),
                            Price = reader.GetDecimal(3),
                            Quantity = reader.GetInt32(4),
                            ImagePath = reader.GetString(5)
                        });
                    }
                }
            }

            return devices;
        }

        // ==================================
        // 2. THÊM THIẾT BỊ
        // ==================================

        public int Insert(DeviceDTO device)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();

                return InsertCore(conn, null, device);
            }
        }

        private int InsertCore(
            NpgsqlConnection conn,
            NpgsqlTransaction transaction,
            DeviceDTO device)
        {
            string sql = @"
                INSERT INTO devices
                (device_name, category, price, quantity, image_path)
                VALUES
                (@name, @category, @price, @quantity, @image)
                RETURNING device_id";

            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Transaction = transaction;

                AddParameters(cmd, device);

                cmd.Parameters.Add(
                    "@image", NpgsqlDbType.Text
                ).Value = device.ImagePath ?? "";

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // ==================================
        // 3. CẬP NHẬT THIẾT BỊ
        // ==================================

        public bool Update(
            DeviceDTO device, bool saveImage = false)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    UPDATE devices
                    SET device_name = @name,
                        category = @category,
                        price = @price,
                        quantity = @quantity";

                // Bài 1 không sửa ảnh.
                // Bài 2 và 3 truyền saveImage = true.

                if (saveImage)
                    sql += ", image_path = @image";

                sql += " WHERE device_id = @id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    AddParameters(cmd, device);

                    cmd.Parameters.Add(
                        "@id", NpgsqlDbType.Integer
                    ).Value = device.DeviceId;

                    if (saveImage)
                    {
                        cmd.Parameters.Add(
                            "@image", NpgsqlDbType.Text
                        ).Value = device.ImagePath ?? "";
                    }

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // ==================================
        // 4. XÓA THIẾT BỊ
        // ==================================

        public bool Delete(int id)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    DELETE FROM devices
                    WHERE device_id = @id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // ==================================
        // 5. THAM SỐ SQL
        // ==================================

        private void AddParameters(
            NpgsqlCommand cmd, DeviceDTO device)
        {
            cmd.Parameters.Add(
                "@name", NpgsqlDbType.Varchar, 200
            ).Value = device.DeviceName;

            cmd.Parameters.Add(
                "@category", NpgsqlDbType.Varchar, 100
            ).Value = device.Category;

            cmd.Parameters.Add(
                "@price", NpgsqlDbType.Numeric
            ).Value = device.Price;

            cmd.Parameters.Add(
                "@quantity", NpgsqlDbType.Integer
            ).Value = device.Quantity;
        }

        // ==================================
        // 6. IMPORT DANH SÁCH SẢN PHẨM
        // ==================================

        public void ImportProducts(List<DeviceDTO> products)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();

                using (var transaction = conn.BeginTransaction())
                {
                    foreach (DeviceDTO product in products)
                    {
                        InsertCore(conn, transaction, product);
                    }

                    transaction.Commit();
                }
            }
        }

        // ==================================
        // 7. NHẬP XUẤT KHO
        // ==================================

        public void MoveStock(
            int deviceId, string movementType, int quantity)
        {
            if (quantity <= 0)
                throw new Exception("Số lượng phải lớn hơn 0!");

            if (movementType != "IN" && movementType != "OUT")
                throw new Exception("Loại giao dịch không hợp lệ!");

            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();

                using (var transaction = conn.BeginTransaction())
                {
                    string name;
                    decimal price;
                    int currentQuantity;

                    // Khóa dòng sản phẩm trong giao dịch,
                    // tránh hai thao tác xuất vượt tồn kho.

                    string selectSql = @"
                        SELECT device_name, price, quantity
                        FROM devices
                        WHERE device_id = @id
                        FOR UPDATE";

                    using (var cmd = new NpgsqlCommand(
                        selectSql, conn))
                    {
                        cmd.Transaction = transaction;

                        cmd.Parameters.AddWithValue(
                            "@id", deviceId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                                throw new Exception(
                                    "Không tìm thấy sản phẩm!");

                            name = reader.GetString(0);
                            price = reader.GetDecimal(1);
                            currentQuantity = reader.GetInt32(2);
                        }
                    }

                    long newQuantity = movementType == "IN"
                        ? (long)currentQuantity + quantity
                        : (long)currentQuantity - quantity;

                    if (newQuantity < 0)
                        throw new Exception(
                            "Số lượng xuất vượt quá tồn kho!");

                    if (newQuantity > int.MaxValue)
                        throw new Exception(
                            "Số lượng tồn vượt giới hạn!");

                    string updateSql = @"
                        UPDATE devices
                        SET quantity = @quantity
                        WHERE device_id = @id";

                    using (var cmd = new NpgsqlCommand(
                        updateSql, conn))
                    {
                        cmd.Transaction = transaction;

                        cmd.Parameters.AddWithValue(
                            "@quantity", (int)newQuantity);

                        cmd.Parameters.AddWithValue(
                            "@id", deviceId);

                        cmd.ExecuteNonQuery();
                    }

                    string insertSql = @"
                        INSERT INTO stock_movements
                        (
                            device_id, device_name,
                            movement_type, quantity, unit_price
                        )
                        VALUES
                        (
                            @id, @name,
                            @type, @quantity, @price
                        )";

                    using (var cmd = new NpgsqlCommand(
                        insertSql, conn))
                    {
                        cmd.Transaction = transaction;

                        cmd.Parameters.AddWithValue("@id", deviceId);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@type", movementType);
                        cmd.Parameters.AddWithValue("@quantity", quantity);
                        cmd.Parameters.AddWithValue("@price", price);

                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
            }
        }

        // ==================================
        // 8. LỊCH SỬ NHẬP XUẤT KHO
        // ==================================

        public DataTable GetMovements()
        {
            var table = new DataTable();

            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT movement_id AS ""Mã giao dịch"",
                           device_name AS ""Tên sản phẩm"",
                           CASE movement_type
                               WHEN 'IN' THEN 'Nhập kho'
                               ELSE 'Xuất bán'
                           END AS ""Loại giao dịch"",
                           quantity AS ""Số lượng"",
                           unit_price AS ""Đơn giá"",
                           created_at AS ""Thời gian""
                    FROM stock_movements
                    ORDER BY movement_id DESC";

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    table.Load(reader);
                }
            }

            return table;
        }

        // ==================================
        // 9. BÁO CÁO DOANH THU THEO NGÀY
        // ==================================

        public List<RevenueDTO> GetRevenue()
        {
            var reports = new List<RevenueDTO>();

            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT CAST(created_at AS DATE),
                           SUM(quantity),
                           SUM(quantity * unit_price)
                    FROM stock_movements
                    WHERE movement_type = 'OUT'
                    GROUP BY CAST(created_at AS DATE)
                    ORDER BY CAST(created_at AS DATE) DESC";

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reports.Add(new RevenueDTO
                        {
                            ReportDate = reader.GetDateTime(0),
                            TotalSold = reader.GetInt64(1),
                            Revenue = reader.GetDecimal(2)
                        });
                    }
                }
            }

            return reports;
        }
    }
}
