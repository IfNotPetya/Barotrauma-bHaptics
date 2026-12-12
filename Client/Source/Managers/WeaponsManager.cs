using Barotrauma;

namespace BarotraumabHaptics.Source.Managers
{
    public static class WeaponsManager
    {
        public enum MeleeWeaponType
        {
            Unknown = 0,
            None = 1,

            Slash,
            Punch,
            Medical
        }

        public enum RangedWeaponType
        {
            Unknown = 0,
            None = 1,

            Pistol,
            Rifle,
            Shotgun,
            Heavy,
            Special,
            Disabled
        }

        public static string? GetWeaponHand(bool leftHand, bool rightHand)
        {
            switch(leftHand, rightHand)
            {
                case (true, true):
                    return "both_right";
                case (true, false):
                    return "left";
                case (false, true):
                    return "right";
                default:
                    return null;
            }
        }

        public static RangedWeaponType GetRangedWeaponType(Item weapon)
        {
            switch(weapon.Prefab.Identifier.Value)
            {
                // Pistols
                case "revolver":
                case "machinepistol":
                case "handcannon":
                case "alienpistol":
                    return RangedWeaponType.Pistol;

                // Rifles
                case "smg":
                case "rifle":
                case "assaultrifle":
                case "hmg":
                case "smgunique":
                    return RangedWeaponType.Rifle;
                
                // Shotguns
                case "shotgun":
                case "autoshotgun":
                case "shotgununique":
                    return RangedWeaponType.Shotgun;

                // Heavy Weapons
                case "nucleargun":
                case "harpoongun":
                case "harpooncoilrifle":
                case "grenadelauncher":
                case "scrapcannon":
                    return RangedWeaponType.Heavy;

                // Low Recoil
                case "stungun":
                case "syringegun":
                case "advancedsyringegun":
                    return RangedWeaponType.Disabled;

                // Special
                case "arcemitter":
                    return RangedWeaponType.Special;

                // Excluded
                case "huskcaller":
                case "bikehorn":
                case "harmonica":
                case "guitar":
                case "accordion":
                case "cymbals":
                case "clownexosuit":
                case "guardianempcannon":
                case "guardianhookcannon":
                    return RangedWeaponType.None;

                default:
                    return RangedWeaponType.Unknown;
            }
        }

        public static MeleeWeaponType GetMeleeWeaponType(Item weapon)
        {
            switch (weapon.Prefab.Identifier.Value)
            {
                // Knives
                case "divingknife":
                case "divingknifeunique":
                case "divingknifehardened":
                case "divingknifedementonite":
                case "divingknife_murdermystery":

                // Screwdrivers
                case "screwdriver":
                case "screwdriverhardened":
                case "screwdriverdementonite":
                case "screwdriver_murdermystery":

                // Crowbars
                case "crowbar":
                case "crowbarhardened":
                case "crowbardementonite":

                // Wrenches
                case "wrench":
                case "heavywrench":
                case "wrenchdementonite":
                case "wrench_murdermystery":

                // Other Melee Weapons
                case "stunbaton":
                case "boardingaxe":
                case "ceremonialsword":
                case "bonesaw":
                case "toyhammer":
                case "spinelingspikeloot":
                case "huskstinger":
                    return MeleeWeaponType.Slash;

                // Medical Items
                case "liquidoxygenite":
                case "sufforinantidote":
                case "adrenaline":
                case "antibiotics":
                case "deliriumineantidote":
                case "deliriumine":
                case "radiotoxin":
                case "bloodsamplevial":
                case "europabrew":
                case "meth":
                case "huskeggs":
                case "cyanide":
                case "antinarc":
                case "chloralhydrate":
                case "pressurestabilizer":
                case "antirad":
                case "sulphuricacidsyringe":
                case "antidama1":
                case "antidama2":
                case "huskeggs_huskroulette_infect":
                case "huskeggs_huskroulette_harmless":
                case "morbusine":
                case "combatstimulantsyringe":
                case "calyxanide":
                case "paralyzant":
                case "antiparalysis":
                case "opium":
                case "raptorbaneextract":
                case "pomegranadeextract":
                case "steroids":
                case "stabilozine":
                case "sufforin":
                case "cyanideantidote":
                case "endocrinebooster":
                case "deusizine":
                case "antibleeding1":
                case "antibleeding2":
                case "antibleeding3":
                case "hyperzine":
                case "morbusineantidote":
                    return MeleeWeaponType.Medical;

                // Non-Combat items
                case "toolbox":
                case "coalitioncommendation":
                case "coalitionmedal":
                case "skillbookhandyseaman":
                    return MeleeWeaponType.None;

                default:
                    return MeleeWeaponType.Unknown;
            }
        }
    }
}
