using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFGame.Data
{
    public static class PFConstants
    {
        // Actions
        public static readonly Guid s_StrikeGuid = new Guid("7e20f559-05ea-4a43-b4c2-6b99e42a1bad");
        public static readonly Guid s_StrideGuid = new Guid("a3047d1e-45b9-4e41-9b0a-cc7789ae18a9");
        // Navigation
        public static readonly float s_GridNodeSize = 1.333f;

        // Combat
        public static PFModifier s_OffGuardModifier = new PFModifier
        {
            ModifierAmount = -2,
            ModifierType = ModifierType.Circumstance,
            ValidityFlags = ModifierValidityFlags.AC
        };

        public static Guid s_OffGuardGuid = new Guid("da54b51d-51e5-461a-a57e-88bc5f8dcc4d");
        public static readonly Guid s_DyingStatusGuid = new Guid("a3b8c41c-f745-44d9-9578-6b22ce3b4885");
        public static readonly Guid s_WoundedStatusGuid = new Guid("5f4e1f3e-1c4e-4f3e-9f2a-3b6d5f7e8c9d");
        public static readonly Guid s_UnconsciousStatusGuid = new Guid("a668c7fd-e659-4582-9630-c3e9cf116598");
    }
}
