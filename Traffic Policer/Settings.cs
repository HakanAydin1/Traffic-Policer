using System;
using System.Windows.Forms;
using Rage;

namespace Traffic_Policer
{
    internal static class Settings
    {
        internal static int DrunkDriverChance { get; set; }
        internal static int MobilePhoneChance { get; set; }
        internal static int SpeederChance { get; set; }
        internal static int DrugDriverChance { get; set; }
        internal static int NoLightAtDarkChance { get; set; }
        internal static int NoBrakeLightsChance { get; set; }
        internal static int BrokenDownVehicleChance { get; set; }
        internal static int BurnoutWhenStationaryChance { get; set; }
        internal static int RevEngineWhenStationaryChance { get; set; }
        internal static int NumberOfAmbientEventsBeforeTimer { get; set; }
        internal static int MotorcyclistWithoutHelmetChance { get; set; }
        internal static int UnroadworthyVehicleChance { get; set; }
        internal static int StreetRaceChance { get; set; }
        internal static int StolenVehicleChance { get; set; }
        internal static bool BlipStatus { get; set; }
        internal static bool ShowAmbientEventDescriptionMessage { get; set; }
        internal static Keys ParkingTicketKey { get; set; }
        internal static Keys TrafficStopFollowKey { get; set; }
        internal static Keys ParkModifierKey { get; set; }
        internal static Keys TrafficStopFollowModifierKey { get; set; }
        internal static Keys RoadManagementMenuKey { get; set; }
        internal static Keys DrugsTestKey { get; set; }
        internal static Keys DrugsTestModifierKey { get; set; }
        internal static Keys TrafficStopMimicKey { get; set; }
        internal static Keys TrafficStopMimicModifierKey { get; set; }
        internal static Keys RoadManagementModifierKey { get; set; }
        internal static Keys RepairVehicleKey { get; set; }
        internal static Keys PlaceSignShortcutKey { get; set; }
        internal static Keys PlaceSignShortcutModifierKey { get; set; }
        internal static Keys RemoveAllSignsKey { get; set; }
        internal static Keys RemoveAllSignsModifierKey { get; set; }
        internal static Keys ToggleSpeedCheckerKey { get; set; }
        internal static Keys ToggleSpeedCheckerModifierKey { get; set; }
        internal static string SpeedUnit { get; set; }
        internal static string SpeedgunWeapon { get; set; }
        internal static Keys PositionUpKey { get; set; }
        internal static Keys PositionRightKey { get; set; }
        internal static Keys PositionResetKey { get; set; }
        internal static Keys PositionLeftKey { get; set; }
        internal static Keys PositionForwardKey { get; set; }
        internal static Keys PositionDownKey { get; set; }
        internal static Keys PositionBackwardKey { get; set; }
        internal static Keys SecondaryDisableKey { get; set; }
        internal static Keys MaxSpeedUpKey { get; set; }
        internal static Keys MaxSpeedDownKey { get; set; }
        internal static int FlagChance { get; set; }
        internal static int SpeedToColourAt { get; set; }
        internal static bool PlayFlagBlip { get; set; }
        internal static Keys StartStopAverageSpeedCheckKey { get; set; }
        internal static Keys ResetAverageSpeedCheckKey { get; set; }
        internal static bool DUIEnabled { get; set; }
        internal static int DUIFrequency { get; set; }
        internal static float VehicleDoorLockDistance { get; set; }
        internal static float VehicleDoorUnlockDistance { get; set; }
        internal static bool AutoVehicleDoorLock { get; set; }
        internal static bool OtherUnitRespondingAudio { get; set; }
        internal static Keys CustomPulloverLocationKey { get; set; }
        internal static Keys CustomPulloverLocationModifierKey { get; set; }
        internal static Keys MarkMapKey { get; set; }
        internal static Keys CourtKey { get; set; }
        internal static bool DispatchCautionMessages { get; set; }
        internal static bool AutomaticDetailsChecksEnabledBaseSetting { get; set; }
        internal static bool OwnerWantedCalloutEnabled { get; set; }
        internal static int OwnerWantedFrequency { get; set; }
        internal static bool DrugsRunnersEnabled { get; set; }
        internal static int DrugsRunnersFrequency { get; set; }
        internal static Keys BreathalyzerKey { get; set; }
        internal static Keys BreathalyzerModifierKey { get; set; }
        internal static float AlcoholLimit { get; set; }
        internal static string AlcoholLimitUnit { get; set; }
        internal static int FailToProvideChance { get; set; }
        internal static int NextEventTimer { get; set; }
        internal static string DivisionUnitBeat { get; set; }
        internal static string DivisionUnitBeatAudioString { get; set; }

        private static readonly KeysConverter Kc = new KeysConverter();

