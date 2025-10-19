using static ACProg.ProcessMemory;
using ACProg;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

class Program
{
    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    private static bool IsKeyPressed(int vKey)
    {
        return (GetAsyncKeyState(vKey) & 0x8000) != 0;
    }
    static void Main(string[] args)
    {

        int processID = GetProcessIDByName("ac_client.exe");
        if (processID == 0)
        {
            Console.WriteLine("Процесс не запущен или не считан");
            Console.ReadLine();
            return;
        }

        IntPtr processHandle = OpenProcess(PROCESS_ALL_ACCESS, false, processID);
        if (processHandle == IntPtr.Zero)
        {
            Console.WriteLine("Не открыт хендл процесса");
            Console.ReadLine();
            return;
        }
        IntPtr BaseAddress = GetProcessBaseAddressByName("ac_client.exe");



        while (true)
        {
            double Pitch = 0;
            double Yaw = 0;
            double AimPitch = 0;
            double AimYaw = 0;
            double D = 99999;

            int NumOfPlayers = ReadIntFromMemory(processHandle, BaseAddress + Offsets.NumOfPlayers);

            IntPtr PointerToPlayerMain = ReadIntFromMemory(processHandle, BaseAddress + Offsets.MainPlayer);
            Player MainPlayer = new(0,processHandle,BaseAddress);

            Console.WriteLine($"U: ({MainPlayer.Xcoord:F4} ; {MainPlayer.Ycoord:F4} ; {MainPlayer.Zcoord:F4}), Camera: ({MainPlayer.Xaxis:F4} ; {MainPlayer.Yaxis:F4} , IsAlive: {!MainPlayer.isDead})");

            for (int i = 1; i < NumOfPlayers; i++)
            {
                AimPitch = 0;
                AimYaw = 0;

                Player EnemyPlayer = new(i, processHandle, BaseAddress);
                double newD = Math.Sqrt(Math.Pow(EnemyPlayer.Xcoord - MainPlayer.Xcoord, 2) + Math.Pow(EnemyPlayer.Ycoord - MainPlayer.Ycoord, 2) + Math.Pow(EnemyPlayer.Zcoord - MainPlayer.Zcoord, 2));

                if (newD < D && !EnemyPlayer.isDead)
                {

                    D = newD;

                    Pitch = 180 / Math.PI * Math.Acos(
                        (MainPlayer.Xcoord - EnemyPlayer.Xcoord) /
                        Math.Sqrt(
                            Math.Pow(MainPlayer.Xcoord - EnemyPlayer.Xcoord, 2) + Math.Pow(MainPlayer.Ycoord - EnemyPlayer.Ycoord, 2)
                            )
                        );
                    Yaw = 180 / Math.PI * Math.Acos(
                        (MainPlayer.Zcoord - EnemyPlayer.Zcoord) /
                            Math.Sqrt(
                                Math.Pow(EnemyPlayer.Xcoord - MainPlayer.Xcoord, 2) +
                                Math.Pow(EnemyPlayer.Ycoord - MainPlayer.Ycoord, 2) +
                                Math.Pow(EnemyPlayer.Zcoord - MainPlayer.Zcoord, 2)
                                )
                            );
                    if (MainPlayer.Xcoord >= EnemyPlayer.Xcoord && MainPlayer.Ycoord >= EnemyPlayer.Ycoord)
                    {
                        Pitch = 270 + Pitch;
                    }
                    else if (MainPlayer.Xcoord >= EnemyPlayer.Xcoord && MainPlayer.Ycoord < EnemyPlayer.Ycoord)
                    {
                        Pitch = 270 - Pitch;
                    }
                    else if (MainPlayer.Xcoord < EnemyPlayer.Xcoord && MainPlayer.Ycoord >= EnemyPlayer.Ycoord)
                    {
                        Pitch = Pitch - 90;
                    }
                    else if (MainPlayer.Xcoord < EnemyPlayer.Xcoord && MainPlayer.Ycoord < EnemyPlayer.Ycoord)
                    {
                        Pitch = 270 - Pitch;
                    }

                    Yaw -= 90;

                }

                    AimPitch = Pitch;
                    AimYaw = Yaw;

                    Console.Write($"{EnemyPlayer.Nickname,-16}: ");
                if (!EnemyPlayer.isDead)
                {
                    Console.WriteLine($"({EnemyPlayer.Xcoord:F4} ; {EnemyPlayer.Ycoord:F4} ; {EnemyPlayer.Zcoord:F4}), Pitch = {Pitch}, Yaw = {Yaw}");
                }
                else { Console.WriteLine("dead"); };

                Console.WriteLine($"AimPitch = {AimPitch}, AimYaw = {AimYaw}");
                           
            }
            if (IsKeyPressed(0x43))
            {
                WriteFloatToMemory(processHandle, PointerToPlayerMain + Offsets.Xaxis, (float)AimPitch);
                WriteFloatToMemory(processHandle, PointerToPlayerMain + Offsets.Yaxis, (float)AimYaw);
            }


            Thread.Sleep(5);
            Console.Clear();
        }
    }
}
