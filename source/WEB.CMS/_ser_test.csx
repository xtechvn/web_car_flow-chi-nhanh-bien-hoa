using System;
using System.Collections.Generic;
using System.Text.Json;
using Entities.ViewModels.Car;
var r = new RegistrationRecord {
  Id = 1, Bookingid = 1, PlateNumber = "30E", text_voice = "a",
  RegistrationTime = DateTimeOffset.Parse("2026-11-11T23:26:00+07:00").DateTime,
  audio_more = new List<AudioMoreItem> { new AudioMoreItem { text_voice_mode = "b", audio_type = 2 } },
  location_type = 4, link_receiver_audio = "https://x/y"
};
try { Console.WriteLine(JsonSerializer.Serialize(r)); }
catch (Exception ex) { Console.WriteLine("FAIL " + ex); }