        internal static void Load()
        {
            try
            {
                var ini = InitialiseFile();
                DrunkDriverChance = ini.ReadInt32("Ambient Event Chances", "DrunkDriver", 180) + 1;
                MobilePhoneChance = ini.ReadInt32("Ambient Event Chances", "MobilePhone", 100) + 1;
                SpeederChance = ini.ReadInt32("Ambient Event Chances", "Speeder", 90) + 1;
                DrugDriverChance = ini.ReadInt32("Ambient Event Chances", "DrugDriver", 140) + 1;
                NoLightAtDarkChance = ini.ReadInt32("Ambient Event Chances", "NoLightsAtDark", 110) + 1;
                NoBrakeLightsChance = ini.ReadInt32("Ambient Event Chances", "NoBrakeLights", 150) + 1;
                BrokenDownVehicleChance = ini.ReadInt32("Ambient Event Chances", "BrokenDownVehicle", 220) + 1;
                BurnoutWhenStationaryChance = ini.ReadInt32("Ambient Event Chances", "BurnoutWhenStationary", 190) + 1;
                RevEngineWhenStationaryChance = ini.ReadInt32("Ambient Event Chances", "RevEngineWhenStationary", 190) + 1;
                NumberOfAmbientEventsBeforeTimer = ini.ReadInt32("Ambient Event Chances", "NumberOfAmbientEventsBeforeTimer", 1);
                if (NumberOfAmbientEventsBeforeTimer < 1) NumberOfAmbientEventsBeforeTimer = 1;
                MotorcyclistWithoutHelmetChance = ini.ReadInt32("Ambient Event Chances", "MotorcyclistWithoutHelmet", 170) + 1;
                UnroadworthyVehicleChance = ini.ReadInt32("Ambient Event Chances", "UnroadworthyVehicle", 150) + 1;
                StreetRaceChance = ini.ReadInt32("Ambient Event Chances", "StreetRace", 200) + 1;
                StolenVehicleChance = ini.ReadInt32("Ambient Event Chances", "StolenVehicle", 190) + 1;
                BlipStatus = ini.ReadBoolean("General", "CreateBlipsForAmbientEvents", true);
                ShowAmbientEventDescriptionMessage = ini.ReadBoolean("General", "ShowAmbientEventDescriptionMessage", false);
                ParkingTicketKey = (Keys)Kc.ConvertFromString(ini.ReadString("Keybindings", "ParkingTicketKey", "E"));
                TrafficStopFollowKey = (Keys)Kc.ConvertFromString(ini.ReadString("Keybindings", "TrafficStopFollowKey", "T"));
                ParkModifierKey = (Keys)Kc.ConvertFromString(ini.ReadString("Keybindings", "ParkModifierKey", "LControlKey"));
                TrafficStopFollowModifierKey = (Keys)Kc.ConvertFromString(ini.ReadString("Keybindings", "TrafficStopFollowModifierKey", "LControlKey"));
                RoadManagementMenuKey = (Keys)Kc.ConvertFromString(ini.ReadString("Keybindings", "RoadManagementMenuKey", "F6"));
                DrugsTestKey = (Keys)Kc.ConvertFromString(ini.ReadString("Keybindings", "DrugalyzerKey", "O"));
                DrugsTestModifierKey = (Keys)Kc.ConvertFromString(ini.ReadString("Keybindings", "DrugalyzerModifierKey", "LControlKey"));
                TrafficStopMimicKey = (Keys)Kc.ConvertFromString(ini.ReadString("Keybindings", "TrafficStopMimicKey", "R"));
                TrafficStopMimicModifierKey = (Keys)Kc.ConvertFromString(ini.ReadString("Keybindings", "TrafficStopMimicModifierKey", "LControlKey"));
                RoadManagementModifierKey = (Keys)Kc.ConvertFromString(ini.ReadString("Keybindings", "RoadManagementMenuModifierKey", "None"));
                RepairVehicleKey = (Keys)Kc.ConvertFromString(ini.ReadString("Keybindings", "RepairBrokenDownVehicleKey", "T"));
                PlaceSignShortcutKey = (Keys)Kc.ConvertFromString(ini.ReadString("Keybindings", "PlaceSignShortcutKey", "J"));
                PlaceSignShortcutModifierKey = (Keys)Kc.ConvertFromString(ini.ReadString("Keybindings", "PlaceSignShortcutModifierKey", "LControlKey"));
                RemoveAllSignsKey = (Keys)Kc.ConvertFromString(ini.ReadString("Keybindings", "RemoveAllSignsKey", "J"));
                RemoveAllSignsModifierKey = (Keys)Kc.ConvertFromString(ini.ReadString("Keybindings", "RemoveAllSignsModifierKey", "None"));
                ToggleSpeedCheckerKey = (Keys)Kc.ConvertFromString(ini.ReadString("Speed Checker Settings", "ToggleSpeedCheckerKey", "I"));
                ToggleSpeedCheckerModifierKey = (Keys)Kc.ConvertFromString(ini.ReadString("Speed Checker Settings", "ToggleSpeedCheckerModifierKey", "LControlKey"));
                SpeedUnit = ini.ReadString("Speed Checker Settings", "SpeedUnit", "MPH");
                if (SpeedUnit != "MPH" && SpeedUnit != "KMH") SpeedUnit = "MPH";
                SpeedgunWeapon = ini.ReadString("Speed Checker Settings", "SpeedgunWeaponAsset", "WEAPON_MARKSMANPISTOL");
                PositionUpKey = (Keys)Kc.ConvertFromString(ini.ReadString("Speed Checker Settings", "PositionUpKey", "NumPad9"));
                PositionRightKey = (Keys)Kc.ConvertFromString(ini.ReadString("Speed Checker Settings", "PositionRightKey", "NumPad6"));
                PositionResetKey = (Keys)Kc.ConvertFromString(ini.ReadString("Speed Checker Settings", "PositionResetKey", "NumPad5"));
                PositionLeftKey = (Keys)Kc.ConvertFromString(ini.ReadString("Speed Checker Settings", "PositionLeftKey", "NumPad4"));
                PositionForwardKey = (Keys)Kc.ConvertFromString(ini.ReadString("Speed Checker Settings", "PositionForwardKey", "NumPad8"));
                PositionDownKey = (Keys)Kc.ConvertFromString(ini.ReadString("Speed Checker Settings", "PositionDownKey", "NumPad3"));
                PositionBackwardKey = (Keys)Kc.ConvertFromString(ini.ReadString("Speed Checker Settings", "PositionBackwardKey", "NumPad2"));
                SecondaryDisableKey = (Keys)Kc.ConvertFromString(ini.ReadString("Speed Checker Settings", "SecondaryDisableKey", "Back"));
                MaxSpeedUpKey = (Keys)Kc.ConvertFromString(ini.ReadString("Speed Checker Settings", "MaxSpeedUpKey", "PageUp"));
                MaxSpeedDownKey = (Keys)Kc.ConvertFromString(ini.ReadString("Speed Checker Settings", "MaxSpeedDownKey", "PageDown"));
                FlagChance = ini.ReadInt32("Speed Checker Settings", "BringUpFlagChance", 50);
                if (FlagChance < 1) FlagChance = 1;
                else if (FlagChance > 100) FlagChance = 100;
                SpeedToColourAt = ini.ReadInt32("Speed Checker Settings", "SpeedToColourAt", 20);
                PlayFlagBlip = ini.ReadBoolean("Speed Checker Settings", "PlayFlagBlip", true);
                StartStopAverageSpeedCheckKey = (Keys)Kc.ConvertFromString(ini.ReadString("Speed Checker Settings", "StartStopAverageSpeedCheckKey", "PageUp"));
                ResetAverageSpeedCheckKey = (Keys)Kc.ConvertFromString(ini.ReadString("Speed Checker Settings", "ResetAverageSpeedCheckKey", "PageDown"));
                DUIEnabled = ini.ReadBoolean("Callouts", "DriverUnderTheInfluenceEnabled", true);
                DUIFrequency = ini.ReadInt32("Callouts", "DriverUnderTheInfluenceFrequency", 2);
                VehicleDoorLockDistance = ini.ReadSingle("Features", "VehicleDoorLockDistance", 5.2f);
                VehicleDoorUnlockDistance = ini.ReadSingle("Features", "VehicleDoorUnlockDistance", 3.5f);
                AutoVehicleDoorLock = ini.ReadBoolean("Features", "AutoVehicleDoorLock", true);
                OtherUnitRespondingAudio = ini.ReadBoolean("Features", "OtherUnitRespondingAudio", true);
                CustomPulloverLocationKey = (Keys)Kc.ConvertFromString(ini.ReadString("Keybindings", "CustomPulloverLocationKey", "W"));
                CustomPulloverLocationModifierKey = (Keys)Kc.ConvertFromString(ini.ReadString("Keybindings", "CustomPulloverLocationModifierKey", "LControlKey"));
                MarkMapKey = (Keys)Kc.ConvertFromString(ini.ReadString("Keybindings", "MarkMapKey", "D9"));
                CourtKey = (Keys)Kc.ConvertFromString(ini.ReadString("Keybindings", "CourtKey", "D0"));
                DispatchCautionMessages = ini.ReadBoolean("Callouts", "DispatchCautionMessages", true);
                AutomaticDetailsChecksEnabledBaseSetting = ini.ReadBoolean("Features", "VehicleDetailsChecksEnabled", true);
                OwnerWantedCalloutEnabled = ini.ReadBoolean("Callouts", "OwnerWantedEnabled", true);
                OwnerWantedFrequency = ini.ReadInt32("Callouts", "OwnerWantedFrequency", 2);
                if (OwnerWantedFrequency < 1) OwnerWantedFrequency = 1;
                DrugsRunnersEnabled = ini.ReadBoolean("Callouts", "DrugsRunnersEnabled", true);
                DrugsRunnersFrequency = ini.ReadInt32("Callouts", "DrugsRunnersFrequency", 2);
                if (DrugsRunnersFrequency < 1) DrugsRunnersFrequency = 1;
                BreathalyzerKey = (Keys)Kc.ConvertFromString(ini.ReadString("Breathalyzer Settings", "BreathalyzerKey", "U"));
                BreathalyzerModifierKey = (Keys)Kc.ConvertFromString(ini.ReadString("Breathalyzer Settings", "BreathalyzerModifierKey", "LControlKey"));
                AlcoholLimit = ini.ReadSingle("Breathalyzer Settings", "AlcoholLimit", 35f);
                AlcoholLimitUnit = ini.ReadString("Breathalyzer Settings", "AlcoholLimitUnit", "mg");
                FailToProvideChance = ini.ReadInt32("Breathalyzer Settings", "FailToProvideChance", 7);
                NextEventTimer = ini.ReadInt32("Ambient Event Chances", "NextEventTimer", 35);
                if (NextEventTimer < 5) NextEventTimer = 5;
                if (NextEventTimer > 200) NextEventTimer = 200;
                NextEventTimer *= 1000;
                DetermineUnitBeatStrings(ini);
            }
            catch (Exception e)
            {
                Game.LogTrivial(e.ToString());
                Game.LogTrivial("Loading default Traffic Policer INI file - Error detected in user's INI file.");
                Game.DisplayNotification("~r~~h~Error~s~ reading Traffic Policer ini file. Default values set; replace with default INI file!");
                //Albo1125.Common.CommonLibrary.ExtensionMethods.DisplayPopupTextBoxWithConfirmation("Traffic Policer INI file", "Error reading Traffic Policer INI file. To fix this, replace your current INI file with the original one from the download. Loading default values...", true);
                SetDefaultValues();
            }
        }

