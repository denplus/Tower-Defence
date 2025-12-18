using Scripts.Utils;

namespace Scripts.Services.GameUnitsTypes
{
    public abstract class BaseTurret
    {
        public abstract Const.TurretTypes TurretTypes { get; }
    }

    public class SimpleTurret : BaseTurret
    {
        public override Const.TurretTypes TurretTypes => Const.TurretTypes.Simple;
    }

    public class SlowDownTurret : BaseTurret
    {
        public override Const.TurretTypes TurretTypes => Const.TurretTypes.SlowDown;
    }
}