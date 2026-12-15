using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Nefarius.ViGEm.Client.Targets.Xbox360;
using System;
using System.Collections.Generic;
using System.Text;

namespace Desktop.Helpers
{
    public class Xbox360ButtonToIntConverter : ValueConverter<Xbox360Button, int>
    {
        public Xbox360ButtonToIntConverter()
            : base(button => button.Id, id => FromId(id)) { }

        private static Xbox360Button FromId(int id) => id switch
        {
            0 => Xbox360Button.Up,
            1 => Xbox360Button.Down,
            2 => Xbox360Button.Left,
            3 => Xbox360Button.Right,
            4 => Xbox360Button.Start,
            5 => Xbox360Button.Back,
            6 => Xbox360Button.LeftThumb,
            7 => Xbox360Button.RightThumb,
            8 => Xbox360Button.LeftShoulder,
            9 => Xbox360Button.RightShoulder,
            10 => Xbox360Button.Guide,
            11 => Xbox360Button.A,
            12 => Xbox360Button.B,
            13 => Xbox360Button.X,
            14 => Xbox360Button.Y,
            _ => throw new InvalidOperationException()
        };
    }
}
