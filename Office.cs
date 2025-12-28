using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework6;

internal class Office
{
    public OfficeDevice[] arr;

    public Office(OfficeDevice[] a)
    {
        arr = a;
    }

    public void TurnOnAll()
    {
        foreach (OfficeDevice device in arr)
        {
            device.TurnOn();
        }
    }

    public void TurnOffAll()
    {
        foreach (OfficeDevice device in arr)
        {
            device.TurnOff();
        }
    }

    public void StartPrint()
    {
        foreach (OfficeDevice device in arr)
        {
            if (device is IPrintable printable)
            {
                printable.Print();
            }
        }
    }

    public void StartScan()
    {
        foreach (OfficeDevice device in arr)
        {
            if (device is IScannable scannable)
            {
                scannable.Scan();
            }
        }
    }


    public void StartCopy()
    {
        foreach (OfficeDevice device in arr)
        {
            if (device is ICopyable copyable)
            {
                copyable.Copy();
            }
        }
    }
}
