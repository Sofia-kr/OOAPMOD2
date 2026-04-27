using OOAPMOD2;

class Program
{
    static void Main()
    {
        BrakeSystem myBrakes = new BrakeSystem();
        Mechanic john = new Mechanic(myBrakes);
        john.Repair();

    }
}