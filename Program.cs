using System.Reflection;

namespace Homework6;

public abstract class OfficeDevice { 
    public string Name {  get; set; }

    public bool IsOn { get; private set; }

    public OfficeDevice(string n)
    {
        Name = n;
        IsOn = false;
    }

    public void TurnOn()
    {
        IsOn = true;
        Console.WriteLine($"{Name} увімкнено");

    }

    public void TurnOff()
    {
        IsOn = false;
        Console.WriteLine($"{Name} вимкнено");

    }
}

public class Printer : OfficeDevice, IPrintable
{
    public Printer(string name) : base(name) { }

    public void Print()
    {
        Console.WriteLine($"{Name} друкує");
    }
}

public class Scanner : OfficeDevice, IScannable
{
    public Scanner(string name) : base(name) { }

    public void Scan()
    {
        Console.WriteLine($"{Name} сканує");
    }
}

public class Copier : OfficeDevice, ICopyable
{
    public Copier(string name) : base(name) { }

    public void Copy()
    {
        Console.WriteLine($"{Name} копіює");
    }
}

public class Mfu : OfficeDevice, IPrintable, IScannable, ICopyable
{
    public Mfu(string name) : base(name) { }

    public void Print()
    {
        Console.WriteLine($"{Name} друкує");
    }

    public void Scan()
    {
        Console.WriteLine($"{Name} сканує");
    }

    public void Copy()
    {
        Console.WriteLine($"{Name} копіює");
    }
}

public interface IPrintable
{
    public void Print();
}

public interface IScannable
{
    public void Scan();
}

public interface ICopyable
{
    public void Copy();
}



internal class Program
{
    static void Main(string[] args)
    {
        OfficeDevice[] devices = new OfficeDevice[4] { new Printer("HP Printer"), new Scanner("Canon Scanner"), new Copier("Xerox Copier"), new Mfu("Epson MFU") };

        Office office = new Office(devices);

        office.TurnOnAll();
        office.StartPrint();
        office.StartScan();
        office.StartCopy();
        office.TurnOffAll();
    }
}
