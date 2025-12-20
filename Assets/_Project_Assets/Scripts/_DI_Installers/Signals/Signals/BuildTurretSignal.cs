using Scripts.Utils;

namespace Scripts._DI_Installers.Signals.Signals
{
    public class BuildTurretSignal
    {
        public Const.Turret TurretType { get; private set; }

        public BuildTurretSignal(Const.Turret turretType)
        {
            TurretType = turretType;
        }
    }
}