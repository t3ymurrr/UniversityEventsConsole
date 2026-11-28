using UniversityEventsConsole.Exceptions;
using UniversityEventsConsole.Models;
using UniversityEventsConsole.Services;

namespace UniversityEventsConsole
{
    internal class Program
    {
        private static readonly List<Event> Events = new();
        private static int _nextId = 1;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n--- Universitet Tədbirlərinin İdarə Edilməsi ---");
                Console.WriteLine("1. Yeni tədbir əlavə et");
                Console.WriteLine("2. Bütün tədbirləri göstər");
                Console.WriteLine("3. ID-yə görə tədbiri tap");
                Console.WriteLine("4. Çıxış");
                Console.Write("Seçiminiz: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddEvent();
                        break;
                    case "2":
                        ListAllEvents();
                        break;
                    case "3":
                        FindEventById();
                        break;
                    case "4":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Yanlış seçim! Zəhmət olmasa 1-4 arası rəqəm daxil edin.");
                        break;
                }
            }
        }

        private static void AddEvent()
        {
            try
            {
                Console.Write("Tədbirin adı: ");
                string? name = Console.ReadLine();

                Console.Write("Tədbirin tarixi (yyyy-MM-dd HH:mm): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime eventDate))
                {
                    throw new InvalidEventException("Tarix formatı yanlışdır.");
                }

                Console.Write("Maksimum iştirakçı sayı: ");
                if (!int.TryParse(Console.ReadLine(), out int maxParticipants))
                {
                    throw new FormatException("İştirakçı sayı rəqəm olmalıdır.");
                }

                ValidateEvent(name, eventDate, maxParticipants);

                var newEvent = new Event
                {
                    Id = _nextId++,
                    Name = name!.Trim(),
                    EventDate = eventDate,
                    MaxParticipants = maxParticipants
                };

                Events.Add(newEvent);
                Console.WriteLine("Tədbir uğurla əlavə edildi!");
                FileLogger.Log("Add Event", true);
            }
            catch (InvalidEventException ex)
            {
                Console.WriteLine($"[Validasiya Xətası]: {ex.Message}");
                FileLogger.Log("Add Event", false, ex.Message);
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"[Format Xətası]: {ex.Message}");
                FileLogger.Log("Add Event", false, ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Gözlənilməz Xəta]: {ex.Message}");
                FileLogger.Log("Add Event", false, ex.Message);
            }
            finally
            {
                Console.WriteLine("Əməliyyat prosesi tamamlandı.");
            }
        }

        private static void ListAllEvents()
        {
            try
            {
                if (Events.Count == 0)
                {
                    Console.WriteLine("Sistemdə heç bir tədbir yoxdur.");
                    FileLogger.Log("List Events", true);
                    return;
                }

                Console.WriteLine("\n--- Mövcud Tədbirlər ---");
                foreach (var ev in Events)
                {
                    Console.WriteLine(ev);
                }
                FileLogger.Log("List Events", true);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xəta baş verdi: {ex.Message}");
                FileLogger.Log("List Events", false, ex.Message);
            }
            finally
            {
                Console.WriteLine("Siyahılama əməliyyatı yekunlaşdı.");
            }
        }

        private static void FindEventById()
        {
            try
            {
                Console.Write("Axtarılan tədbirin ID-si: ");
                string? input = Console.ReadLine();


                int id = int.Parse(input ?? string.Empty);

                var foundEvent = Events.FirstOrDefault(e => e.Id == id);
                if (foundEvent == null)
                {
                    throw new KeyNotFoundException("Event not found");
                }

                Console.WriteLine($"Tapılan tədbir -> {foundEvent}");
                FileLogger.Log("Find Event", true);
            }
            catch (FormatException)
            {
                string msg = "ID yalnız rəqəmdən ibarət olmalıdır.";
                Console.WriteLine($"[Xəta]: {msg}");
                FileLogger.Log("Find Event", false, msg);
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine($"[Xəta]: Tədbir tapılmadı ({ex.Message}).");
                FileLogger.Log("Find Event", false, ex.Message);
            }
            catch (Exception ex)

            {
                Console.WriteLine($"[Xəta]: {ex.Message}");
                FileLogger.Log("Find Event", false, ex.Message);
            }
            finally
            {
                Console.WriteLine("Axtarış prosesi tamamlandı.");
            }
        }

        private static void ValidateEvent(string? name, DateTime eventDate, int maxParticipants)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidEventException("Tədbirin adı boş ola bilməz.");
            }

            if (maxParticipants <= 0)
            {
                throw new InvalidEventException("Maksimum iştirakçı sayı 0 və ya mənfi ola bilməz.");
            }

            if (eventDate < DateTime.Now)
            {
                throw new InvalidEventException("Tədbirin tarixi keçmiş tarix ola bilməz.");
            }
        }
    }
}