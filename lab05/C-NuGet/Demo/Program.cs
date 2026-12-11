using System;
using StudyLog;

var logger = new LabLogger("Lab 05");
Console.WriteLine(logger.Info("Package connected"));
Console.WriteLine(logger.Success("Public API works"));
