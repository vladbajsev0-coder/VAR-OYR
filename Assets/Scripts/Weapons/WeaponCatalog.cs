using System;
using System.Collections.Generic;

namespace VarOyr
{
    public enum WeaponCategory { Pistol, Rifle, SMG, Sniper, Knife, Grenade }

    [Serializable]
    public sealed class WeaponDefinition
    {
        public string Id;
        public string DisplayName;
        public WeaponCategory Category;
        public int MagazineSize;
        public float Damage;
        public float FireRate;
    }

    public static class WeaponCatalog
    {
        public static readonly IReadOnlyList<WeaponDefinition> All = new List<WeaponDefinition>
        {
            new WeaponDefinition { Id="berettas", DisplayName="Berettas", Category=WeaponCategory.Pistol, MagazineSize=30, Damage=18, FireRate=0.12f },
            new WeaponDefinition { Id="desert-eagle", DisplayName="Desert Eagle", Category=WeaponCategory.Pistol, MagazineSize=7, Damage=55, FireRate=0.35f },
            new WeaponDefinition { Id="five-seven", DisplayName="Five-Seven", Category=WeaponCategory.Pistol, MagazineSize=20, Damage=22, FireRate=0.16f },
            new WeaponDefinition { Id="g22", DisplayName="G22", Category=WeaponCategory.Pistol, MagazineSize=20, Damage=20, FireRate=0.15f },
            new WeaponDefinition { Id="p350", DisplayName="P350", Category=WeaponCategory.Pistol, MagazineSize=13, Damage=28, FireRate=0.22f },
            new WeaponDefinition { Id="tec-9", DisplayName="TEC-9", Category=WeaponCategory.Pistol, MagazineSize=18, Damage=19, FireRate=0.11f },
            new WeaponDefinition { Id="usp", DisplayName="USP", Category=WeaponCategory.Pistol, MagazineSize=12, Damage=24, FireRate=0.2f },
            new WeaponDefinition { Id="akr", DisplayName="AKR", Category=WeaponCategory.Rifle, MagazineSize=30, Damage=28, FireRate=0.1f },
            new WeaponDefinition { Id="akr12", DisplayName="AKR12", Category=WeaponCategory.Rifle, MagazineSize=30, Damage=26, FireRate=0.1f },
            new WeaponDefinition { Id="famas", DisplayName="FAMAS", Category=WeaponCategory.Rifle, MagazineSize=25, Damage=24, FireRate=0.09f },
            new WeaponDefinition { Id="fn-fal", DisplayName="FN FAL", Category=WeaponCategory.Rifle, MagazineSize=20, Damage=38, FireRate=0.18f },
            new WeaponDefinition { Id="m4", DisplayName="M4", Category=WeaponCategory.Rifle, MagazineSize=30, Damage=25, FireRate=0.095f },
            new WeaponDefinition { Id="m4a1", DisplayName="M4A1", Category=WeaponCategory.Rifle, MagazineSize=30, Damage=24, FireRate=0.09f },
            new WeaponDefinition { Id="m16", DisplayName="M16", Category=WeaponCategory.Rifle, MagazineSize=30, Damage=29, FireRate=0.12f },
            new WeaponDefinition { Id="val", DisplayName="VAL", Category=WeaponCategory.Rifle, MagazineSize=20, Damage=27, FireRate=0.085f },
            new WeaponDefinition { Id="akimbo-uzi", DisplayName="Akimbo Uzi", Category=WeaponCategory.SMG, MagazineSize=64, Damage=15, FireRate=0.07f },
            new WeaponDefinition { Id="mac10", DisplayName="MAC10", Category=WeaponCategory.SMG, MagazineSize=30, Damage=17, FireRate=0.065f },
            new WeaponDefinition { Id="mp5", DisplayName="MP5", Category=WeaponCategory.SMG, MagazineSize=30, Damage=18, FireRate=0.075f },
            new WeaponDefinition { Id="mp7", DisplayName="MP7", Category=WeaponCategory.SMG, MagazineSize=30, Damage=17, FireRate=0.07f },
            new WeaponDefinition { Id="p90", DisplayName="P90", Category=WeaponCategory.SMG, MagazineSize=50, Damage=16, FireRate=0.065f },
            new WeaponDefinition { Id="ump45", DisplayName="UMP45", Category=WeaponCategory.SMG, MagazineSize=25, Damage=22, FireRate=0.1f },
            new WeaponDefinition { Id="awm", DisplayName="AWM", Category=WeaponCategory.Sniper, MagazineSize=5, Damage=100, FireRate=1.1f },
            new WeaponDefinition { Id="m40", DisplayName="M40", Category=WeaponCategory.Sniper, MagazineSize=7, Damage=85, FireRate=0.9f },
            new WeaponDefinition { Id="m110", DisplayName="M110", Category=WeaponCategory.Sniper, MagazineSize=10, Damage=65, FireRate=0.35f },
            new WeaponDefinition { Id="mallard", DisplayName="Mallard", Category=WeaponCategory.Sniper, MagazineSize=5, Damage=90, FireRate=1.0f },
            new WeaponDefinition { Id="butterfly", DisplayName="Butterfly", Category=WeaponCategory.Knife, MagazineSize=0, Damage=50, FireRate=0.7f },
            new WeaponDefinition { Id="dual-daggers", DisplayName="Dual Daggers", Category=WeaponCategory.Knife, MagazineSize=0, Damage=48, FireRate=0.55f },
            new WeaponDefinition { Id="fang", DisplayName="Fang", Category=WeaponCategory.Knife, MagazineSize=0, Damage=52, FireRate=0.65f },
            new WeaponDefinition { Id="flip", DisplayName="Flip", Category=WeaponCategory.Knife, MagazineSize=0, Damage=50, FireRate=0.65f },
            new WeaponDefinition { Id="jkommando", DisplayName="jKommando", Category=WeaponCategory.Knife, MagazineSize=0, Damage=50, FireRate=0.65f },
            new WeaponDefinition { Id="ka-bar", DisplayName="Ka-Bar", Category=WeaponCategory.Knife, MagazineSize=0, Damage=50, FireRate=0.65f },
            new WeaponDefinition { Id="karambit", DisplayName="Karambit", Category=WeaponCategory.Knife, MagazineSize=0, Damage=52, FireRate=0.6f },
            new WeaponDefinition { Id="kukri", DisplayName="Kukri", Category=WeaponCategory.Knife, MagazineSize=0, Damage=55, FireRate=0.75f },
            new WeaponDefinition { Id="kunai", DisplayName="Kunai", Category=WeaponCategory.Knife, MagazineSize=0, Damage=46, FireRate=0.5f },
            new WeaponDefinition { Id="m9-bayonet", DisplayName="M9 Bayonet", Category=WeaponCategory.Knife, MagazineSize=0, Damage=52, FireRate=0.65f },
            new WeaponDefinition { Id="mantis", DisplayName="Mantis", Category=WeaponCategory.Knife, MagazineSize=0, Damage=50, FireRate=0.65f },
            new WeaponDefinition { Id="scorpion", DisplayName="Scorpion", Category=WeaponCategory.Knife, MagazineSize=0, Damage=49, FireRate=0.6f },
            new WeaponDefinition { Id="stiletto", DisplayName="Stiletto", Category=WeaponCategory.Knife, MagazineSize=0, Damage=50, FireRate=0.6f },
            new WeaponDefinition { Id="sting", DisplayName="Sting", Category=WeaponCategory.Knife, MagazineSize=0, Damage=48, FireRate=0.6f },
            new WeaponDefinition { Id="tanto", DisplayName="Tanto", Category=WeaponCategory.Knife, MagazineSize=0, Damage=54, FireRate=0.7f }
        };
    }
}
