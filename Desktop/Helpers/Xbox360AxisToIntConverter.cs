using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Nefarius.ViGEm.Client.Targets.Xbox360;
using System;
using System.Collections.Generic;
using System.Text;

namespace Desktop.Helpers
{
    public class Xbox360AxisToIntConverter : ValueConverter<Xbox360Axis, int>
    {
        public Xbox360AxisToIntConverter()
            : base(axis => axis.Id, id => FromId(id)) { }

        private static Xbox360Axis FromId(int id) => id switch
        {
            0 => Xbox360Axis.LeftThumbX,
            1 => Xbox360Axis.LeftThumbY,
            2 => Xbox360Axis.RightThumbX,
            3 => Xbox360Axis.RightThumbY,
            _ => throw new InvalidOperationException()
        };
    }
}