        private static void SetDefaultValues()
        {
            DrunkDriverChance = 190;
            MobilePhoneChance = 95;
            SpeederChance = 90;
            UnroadworthyVehicleChance = 200;
            MotorcyclistWithoutHelmetChance = 180;
            StreetRaceChance = 250;
            StolenVehicleChance = 190;
            DrugDriverChance = 140;
            NoLightAtDarkChance = 120;
            BlipStatus = true;
            ShowAmbientEventDescriptionMessage = false;
            ParkingTicketKey = Keys.E;
            TrafficStopFollowKey = Keys.T;
            RoadManagementMenuKey = Keys.F6;
            ParkModifierKey = Keys.LControlKey;
            DrugsTestKey = Keys.O;
            DrugsTestModifierKey = Keys.LControlKey;
            TrafficStopFollowModifierKey = Keys.LControlKey;
            MarkMapKey = Keys.D9;
            CourtKey = Keys.D0;
            RoadManagementModifierKey = Keys.None;
            NextEventTimer = 15000;
            DispatchCautionMessages = true;
            OwnerWantedCalloutEnabled = true;
            OwnerWantedFrequency = 3;
            TrafficStopMimicKey = Keys.R;
            TrafficStopMimicModifierKey = Keys.LControlKey;
        }

        private static void DetermineUnitBeatStrings(InitializationFile ini)
        {
            var division = "DIV_" + ini.ReadInt32("General", "Division", 1).ToString("D2");
            var unitType = ini.ReadString("General", "UnitType", "ADAM").ToUpper();
            var beat = "BEAT_" + ini.ReadInt32("General", "Beat", 12).ToString("D2");
            DivisionUnitBeatAudioString = division + " " + unitType + " " + beat;
            DivisionUnitBeat = string.IsNullOrWhiteSpace(ini.ReadString("General", "OfficerDisplayNameOverride", "")) ?
                $"{ini.ReadString("General", "Division", "1")}-{ini.ReadString("General", "UnitType", "ADAM")}-{ini.ReadString("General", "Beat", "12")}"
                : ini.ReadString("General", "OfficerDisplayNameOverride", "");
        }

        private static InitializationFile InitialiseFile()
        {
            var ini = new InitializationFile("Plugins/LSPDFR/Traffic Policer.ini");
            ini.Create();
            return ini;
        }
    }
}
