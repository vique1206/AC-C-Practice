
using static ACProg.ProcessMemory;

namespace ACProg
{
    internal class Player
    {
        IntPtr PointerToPlayer;
        public int id; // если 0 то mainplayer
        public string Nickname = "";
        public float Xcoord;
        public float Ycoord;
        public float Zcoord;
        public float Xaxis;
        public float Yaxis;

        public int Health;
        public int Armor;

        public bool isDead; // need to read 2-nd byte in this 8byte block !!!!!!

        public Player(int id, IntPtr processHandle, IntPtr BaseAddress)
        {
            this.id = id;
            if (id == 0)
            {
                this.PointerToPlayer = ReadIntFromMemory(processHandle, BaseAddress + Offsets.MainPlayer);
            }
            else
            {
                IntPtr Enemies = ReadIntFromMemory(processHandle, BaseAddress + Offsets.EnemyList);
                this.PointerToPlayer = ReadIntFromMemory(processHandle, Enemies + id * 0x4);
            }

            this.Nickname = ReadStringFromMemory(processHandle, PointerToPlayer + Offsets.Nickname).TrimEnd('\0');
            this.Xcoord = ReadFloatFromMemory(processHandle, PointerToPlayer + Offsets.Xcoord);
            this.Ycoord = ReadFloatFromMemory(processHandle, PointerToPlayer + Offsets.Ycoord);
            this.Zcoord = ReadFloatFromMemory(processHandle, PointerToPlayer + Offsets.Zcoord);
            this.Xaxis = ReadFloatFromMemory(processHandle, PointerToPlayer + Offsets.Xaxis);
            this.Yaxis = ReadFloatFromMemory(processHandle, PointerToPlayer + Offsets.Yaxis);
            this.Health = ReadIntFromMemory(processHandle, PointerToPlayer + Offsets.Health);
            this.isDead = ReadBoolFromMemory(processHandle, PointerToPlayer + Offsets.isDead, 2);
            
        }
    }
    
}
