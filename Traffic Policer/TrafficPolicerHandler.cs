using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Rage;
using LSPD_First_Response.Mod.API;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Management;
using System.Net;
using System.Reflection;
using Rage.Native;

[assembly: Rage.Attributes.Plugin("Traffic Policer", Description = "INSTALL IN PLUGINS/LSPDFR. Enhances traffic policing in LSPDFR", Author = "Albo1125")]
namespace Traffic_Policer
{
    public class EntryPoint
    {
        public static void Main()
        {
            Game.DisplayNotification("You have installed Traffic Policer incorrectly and in the wrong folder: you must install it in Plugins/LSPDFR. It will then be automatically loaded when going on duty - you must NOT load it yourself via RAGEPluginHook. This is also explained in the Readme and Documentation. You will now be redirected to the installation tutorial.");
            GameFiber.Wait(5000);
            Process.Start("https://youtu.be/af434m72rIo");
            return;
        }
    }

    internal class TrafficPolicerHandler
    {


        public static List<GameFiber> AmbientEventGameFibersToAbort = new List<GameFiber>();

        public static List<Ped> PedsToChargeWithDrinkDriving = new List<Ped>();
        public static List<Ped> PedsToChargeWithDrugDriving = new List<Ped>();

        private static Random eventRnd = new Random();

        private static void eventCreator()
        {

            GameFiber.StartNew(delegate
            {
                while (true)
                {
                    GameFiber.Wait(100);                  

                    driversConsidered.RemoveAll(x => !x.Exists());
                    if (!Functions.IsCalloutRunning() && !Functions.IsPlayerPerformingPullover() && Functions.GetActivePursuit() == null && !Ambientevents.BrokenDownVehicle.BrokenDownVehicleRunning 
                    && NextEventStopwatch.ElapsedMilliseconds >= Settings.NextEventTimer)
                    {
                        Vehicle[] vehs = Game.LocalPlayer.Character.GetNearbyVehicles(15);
                        foreach (Vehicle car in vehs)
                        {
                            if (!car.Exists()) { break; }

                            if (Ambientevents.BrokenDownVehicle.BrokenDownVehicleRunning) { break; }
                            if (NextEventStopwatch.ElapsedMilliseconds < Settings.NextEventTimer) { break; }


                            if (car.HasDriver && car.Driver.Exists() && !car.IsPoliceVehicle && !car.HasSiren)
                            {
                                Ped driver = car.Driver;
                                if (driver == Game.LocalPlayer.Character)
                                {
                                    driversConsidered.Add(driver);
                                }

                                if (!driversConsidered.Contains(driver))
                                {
                                    if (eventRnd.Next(Settings.MobilePhoneChance) == 1)
                                    {
                                        Game.LogTrivial("Creating phone event");
                                        new Ambientevents.MobilePhone(driver, Settings.BlipStatus, Settings.ShowAmbientEventDescriptionMessage);
                                        SetNextEventStopwatch();
                                    }
                                    else if (car.Speed >= 11f && eventRnd.Next(Settings.SpeederChance) == 1)
                                    {

                                        Game.LogTrivial("Creating Speeder Event");
                                        new Ambientevents.Speeder(driver, Settings.BlipStatus, Settings.ShowAmbientEventDescriptionMessage);
                                        SetNextEventStopwatch();

                                    }

                                    else if ((World.TimeOfDay.Hours <= 7 || World.TimeOfDay.Hours >= 20) && eventRnd.Next(Settings.NoLightAtDarkChance) == 1)
                                    {
                                        Game.LogTrivial("Creating No Lights at Dark event");
                                        new Ambientevents.NoLightsAtDark(driver, Settings.BlipStatus, Settings.ShowAmbientEventDescriptionMessage);
                                        SetNextEventStopwatch();

                                    }
                                    else if (eventRnd.Next(Settings.NoBrakeLightsChance) == 1)
                                    {
                                        Game.LogTrivial("Creating No Brake Lights event");
                                        new Ambientevents.NoBrakeLights(driver, Settings.BlipStatus, Settings.ShowAmbientEventDescriptionMessage);
                                        SetNextEventStopwatch();
                                    }
                                    else if (eventRnd.Next(Settings.BurnoutWhenStationaryChance) == 1)
                                    {
                                        Game.LogTrivial("Creating BurnoutWhenStationary event");
                                        new Ambientevents.BurnoutWhenStationary(driver, Settings.BlipStatus, Settings.ShowAmbientEventDescriptionMessage);
                                        SetNextEventStopwatch();
                                    }
                                    else if (eventRnd.Next(Settings.RevEngineWhenStationaryChance) == 1)
                                    {
                                        Game.LogTrivial("Creating RevEngineWhenStationary event");
                                        new Ambientevents.RevEngineWhenStationary(driver, Settings.BlipStatus, Settings.ShowAmbientEventDescriptionMessage);
                                        SetNextEventStopwatch();
                                    }
                                    else if (eventRnd.Next(Settings.DrunkDriverChance) == 1)
                                    {
                                        Game.LogTrivial("Creating drunk driver event");
                                        new Ambientevents.DrunkDriver(driver, Settings.BlipStatus, Settings.ShowAmbientEventDescriptionMessage);
                                        SetNextEventStopwatch();
                                    }
                                    else if (eventRnd.Next(Settings.DrugDriverChance) == 1)
                                    {
                                        Game.LogTrivial("Creating drug driver event");
                                        new Ambientevents.DrugDriver(driver, Settings.BlipStatus, Settings.ShowAmbientEventDescriptionMessage);
                                        SetNextEventStopwatch();
                                    }
                                    else if (eventRnd.Next(Settings.UnroadworthyVehicleChance) == 1)
                                    {
                                        Game.LogTrivial("Creating unroadworthy vehicle event");
                                        new Ambientevents.UnroadworthyVehicle(driver, Settings.BlipStatus, Settings.ShowAmbientEventDescriptionMessage);

                                        SetNextEventStopwatch();
                                    }
                                    else if (eventRnd.Next(Settings.MotorcyclistWithoutHelmetChance) == 1)
                                    {
                                        Game.LogTrivial("Creating motorcyclist event");
                                        new Ambientevents.MotorcyclistNoHelmet(Settings.BlipStatus, Settings.ShowAmbientEventDescriptionMessage);
                                        SetNextEventStopwatch();
                                    }
                                    else if (eventRnd.Next(Settings.BrokenDownVehicleChance) == 1)
                                    {
                                        Game.LogTrivial("Creating Broken Down Vehicle Event");
                                        new Ambientevents.BrokenDownVehicle(Settings.BlipStatus, Settings.ShowAmbientEventDescriptionMessage);
                                        SetNextEventStopwatch();
                                    }
                                    else if (eventRnd.Next(Settings.StolenVehicleChance) == 1)
                                    {
                                        Game.LogTrivial("Creating stolen vehicle event");
                                        new Ambientevents.StolenVehicle(Settings.BlipStatus, Settings.ShowAmbientEventDescriptionMessage);
                                        SetNextEventStopwatch();
                                    }
                                    else if (eventRnd.Next(Settings.StreetRaceChance) == 1)
                                    {
                                        Game.LogTrivial("Creating Street Race Event");
                                        new Ambientevents.StreetRace(Settings.BlipStatus, Settings.ShowAmbientEventDescriptionMessage);
                                        SetNextEventStopwatch();
                                    }

                                    driversConsidered.Add(driver);
                                }
                            }
                        }
                    }
                }

            });
        }

