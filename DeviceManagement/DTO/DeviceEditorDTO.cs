namespace DeviceManagement.DTO
{
    public class DeviceEditorDTO
    {
        public string DeviceId { get; set; } = "Tự động";

        public string DeviceName { get; set; } = "";

        public int CategoryIndex { get; set; } = -1;

        public string PriceText { get; set; } = "";

        public decimal Quantity { get; set; } = 0;
    }
}