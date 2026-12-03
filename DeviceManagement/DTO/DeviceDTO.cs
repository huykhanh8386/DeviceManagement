using System.Collections.Generic;
using System.ComponentModel;

namespace DeviceManagement.DTO
{
    public class DeviceDTO : INotifyPropertyChanged
    {
        private int deviceId;
        private string deviceName;
        private string category;
        private decimal price;
        private int quantity;

        public int DeviceId
        {
            get { return deviceId; }
            set { SetField(ref deviceId, value, nameof(DeviceId)); }
        }

        public string DeviceName
        {
            get { return deviceName; }
            set { SetField(ref deviceName, value, nameof(DeviceName)); }
        }

        public string Category
        {
            get { return category; }
            set { SetField(ref category, value, nameof(Category)); }
        }

        public decimal Price
        {
            get { return price; }
            set { SetField(ref price, value, nameof(Price)); }
        }

        public int Quantity
        {
            get { return quantity; }
            set { SetField(ref quantity, value, nameof(Quantity)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void SetField<T>(
            ref T field,
            T value,
            string propertyName)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return;

            field = value;

            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}