using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Nefarius.ViGEm.Client.Targets.Xbox360;
using System;
using System.Collections.Generic;
using System.Text;

namespace Desktop.Helpers
{
    public class Xbox360SliderToIntConverter : ValueConverter<Xbox360Slider, int>
    {
        public Xbox360SliderToIntConverter()
            : base(button => button.Id, id => FromId(id)) { }

        private static Xbox360Slider FromId(int id) => id switch
        {
            0 => Xbox360Slider.LeftTrigger,
            1 => Xbox360Slider.RightTrigger,
            _ => throw new InvalidOperationException()
        };
    }
}
