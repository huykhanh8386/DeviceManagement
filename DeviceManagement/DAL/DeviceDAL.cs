
using System;
using System.ComponentModel;
using Npgsql;
using NpgsqlTypes;
using DeviceManagement.DTO;

namespace DeviceManagement.DAL
{
    public class DeviceDAL
    {
        // ============================
        // 1. LẤY DANH SÁCH THIẾT BỊ
        // ============================
        public BindingList<DeviceDTO> GetAll()
        {
            BindingList<DeviceDTO> devices = new BindingList<DeviceDTO>();
            using (NpgsqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT device_id,
                           device_name,
                           category,
                           price,
                           quantity
                    FROM devices
                    ORDER BY device_id";

                using (NpgsqlCommand cmd =
                    new NpgsqlCommand(sql, conn))
                {
                    using (NpgsqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DeviceDTO device =
                                new DeviceDTO
                                {
                                    DeviceId = reader.GetInt32(0),
                                    DeviceName = reader.GetString(1),
                                    Category = reader.GetString(2),
                                    Price = reader.GetDecimal(3),
                                    Quantity = reader.GetInt32(4)
                                };
                            devices.Add(device);
                        }
                    }
                }
            }

            return devices;
        }
        // ============================
        // 2. THÊM THIẾT BỊ
        // ============================
        public int Insert(DeviceDTO device)
        {
            using (NpgsqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string sql = @"
                    INSERT INTO devices
                    (
                        device_name,
                        category,
                        price,
                        quantity
                    )
                    VALUES
                    (
                        @device_name,
                        @category,
                        @price,
                        @quantity
                    )
                    RETURNING device_id";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    AddParameters(cmd, device);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        // ============================
        // 3. CẬP NHẬT THIẾT BỊ
        // ============================
        public bool Update(DeviceDTO device)
        {
            using (NpgsqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    UPDATE devices
                    SET device_name = @device_name,
                        category = @category,
                        price = @price,
                        quantity = @quantity
                    WHERE device_id = @device_id";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    AddParameters(cmd, device);
                    cmd.Parameters.Add( "@device_id", NpgsqlDbType.Integer ).Value = device.DeviceId;
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // ============================
        // 4. XÓA THIẾT BỊ
        // ============================
        public bool Delete(int deviceId)
        {
            using (NpgsqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string sql = @"
                    DELETE FROM devices
                    WHERE device_id = @device_id";
                using (NpgsqlCommand cmd =new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.Add( "@device_id", NpgsqlDbType.Integer).Value = deviceId;
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // ============================
        // 5. KHAI BÁO THAM SỐ
        // ============================
        private void AddParameters(NpgsqlCommand cmd, DeviceDTO device)
        {
            cmd.Parameters.Add( "@device_name", NpgsqlDbType.Varchar, 200).Value = device.DeviceName;
            cmd.Parameters.Add("@category",NpgsqlDbType.Varchar, 100 ).Value = device.Category;
            cmd.Parameters.Add("@price", NpgsqlDbType.Numeric).Value = device.Price;
            cmd.Parameters.Add("@quantity",NpgsqlDbType.Integer).Value = device.Quantity;
        }
    }
}
