using System;

namespace LlamAcademy.LlamaScape.Items
{
    [Flags]
    public enum BodyPart
    {
        None = 0,
        Hair = 1 << 0,
        Head = 1 << 1,
        Face = 1 << 2,
        Ears = 1 << 3,
        Chest = 1 << 4,
        Cleavage = 1 << 5,
        Midriff = 1 << 6,
        Pelvis = 1 << 7,
        LeftUpperArm = 1 << 8,
        RightUpperArm = 1 << 9,
        LeftForearm = 1 << 10,
        RightForearm = 1 << 11,
        LeftHand = 1 << 12,
        RightHand = 1 << 13,
        LeftThigh = 1 << 14,
        RightThigh = 1 << 15,
        LeftShin = 1 << 16,
        RightShin = 1 << 17,
        LeftFoot = 1 << 18,
        RightFoot = 1 << 19
    }
}
