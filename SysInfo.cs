using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Management;

namespace WinSysInfo
{
    internal class SysInfo
    {
        public class ComputerInfo
        {
            //private object processorSearcher;

            // Fix for CS1503: Argument 1: cannot convert from 'void' to 'bool'
            // The issue is caused by attempting to pass the result of the `DisplayProcessorInfo` method,
            // which has a return type of `void`, to `Console.WriteLine`. Since `Console.WriteLine` expects
            // a string or other printable type, this results in the error.

            /*public static void Main(string[] args) // Fixed: Corrected the order of 'static' and added 'void' as the return type
            {
                ComputerInfo computerInfo = new ComputerInfo();
                Console.WriteLine(computerInfo.getOS());
                Console.WriteLine(computerInfo.getProcessorName());
                Console.WriteLine(computerInfo.getProcessorManufacturer());
                Console.WriteLine(computerInfo.getProcessorCores());
                Console.WriteLine(computerInfo.getProcessorThreads());
                Console.WriteLine(computerInfo.getProcessorSpeed());

                // Corrected the call to DisplayProcessorInfo to remove the invalid Console.WriteLine wrapper
                computerInfo.DisplayProcessorInfo(); // This method already writes to the console
            }*/
            public string getOS()
            {
                string osStr;
                osStr = $"OS Version: {Environment.OSVersion}";
                //Console.WriteLine($"Is 64-bit OS: {Environment.Is64BitOperatingSystem}");
                //Console.WriteLine($"Machine Name: {Environment.MachineName}");
                //Console.WriteLine($"Processor Count: {Environment.ProcessorCount}");
                //Console.WriteLine($"System Directory: {Environment.SystemDirectory}");
                //Console.WriteLine($"Logical Drives: {string.Join(", ", Environment.GetLogicalDrives())}");
                osStr = osStr.Remove(0, 12);
                return osStr;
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

            public string getProcessorManufacturer()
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
            }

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
