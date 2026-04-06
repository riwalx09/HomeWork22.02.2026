public class BIOS
{
    public void Execute()
    {
        Console.WriteLine("[BIOS]: Выполнение POST...");
    }
}

public class HardwareChecks
{
    public void CheckMemory()
    {
        Console.WriteLine("[Hardware]: Проверка оперативной памяти...");
    }

    public void CheckDrives()
    {
        Console.WriteLine("[Hardware]: Проверка жестких дисков...");
    }
}