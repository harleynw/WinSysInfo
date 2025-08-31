using Microsoft.Win32;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Management;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace WinSysInfo
{
    internal class SysInfo
    {
        public class ComputerInfo
        {
            public string getSystemManufacturer()
            {
                string manufacturerStr = string.Empty; // Initialize with an empty string to avoid null issues
                if (OperatingSystem.IsWindows())
                {
                    ManagementObjectSearcher processorSearcher = new("SELECT Manufacturer FROM Win32_ComputerSystem");
                    foreach (ManagementObject obj in processorSearcher.Get())
                    {
                        manufacturerStr = obj["Manufacturer"]?.ToString() ?? "Unknown Manufacturer"; // Use null-coalescing operator to handle null values
                        break; // Exit after the first result
                    }
                }
                else
                {
                    manufacturerStr = "System manufacturer information is only available on Windows.";
                }
                return manufacturerStr;
            }
            public string getSystemModel()
            {
                string modelStr = string.Empty; // Initialize with an empty string to avoid null issues
                if (OperatingSystem.IsWindows())
                {
                    ManagementObjectSearcher processorSearcher = new("SELECT Model FROM Win32_ComputerSystem");
                    foreach (ManagementObject obj in processorSearcher.Get())
                    {
                        modelStr = obj["Model"]?.ToString() ?? "Unknown Model"; // Use null-coalescing operator to handle null values
                        break; // Exit after the first result
                    }
                }
                else
                {
                    modelStr = "System model information is only available on Windows.";
                }
                return modelStr;
            }
            public string getSerialNumber()
            {
                string serialStr = string.Empty; // Initialize with an empty string to avoid null issues
                if (OperatingSystem.IsWindows())
                {
                    ManagementObjectSearcher processorSearcher = new("SELECT SerialNumber FROM Win32_BIOS");
                    foreach (ManagementObject obj in processorSearcher.Get())
                    {
                        serialStr = obj["SerialNumber"]?.ToString() ?? "Unknown Serial Number"; // Use null-coalescing operator to handle null values
                        break; // Exit after the first result
                    }
                }
                else
                {
                    serialStr = "Serial number information is only available on Windows.";
                }
                return serialStr;
            }

            public string getMotherboardInfo()
            {
                string mbManufacturerStr = string.Empty; // Initialize with an empty string to avoid null issues
                string mbProductStr = string.Empty;
                string mbVerStr = string.Empty;// Initialize with an empty string to avoid null issues
                if (OperatingSystem.IsWindows())
                {
                    ManagementObjectSearcher processorSearcher = new("SELECT Manufacturer, Product, Version FROM Win32_BaseBoard");
                    foreach (ManagementObject obj in processorSearcher.Get())
                    {
                        mbManufacturerStr = obj["Manufacturer"]?.ToString() ?? "Unknown Manufacturer"; // Use null-coalescing operator to handle null values
                        mbProductStr = obj["Product"]?.ToString() ?? "Unknown Motherboard"; // Use null-coalescing operator to handle null values
                        mbVerStr = obj["Version"]?.ToString() ?? "Unknown Version";
                        break; // Exit after the first result
                    }
                }
                else
                {
                    mbProductStr = "Motherboard information is only available on Windows.";
                }
                return mbManufacturerStr + " " + mbProductStr + " " + mbVerStr;
            }
            public string getOS()
            {
                string osStr = "";
                char separatorChr = '|';
                string[] parts;
                //osStr = $"OS Version: {Environment.OSVersion.Version.Revision}";
                if (OperatingSystem.IsWindows())
                {
                    ManagementObjectSearcher processorSearcher = new("SELECT Name FROM Win32_OperatingSystem");
                    foreach (ManagementObject obj in processorSearcher.Get())
                    {
                        osStr = obj["Name"]?.ToString() ?? "Unknown OS"; // Use null-coalescing operator to handle null values
                        parts = osStr.Split(separatorChr);
                        osStr = parts[0].Trim(); // Take the part before the '|' and trim any extra spaces
                        return osStr;
                        //break; // Exit after the first result
                    }
                }
                else
                {
                    osStr = "Processor information is only available on Windows.";
                }
                return osStr;

                //Console.WriteLine($"Is 64-bit OS: {Environment.Is64BitOperatingSystem}");
                //Console.WriteLine($"Machine Name: {Environment.MachineName}");
                //Console.WriteLine($"Processor Count: {Environment.ProcessorCount}");
                //Console.WriteLine($"System Directory: {Environment.SystemDirectory}");
                //Console.WriteLine($"Logical Drives: {string.Join(", ", Environment.GetLogicalDrives())}");
                
            }
            public string getOsBit()
            {
                string osBitStr;
                if (Environment.Is64BitOperatingSystem)
                    osBitStr = "64-Bit";
                else
                    osBitStr = "32-Bit";
                return osBitStr;
            }
            public string getWindowsProductKey()
            {
                string productKeyStr = String.Empty;
                byte[] digitalProductId = (byte[])Registry.LocalMachine
                        .OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion")
                        .GetValue("DigitalProductId");
                productKeyStr = decodeProductKey(digitalProductId);
                return productKeyStr;
                    
            }
            private static string decodeProductKey(byte[] digitalProductId)
            {
                const int keyStartIndex = 52;
                const int keyEndIndex = keyStartIndex + 15;
                var digits = new[]
                {
                'B', 'C', 'D', 'F', 'G', 'H', 'J', 'K', 'M', 'P', 'Q', 'R',
                'T', 'V', 'W', 'X', 'Y', '2', '3', '4', '6', '7', '8', '9',
            };
                const int decodeLength = 29;
                const int decodeStringLength = 15;
                var decodedChars = new char[decodeLength];
                var hexPid = new ArrayList();
                for (var i = keyStartIndex; i <= keyEndIndex; i++)
                {
                    hexPid.Add(digitalProductId[i]);
                }
                for (var i = decodeLength - 1; i >= 0; i--)
                {
                    // Every sixth char is a separator.
                    if ((i + 1) % 6 == 0)
                    {
                        decodedChars[i] = '-';
                    }
                    else
                    {
                        // Do the actual decoding.
                        var digitMapIndex = 0;
                        for (var j = decodeStringLength - 1; j >= 0; j--)
                        {
                            var byteValue = (digitMapIndex << 8) | (byte)hexPid[j];
                            hexPid[j] = (byte)(byteValue / 24);
                            digitMapIndex = byteValue % 24;
                            decodedChars[i] = digits[digitMapIndex];
                        }
                    }
                }
                return new string(decodedChars);
            }
            public static string decodeProductKeyWin8AndUp(byte[] digitalProductId)
            {
                var key = String.Empty;
                const int keyOffset = 52;
                var isWin8 = (byte)((digitalProductId[66] / 6) & 1);
                digitalProductId[66] = (byte)((digitalProductId[66] & 0xf7) | (isWin8 & 2) * 4);

                const string digits = "BCDFGHJKMPQRTVWXY2346789";
                var last = 0;
                for (var i = 24; i >= 0; i--)
                {
                    var current = 0;
                    for (var j = 14; j >= 0; j--)
                    {
                        current = current * 256;
                        current = digitalProductId[j + keyOffset] + current;
                        digitalProductId[j + keyOffset] = (byte)(current / 24);
                        current = current % 24;
                        last = current;
                    }
                    key = digits[current] + key;
                }

                var keypart1 = key.Substring(1, last);
                var keypart2 = key.Substring(last + 1, key.Length - (last + 1));
                key = keypart1 + "N" + keypart2;

                for (var i = 5; i < key.Length; i += 6)
                {
                    key = key.Insert(i, "-");
                }

                return key;
            }
            public string getProcessorName()
            {
                string nameStr = string.Empty; // Initialize with an empty string to avoid null issues
                char separatorChr = '@';
                string[] parts;
                if (OperatingSystem.IsWindows())
                {
                    ManagementObjectSearcher processorSearcher = new("SELECT Name FROM Win32_Processor");
                    foreach (ManagementObject obj in processorSearcher.Get())
                    {
                        nameStr = obj["Name"]?.ToString() ?? "Unknown Processor"; // Use null-coalescing operator to handle null values
                        parts = nameStr.Split(separatorChr);
                        nameStr = parts[0].Trim(); // Take the part before the '@' and trim any extra spaces
                        break; // Exit after the first result
                    }
                }
                else
                {
                    nameStr = "Processor information is only available on Windows.";
                }
                return nameStr;
            }

            /*public string getProcessorManufacturer()
            {
                string manufacturerStr = string.Empty; // Initialize with an empty string to avoid null issues
                if (OperatingSystem.IsWindows())
                {
                    ManagementObjectSearcher processorSearcher = new("SELECT Manufacturer FROM Win32_Processor");
                    foreach (ManagementObject obj in processorSearcher.Get())
                    {
                        manufacturerStr = obj["Manufacturer"]?.ToString() ?? "Unknown Processor"; // Use null-coalescing operator to handle null values
                        break; // Exit after the first result
                    }
                }
                else
                {
                    manufacturerStr = "Processor information is only available on Windows.";
                }
                return manufacturerStr;
            }*/

            public string getProcessorCores()
            {
                string manufacturerStr = string.Empty; // Initialize with an empty string to avoid null issues
                if (OperatingSystem.IsWindows())
                {
                    ManagementObjectSearcher processorSearcher = new("SELECT NumberOfCores FROM Win32_Processor");
                    foreach (ManagementObject obj in processorSearcher.Get())
                    {
                        manufacturerStr = obj["NumberOfCores"]?.ToString() ?? "Unknown Processor"; // Use null-coalescing operator to handle null values
                        break; // Exit after the first result
                    }
                }
                else
                {
                    manufacturerStr = "Processor information is only available on Windows.";
                }
                return manufacturerStr;
            }

            public string getProcessorThreads()
            {
                string manufacturerStr = string.Empty; // Initialize with an empty string to avoid null issues
                if (OperatingSystem.IsWindows())
                {
                    ManagementObjectSearcher processorSearcher = new("SELECT NumberOfLogicalProcessors FROM Win32_Processor");
                    foreach (ManagementObject obj in processorSearcher.Get())
                    {
                        manufacturerStr = obj["NumberOfLogicalProcessors"]?.ToString() ?? "Unknown Processor"; // Use null-coalescing operator to handle null values
                        break; // Exit after the first result
                    }
                }
                else
                {
                    manufacturerStr = "Processor information is only available on Windows.";
                }
                return manufacturerStr;
            }

            public string getProcessorSpeed()
            {
                string speedStr = string.Empty; // Initialize with an empty string to avoid null issues
                char separatorChr = '@';
                string[] parts;
                if (OperatingSystem.IsWindows())
                {
                    ManagementObjectSearcher processorSearcher = new("SELECT Name FROM Win32_Processor");
                    foreach (ManagementObject obj in processorSearcher.Get())
                    {
                        speedStr = obj["Name"]?.ToString() ?? "Unknown Processor"; // Use null-coalescing operator to handle null values
                        parts = speedStr.Split(separatorChr);
                        speedStr = parts[1].Trim(); // Take the part after the '@' and trim any extra spaces
                        break; // Exit after the first result
                    }
                }
                else
                {
                    speedStr = "Processor information is only available on Windows.";
                }
                return speedStr;
            }

            public string getMemoryGB()
            {
                string memStr = string.Empty; // Initialize with an empty string to avoid null issues
                ObjectQuery wql = new ObjectQuery("SELECT * FROM Win32_OperatingSystem");
                ManagementObjectSearcher searcher = new ManagementObjectSearcher(wql);
                ManagementObjectCollection results = searcher.Get();

                foreach (ManagementObject result in results)
                {
                    // TotalVisibleMemorySize represents the total physical memory in KB
                    long totalMemoryKB = Convert.ToInt64(result["TotalVisibleMemorySize"]);
                    double totalMemoryGB = totalMemoryKB / 1024.0 / 1024.0; // Convert to GB
                    totalMemoryGB = Math.Ceiling(totalMemoryGB);
                    memStr =$"{totalMemoryGB:F2}";
                    break; // Only need the first result
                }
                return memStr;
            }
            public string getGraphicsCard()
            {
                string gpuStr = string.Empty; // Initialize with an empty string to avoid null issues
                if (OperatingSystem.IsWindows())
                {
                    ManagementObjectSearcher gpuSearcher = new("SELECT Name FROM Win32_VideoController");
                    foreach (ManagementObject obj in gpuSearcher.Get())
                    {
                        gpuStr = obj["Name"]?.ToString() ?? "Unknown GPU"; // Use null-coalescing operator to handle null values
                        break; // Exit after the first result
                    }
                }
                else
                {
                    gpuStr = "Graphics card information is only available on Windows.";
                }
                return gpuStr;
            }

            public string getGraphicsMemory()
            {
                string gpuMemStr = string.Empty; // Initialize with an empty string to avoid null issues
                if (OperatingSystem.IsWindows())
                {
                    ManagementObjectSearcher gpuSearcher = new("SELECT AdapterRAM FROM Win32_VideoController");
                    foreach (ManagementObject obj in gpuSearcher.Get())
                    {
                        long adapterRamBytes = Convert.ToInt64(obj["AdapterRAM"] ?? 0);
                        double adapterRamGB = adapterRamBytes / 1024.0 / 1024.0 / 1024.0; // Convert to GB
                        gpuMemStr = $"{adapterRamGB:F2}";
                        break; // Exit after the first result
                    }
                }
                else
                {
                    gpuMemStr = "Graphics card information is only available on Windows.";
                }
                return gpuMemStr;
            }
            public string getHardDriveManufacturer(string driveLetterStr)
            {
                string driveLetter = driveLetterStr;
                string driveStr = string.Empty; // Initialize with an empty string to avoid null issues
                DriveInfo drive = new DriveInfo(driveLetter);
                if (drive.IsReady)
                {
                    driveStr=$"{drive.Name}: {drive.DriveFormat}";
                }
                else
                {
                    driveStr=($"Drive {drive.Name} is not ready.");
                }
                return driveStr;
            }
            public string getAllHardDriveSizes()
            {
                string driveStr = string.Empty; // Initialize with an empty string to avoid null issues
                DriveInfo[] allDrives = DriveInfo.GetDrives();
                int count = 1;
                foreach (DriveInfo d in allDrives)
                {
                    //driveStr = "Drive {0}", d.Name;
                    //driveStr = ("Drive type: {0}", d.DriveType);
                    // Calculate size in GB
                    if (d.IsReady)
                    {
                        double driveTotalSizeGB;

                        driveTotalSizeGB = d.TotalSize / 1024 / 1024 / 1024; // Convert to GB
                        driveStr += "Disk " + count + " - Size: " + driveTotalSizeGB + " GB\n";
                        count++;
                    }
                }
                return driveStr;
            }
            public void DisplayProcessorInfo()
            {
                if (OperatingSystem.IsWindows())
                {
                    Console.WriteLine("Processor Information:");
                    ManagementObjectSearcher processorSearcher = new("SELECT * FROM Win32_Processor");
                    foreach (ManagementObject obj in processorSearcher.Get())
                    {
                        Console.WriteLine($"Name: {obj["Name"]}");
                        Console.WriteLine($"Manufacturer: {obj["Manufacturer"]}");
                        Console.WriteLine($"Number of Cores: {obj["NumberOfCores"]}");
                        Console.WriteLine($"Number of Logical Processors: {obj["NumberOfLogicalProcessors"]}");
                        Console.WriteLine($"Current Clock Speed: {obj["CurrentClockSpeed"]} MHz");
                    }
                }
                else
                {
                    Console.WriteLine("Processor information is only available on Windows.");
                }
            }
        }
    }
}
