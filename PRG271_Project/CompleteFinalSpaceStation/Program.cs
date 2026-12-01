using System;
using System.Collections.Generic;

namespace ProjectSpaceStation
{
    internal static class Program
    {
        private static void Main(string[] args)
        {
            StationMonitor monitor = null;

            try
            {
                Logger.Log("System booting.");

                LifeSupportSystem lifeSupport = new LifeSupportSystem("LS-01", 25.0, 15.0);
                StationModule labModule = new StationModule(
                    "MOD-01", "Science Lab", 80.0, 45.0, isEssential: false);
                SupplyPod supply = new SupplyPod("POD-99", "Resupply Alpha", 50.0, 120);
                Astronaut commander = new Astronaut("A-99", "Dave", "Commander");
                Astronaut evaSpecialist = new Astronaut("A-100", "EVA Specialist", "Specialist");

                List<Astronaut> crew = new List<Astronaut> { commander, evaSpecialist };
                List<IEntity> allEntities = new List<IEntity>
                {
                    lifeSupport, labModule, supply, commander, evaSpecialist
                };

                List<IPowerConsumer> consumers = new List<IPowerConsumer> { labModule };
                monitor = new StationMonitor(lifeSupport);
                PowerManager powerManager = new PowerManager(consumers, monitor);
                monitor.CriticalOxygenAlert += powerManager.OnCriticalOxygenAlert;
                monitor.CriticalOxygenAlert += (message, level) =>
                    Logger.Log(message + " " + level.ToString("F1") + "%");
                monitor.Start();

                bool isRunning = true;
                while (isRunning)
                {
                    Console.WriteLine();
                    Console.WriteLine("--- ORBITAL COMMAND CONSOLE ---");
                    Console.WriteLine("1. Check station status");
                    Console.WriteLine("2. Dock resupply pod");
                    Console.WriteLine("3. Start EVA");
                    Console.WriteLine("4. End EVA");
                    Console.WriteLine("5. Exit system");
                    Console.WriteLine("6. Hire astronaut");
                    Console.WriteLine("7. Remove astronaut");
                    Console.Write("Select option: ");

                    string choice = Console.ReadLine();
                    if (choice == null)
                        break;

                    switch (choice.Trim())
                    {
                        case "1":
                            ClearConsole();
                            Console.WriteLine("--- SYSTEM STATUS ---");
                            foreach (IEntity entity in allEntities)
                                Console.WriteLine(entity.GetStatus());
                            Console.WriteLine("Crew roster: " + crew.Count + " astronaut(s)");
                            break;

                        case "2":
                            ClearConsole();
                            if (supply.IsDocked)
                            {
                                Console.WriteLine("The supply pod has already been docked.");
                                break;
                            }

                            supply.MarkDocked();
                            monitor.ReplenishOxygen(supply.OxygenCargo);
                            Console.WriteLine("Supply pod docked. Oxygen reserve replenished.");
                            Logger.Log("Supply pod docked; oxygen replenished.");
                            break;

                        case "3":
                            ClearConsole();
                            Console.Write("Enter EVA buddy ID: ");
                            string buddyId = Console.ReadLine();
                            Astronaut buddy = crew.Find(
                                member => string.Equals(member.Id, buddyId, StringComparison.OrdinalIgnoreCase));

                            if (buddy == null)
                            {
                                Console.WriteLine("EVA buddy not found in the active crew roster.");
                                break;
                            }
                            if (ReferenceEquals(buddy, commander) || !buddy.IsOnDuty || buddy.IsOnEva)
                            {
                                Console.WriteLine("The selected crew member is not available as an EVA buddy.");
                                break;
                            }

                            try
                            {
                                commander.StartEva(buddy.Id);
                                Console.WriteLine("EVA started. Buddy assigned: " + buddy.Name);
                                Logger.Log("EVA started for " + commander.Id + " with buddy " + buddy.Id + ".");
                            }
                            catch (SpaceStationException ex)
                            {
                                Console.WriteLine("[EVA FAILED] " + ex.Message);
                                Logger.Log("EVA error: " + ex.Message);
                            }
                            break;

                        case "4":
                            ClearConsole();
                            if (commander.EndEva())
                            {
                                Console.WriteLine("EVA ended safely.");
                                Logger.Log("EVA ended for " + commander.Id + ".");
                            }
                            break;

                        case "5":
                            isRunning = false;
                            break;

                        case "6":
                            ClearConsole();
                            Console.Write("Enter new astronaut ID: ");
                            string newId = Console.ReadLine();
                            Console.Write("Enter new astronaut name: ");
                            string newName = Console.ReadLine();

                            try
                            {
                                if (string.IsNullOrWhiteSpace(newId) || string.IsNullOrWhiteSpace(newName))
                                    throw new SpaceStationException("Astronaut ID and name are required.");

                                if (crew.Exists(member => string.Equals(
                                    member.Id, newId.Trim(), StringComparison.OrdinalIgnoreCase)))
                                    throw new SpaceStationException("An astronaut with that ID already exists.");

                                Astronaut rookie = new Astronaut(newId.Trim(), newName.Trim(), "Rookie");
                                crew.Add(rookie);
                                allEntities.Add(rookie);
                                Console.WriteLine(rookie.Name + " has boarded the station.");
                                Logger.Log("Crew member added: " + rookie.Id + ".");
                            }
                            catch (SpaceStationException ex)
                            {
                                Console.WriteLine("Unable to add crew member: " + ex.Message);
                                Logger.Log("Crew addition rejected: " + ex.Message);
                            }
                            finally
                            {
                                Logger.Log("Crew roster update attempted. Current count: " + crew.Count + ".");
                            }
                            break;

                        case "7":
                            ClearConsole();
                            Console.Write("Enter astronaut ID to remove: ");
                            string removeId = Console.ReadLine();
                            Astronaut toRemove = crew.Find(
                                member => string.Equals(member.Id, removeId, StringComparison.OrdinalIgnoreCase));

                            if (toRemove == null)
                            {
                                Console.WriteLine("Astronaut not found. Check the ID and try again.");
                            }
                            else if (toRemove.IsOnEva)
                            {
                                Console.WriteLine("An astronaut cannot be removed while on EVA.");
                            }
                            else if (ReferenceEquals(toRemove, commander))
                            {
                                Console.WriteLine("The active commander cannot be removed from this simulation.");
                            }
                            else
                            {
                                crew.Remove(toRemove);
                                allEntities.Remove(toRemove);
                                Console.WriteLine(toRemove.Name + " has left the station.");
                                Logger.Log("Crew member removed: " + toRemove.Id + ".");
                            }
                            break;

                        default:
                            Console.WriteLine("Invalid option. Choose a number from 1 to 7.");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("System error: " + ex.Message);
                Logger.Log("SYSTEM ERROR: " + ex);
            }
            finally
            {
                if (monitor != null)
                    monitor.Stop();

                Logger.Log("System shut down.");
                Console.WriteLine("Orbital Command Console shut down.");
            }
        }

        private static void ClearConsole()
        {
            if (!Console.IsInputRedirected && !Console.IsOutputRedirected)
                Console.Clear();
        }
    }
}