        private static void registerCallouts()
        {
            if (Settings.OwnerWantedCalloutEnabled)
            {
                Functions.RegisterCallout(typeof(Callouts.OwnerWanted));
                for (int i = 1; i < Settings.OwnerWantedFrequency; i++)
                {
                    Functions.RegisterCallout(typeof(Callouts.OwnerWanted));
                }
            }
            if (Settings.DrugsRunnersEnabled)
            {
                Functions.RegisterCallout(typeof(Callouts.DrugsRunners));
                for (int i = 1; i < Settings.DrugsRunnersFrequency; i++)
                {
                    Functions.RegisterCallout(typeof(Callouts.DrugsRunners));
                }
            }

            if (Settings.DUIEnabled)
            {
                Functions.RegisterCallout(typeof(Callouts.DriverUnderTheInfluence));
                for (int i = 1; i < Settings.DUIFrequency; i++)
                {
                    Functions.RegisterCallout(typeof(Callouts.DriverUnderTheInfluence));
                }
            }
        }
        public static List<Ped> driversConsidered { get; set; }
        public static List<Vehicle> vehiclesTicketedForParking { get; set; }
        public static Random rnd = new Random();
        public static bool isOwnerWantedCalloutRunning = false;
        public static bool driverChangedDueToKeys = false;
        public static bool isSomeoneRunningTheLight { get; set; }
        public static bool PerformingImpairmentTest = false;
        public static bool isSomeoneFollowing { get; set; }

