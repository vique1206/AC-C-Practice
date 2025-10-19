namespace ACProg
{
    public static class Offsets
    {
        public static readonly IntPtr MainPlayer = new IntPtr(0x17E360);
        public static readonly IntPtr EnemyList = new IntPtr(0x18AC04);
        public static readonly IntPtr NumOfPlayers = new IntPtr(0x18AC0C);
        public static readonly IntPtr Xcoord = new IntPtr(0x4);
        public static readonly IntPtr Ycoord = new IntPtr(0x8);
        public static readonly IntPtr Zcoord = new IntPtr(0xC);
        public static readonly IntPtr Xaxis = new IntPtr(0x34);
        public static readonly IntPtr Yaxis = new IntPtr(0x38);

        public static readonly IntPtr Health = new IntPtr(0xEC);
        public static readonly IntPtr Armor = new IntPtr(0xF0);

        public static readonly IntPtr Nickname = new IntPtr(0x205);

        public static readonly IntPtr isDead = new nint(0x74); // need to read 2-nd byte in this 8byte block !!!!!!
    }
}
