using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsCafe_Bussiness
{
    public class clsDevices
    {
        public int DeviceID {  get; set; }
        public string DeviceName{ get; set; }
        public clsDevices()
        {
            DeviceID = -1;
            DeviceName = "";
        }
        public clsDevices(int deviceID,string devname)
        {
            this.DeviceID = deviceID;
            this.DeviceName = devname;
        }
        public static clsDevices Find(int deviceID)
        {
            string devname = "";
            if (clsDevicesData.Find(deviceID,ref devname))
            {
                return new clsDevices(deviceID, devname);
            }
            else
            {
                return null;
            }

        }
        public static clsDevices FindByName(string DeviceName)
        {
            int devid = 0;
            if (clsDevicesData.FindByName(ref devid,DeviceName))
            {
                return new clsDevices(devid,DeviceName);
            }
            else
            {
                return null;
            }

        }
        public static DataTable GetAllDevices()
        {
            return clsDevices.GetAllDevices();
        }
    }
}