        public static bool IsBritishPolicingScriptRunning = false;
        public static bool IsLSPDFRPlusRunning = false;
        
        /// <summary>
        /// The main loop of the plugin
        /// </summary>
        internal static void mainLoop()
        {
            Game.LogTrivial("Traffic Policer.Mainloop started");
            
            Game.LogTrivial("Loading Traffic Policer settings...");
            Settings.Load();

            // Set the settings for other classes
            TrafficStopAssist.VehicleDoorLockDistance = Settings.VehicleDoorLockDistance;
            TrafficStopAssist.VehicleDoorUnlockDistance = Settings.VehicleDoorUnlockDistance;
            Impairment_Tests.Breathalyzer.BreathalyzerKey = Settings.BreathalyzerKey;
            Impairment_Tests.Breathalyzer.BreathalyzerModifierKey = Settings.BreathalyzerModifierKey;
            Impairment_Tests.Breathalyzer.AlcoholLimit = Settings.AlcoholLimit;
            Impairment_Tests.Breathalyzer.AlcoholLimitUnit = Settings.AlcoholLimitUnit;
            Impairment_Tests.Breathalyzer.FailToProvideChance = Settings.FailToProvideChance;
            RoadSigns.placeSignShortcutKey = Settings.PlaceSignShortcutKey;
            RoadSigns.placeSignShortcutModifierKey = Settings.PlaceSignShortcutModifierKey;
            RoadSigns.removeAllSignsKey = Settings.RemoveAllSignsKey;
            RoadSigns.removeAllSignsModifierKey = Settings.RemoveAllSignsModifierKey;
            SpeedChecker.ToggleSpeedCheckerKey = Settings.ToggleSpeedCheckerKey;
            SpeedChecker.ToggleSpeedCheckerModifierKey = Settings.ToggleSpeedCheckerModifierKey;
            SpeedChecker.SpeedUnit = Settings.SpeedUnit;
            SpeedChecker.speedgunWeapon = Settings.SpeedgunWeapon;
            SpeedChecker.PositionUpKey = Settings.PositionUpKey;
            SpeedChecker.PositionRightKey = Settings.PositionRightKey;
            SpeedChecker.PositionResetKey = Settings.PositionResetKey;
            SpeedChecker.PositionLeftKey = Settings.PositionLeftKey;
            SpeedChecker.PositionForwardKey = Settings.PositionForwardKey;
            SpeedChecker.PositionDownKey = Settings.PositionDownKey;
            SpeedChecker.PositionBackwardKey = Settings.PositionBackwardKey;
            SpeedChecker.SecondaryDisableKey = Settings.SecondaryDisableKey;
            SpeedChecker.MaxSpeedUpKey = Settings.MaxSpeedUpKey;
            SpeedChecker.MaxSpeedDownKey = Settings.MaxSpeedDownKey;
            SpeedChecker.FlagChance = Settings.FlagChance;
            SpeedChecker.SpeedToColourAt = Settings.SpeedToColourAt;
            SpeedChecker.PlayFlagBlip = Settings.PlayFlagBlip;
            SpeedChecker.StartStopAverageSpeedCheckKey = Settings.StartStopAverageSpeedCheckKey;
            SpeedChecker.ResetAverageSpeedCheckKey = Settings.ResetAverageSpeedCheckKey;
            VehicleDetails.AutomaticDetailsChecksEnabledBaseSetting = Settings.AutomaticDetailsChecksEnabledBaseSetting;

            registerCallouts();

            isSomeoneFollowing = false;
            NextEventStopwatch.Start();
            driversConsidered = new List<Ped>();
            vehiclesTicketedForParking = new List<Vehicle>();
            isSomeoneRunningTheLight = false;
            eventCreator();


            RoadSigns.RoadSignsMainLogic();

            if (Settings.ToggleSpeedCheckerKey != Keys.None)
            {
                SpeedChecker.Main();
            }
            Game.LogTrivial("Traffic Policer by Albo1125 has been loaded successfully!");
            GameFiber.StartNew(delegate
            {
                GameFiber.Wait(12000);
                uint startnot = Game.DisplayNotification("~g~Traffic Officer ~b~" + Settings.DivisionUnitBeat + " ~s~reporting for duty!");
                GameFiber.Sleep(6000);
                Game.RemoveNotification(startnot);
                IsBritishPolicingScriptRunning = IsLSPDFRPluginRunning("British Policing Script", new Version("0.8.0.0"));
                IsLSPDFRPlusRunning = IsLSPDFRPluginRunning("LSPDFR+", new Version("1.4.0.0"));

                //Low priority loop
                while (true)
                {
                    GameFiber.Wait(1000);
                    if (IsBritishPolicingScriptRunning || IsLSPDFRPlusRunning)
                    {
                        foreach (Ped ped in PedsToChargeWithDrinkDriving.ToArray())
                        {
                            if (!ped.Exists()) { PedsToChargeWithDrinkDriving.Remove(ped); }
                            else if (Functions.IsPedArrested(ped) && PedsToChargeWithDrinkDriving.Contains(ped))
                            {
                                PedsToChargeWithDrinkDriving.Remove(ped);
                                if (IsBritishPolicingScriptRunning)
                                {
                                    API.BritishPolicingScriptFunctions.CreateNewCourtCase(ped, "drink driving", true, "Fined " + TrafficPolicerHandler.rnd.Next(150, 800).ToString() + " pounds and disqualified from driving for "
                                        + TrafficPolicerHandler.rnd.Next(12, 25).ToString() + " months");
                                }
                                else if (IsLSPDFRPlusRunning)
                                {
                                    API.LSPDFRPlusFunctions.CreateCourtCase(Functions.GetPersonaForPed(ped), "driving under the influence of alcohol", 100, API.LSPDFRPlusFunctions.DetermineFineSentence(390, 1000) +
                                        " License suspended for " + TrafficPolicerHandler.rnd.Next(1, 7) + " months.");
                                }

                            }
                        }
                        foreach (Ped ped in PedsToChargeWithDrugDriving.ToArray())
                        {
                            if (!ped.Exists()) { PedsToChargeWithDrugDriving.Remove(ped); }
                            else if (Functions.IsPedArrested(ped) && PedsToChargeWithDrugDriving.Contains(ped))
                            {
                                PedsToChargeWithDrugDriving.Remove(ped);
                                if (IsBritishPolicingScriptRunning)
                                {
                                    API.BritishPolicingScriptFunctions.CreateNewCourtCase(ped, "drug driving", true, "Fined " + TrafficPolicerHandler.rnd.Next(150, 800).ToString() + " pounds and disqualified from driving for "
                                        + TrafficPolicerHandler.rnd.Next(12, 25).ToString() + " months");
                                }
                                else if (IsLSPDFRPlusRunning)
                                {
                                    API.LSPDFRPlusFunctions.CreateCourtCase(Functions.GetPersonaForPed(ped), "driving under the influence of drugs", 100, API.LSPDFRPlusFunctions.DetermineFineSentence(390, 1000) +
                                        " License suspended for " + TrafficPolicerHandler.rnd.Next(1, 7) + " months.");
                                }

                            }
                        }

                        foreach (GameFiber fiber in AmbientEventGameFibersToAbort.ToArray())
                        {
                            AmbientEventGameFibersToAbort.Remove(fiber);
                            if (fiber != null)
                            {

                                if (fiber.IsAlive)
                                {

                                    fiber.Abort();
                                }
                            }


                        }
                    }
                }

            });

            GameFiber.StartNew(delegate
            {
                while (true)
                {

                    GameFiber.Yield();

                    if (Albo1125.Common.CommonLibrary.ExtensionMethods.IsKeyDownRightNowComputerCheck(Settings.ParkModifierKey) || (Settings.ParkModifierKey == Keys.None))
                    {
                        if (Albo1125.Common.CommonLibrary.ExtensionMethods.IsKeyDownComputerCheck(Settings.ParkingTicketKey))
                        {
                            ParkingTicket parkingTicket = new ParkingTicket();
                        }
                    }
                    if (Albo1125.Common.CommonLibrary.ExtensionMethods.IsKeyDownRightNowComputerCheck(Settings.DrugsTestModifierKey) || (Settings.DrugsTestModifierKey == Keys.None))
                    {
                        if (Albo1125.Common.CommonLibrary.ExtensionMethods.IsKeyDownComputerCheck(Settings.DrugsTestKey))
                        {
                            if (!PerformingImpairmentTest)
                            {
                                Impairment_Tests.DrugTestKit.testNearestPedForDrugs();
                            }
                        }
                    }
                    if (Albo1125.Common.CommonLibrary.ExtensionMethods.IsKeyDownRightNowComputerCheck(Impairment_Tests.Breathalyzer.BreathalyzerModifierKey) || (Impairment_Tests.Breathalyzer.BreathalyzerModifierKey == Keys.None))
                    {
                        if (Albo1125.Common.CommonLibrary.ExtensionMethods.IsKeyDownComputerCheck(Impairment_Tests.Breathalyzer.BreathalyzerKey))
                        {
                            if (!PerformingImpairmentTest)
                            {
                                Impairment_Tests.Breathalyzer.TestNearestPedForAlcohol();
                            }
                        }
                    }
                    if (Functions.IsPlayerPerformingPullover())
                    {

                        if (Albo1125.Common.CommonLibrary.ExtensionMethods.IsKeyDownRightNowComputerCheck(Settings.TrafficStopFollowModifierKey) || (Settings.TrafficStopFollowModifierKey == Keys.None))
                        {
                            if (Albo1125.Common.CommonLibrary.ExtensionMethods.IsKeyDownComputerCheck(Settings.TrafficStopFollowKey))
                            {
                                if (!isSomeoneFollowing)
                                {
                                    TrafficStopAssist.followMe();
                                }
                                else { isSomeoneFollowing = false; }
                            }
                        }
                        if (Albo1125.Common.CommonLibrary.ExtensionMethods.IsKeyDownRightNowComputerCheck(Settings.TrafficStopMimicModifierKey) || (Settings.TrafficStopMimicModifierKey == Keys.None))
                        {
                            if (Albo1125.Common.CommonLibrary.ExtensionMethods.IsKeyDownComputerCheck(Settings.TrafficStopMimicKey))
                            {
                                if (!isSomeoneFollowing)
                                {
                                    TrafficStopAssist.mimicMe();
                                }
                                else
                                {
                                    isSomeoneFollowing = false;
                                }
                            }
                        }
                        if (Albo1125.Common.CommonLibrary.ExtensionMethods.IsKeyDownRightNowComputerCheck(Settings.CustomPulloverLocationModifierKey) || (Settings.CustomPulloverLocationModifierKey == Keys.None))
                        {
                            if (Albo1125.Common.CommonLibrary.ExtensionMethods.IsKeyDownComputerCheck(Settings.CustomPulloverLocationKey))
                            {
                                if (!isSomeoneFollowing)
                                {
                                    TrafficStopAssist.SetCustomPulloverLocation();
                                }
                                else
                                {
                                    Game.LogTrivial("Already doing custom pullover location.");
                                }
                            }
                        }

                        if (!isSomeoneRunningTheLight)
                        {
                            TrafficStopAssist.checkForceRedLightRun();
                        }
                    }
                }
            });

            while (true)
            {
                GameFiber.Yield();
                TrafficStopAssist.checkForYieldDisable();
                if (Settings.AutoVehicleDoorLock)
                {
                    TrafficStopAssist.LockPlayerDoors();
                }

                VehicleDetails.CheckForTextEntry();
            }


        }
        public static bool IsLSPDFRPluginRunning(string Plugin, Version minversion = null)
        {
            foreach (Assembly assembly in Functions.GetAllUserPlugins())
            {
                AssemblyName an = assembly.GetName(); if (an.Name.ToLower() == Plugin.ToLower())
                {
                    if (minversion == null || an.Version.CompareTo(minversion) >= 0) { return true; }
                }
            }
            return false;
        }


        public static Assembly LSPDFRResolveEventHandler(object sender, ResolveEventArgs args) { foreach (Assembly assembly in Functions.GetAllUserPlugins()) { if (args.Name.ToLower().Contains(assembly.GetName().Name.ToLower())) { return assembly; } } return null; }

        private static int AmbientEventsPassed = 0;
        private static Stopwatch NextEventStopwatch = new Stopwatch();
        private static void SetNextEventStopwatch()
        {
            AmbientEventsPassed++;
            if (AmbientEventsPassed >= Settings.NumberOfAmbientEventsBeforeTimer)
            {
                NextEventStopwatch.Reset();
                NextEventStopwatch.Start();
            }
        }

        internal static void Initialise()
        {
            AppDomain.CurrentDomain.AssemblyResolve += new ResolveEventHandler(LSPDFRResolveEventHandler);
            
            GameFiber.StartNew(delegate
            {
                Game.LogTrivial("Traffic Policer is not in beta.");
                mainLoop();
                Game.LogTrivial("Traffic Policer, developed by Albo1125, has been loaded successfully!");
                GameFiber.Wait(6000);
                Game.DisplayNotification("~b~Traffic Policer~s~, developed by ~b~Albo1125, ~s~has been loaded ~g~successfully.");
            });
        }
    }
}
