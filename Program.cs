using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using BrainwareToIdpConverter.Converters;
using BrainwareToIdpConverter.Models;
using BrainwareToIdpConverter.Utilities;
using BrainwareToIdpConverter.Exceptions;

namespace BrainwareToIdpConverter
{
    class Program
    {
        static int Main(string[] args)
        {
            try
            {
                // Parse arguments
                if (!ParseArguments(args, out string inputPath, out string outputPath, out bool verbose))
                {
                    PrintUsage();
                    return 3; // Invalid arguments
                }

                Logger.VerboseMode = verbose;

                // Execute conversion
                return ConvertSdpToIdp(inputPath, outputPath);
            }
            catch (Exception ex)
            {
                Logger.Error($"Unexpected error: {ex.Message}");
                Logger.Verbose(ex.StackTrace);
                return 2; // Conversion error
            }
        }

        static bool ParseArguments(string[] args, out string inputPath, out string outputPath, out bool verbose)
        {
            inputPath = null;
            outputPath = null;
            verbose = false;

            if (args.Length < 2 || args.Length > 3)
            {
                return false;
            }

            inputPath = args[0];
            outputPath = args[1];

            if (args.Length == 3)
            {
                if (args[2] == "--verbose" || args[2] == "-v")
                {
                    verbose = true;
                }
                else
                {
                    return false;
                }
            }

            return true;
        }

        static void PrintUsage()
        {
            Console.WriteLine("Brainware to IDP Converter");
            Console.WriteLine();
            Console.WriteLine("Usage:");
            Console.WriteLine("  BrainwareToIdpConverter.exe <input.sdp> <output.json> [--verbose]");
            Console.WriteLine();
            Console.WriteLine("Arguments:");
            Console.WriteLine("  <input.sdp>   Path to Brainware SDP project file");
            Console.WriteLine("  <output.json> Path to output IDP JSON config file");
            Console.WriteLine("  --verbose     Enable detailed logging (optional)");
            Console.WriteLine();
            Console.WriteLine("Exit Codes:");
            Console.WriteLine("  0 = Success");
            Console.WriteLine("  1 = File not found");
            Console.WriteLine("  2 = Conversion error");
            Console.WriteLine("  3 = Invalid arguments");
        }

        static int ConvertSdpToIdp(string inputPath, string outputPath)
        {
            Logger.Info($"Input:  {inputPath}");
            Logger.Info($"Output: {outputPath}");
            Logger.Info("");

            try
            {
                // Validate input file exists
                if (!File.Exists(inputPath))
                {
                    Logger.Error($"Input file not found: {inputPath}");
                    return 1;
                }

                // Load SDP project
                Logger.Info("Loading SDP project...");
                var sdpWrapper = new SdpProjectWrapper();
                var sdpProject = sdpWrapper.LoadProject(inputPath);
                string projectName = sdpWrapper.GetProjectName(inputPath);
                Logger.Verbose($"Project name: {projectName}");

                // Build IDP configuration
                Logger.Info("Converting to IDP configuration...");
                var builder = new IdpConfigBuilder();
                var idpConfig = builder.Build(sdpProject, projectName);

                // Serialize to JSON
                Logger.Info("Writing output file...");
                var json = SerializeToJson(idpConfig);
                File.WriteAllText(outputPath, json);

                // Print statistics
                int classCount = idpConfig.Configuration.Classification.DocumentClassDefinitions.Count;
                int fieldCount = 0;
                foreach (var fieldsByClass in idpConfig.Configuration.Extraction.FieldDefinitionsByClass)
                {
                    fieldCount += fieldsByClass.FieldDefinitions.Count;
                }

                Logger.Info("");
                Logger.Success($"Conversion completed successfully!");
                Logger.Info($"Classes: {classCount}");
                Logger.Info($"Fields:  {fieldCount}");
                Logger.Info($"Output:  {outputPath}");

                return 0; // Success
            }
            catch (SdpLoadException ex)
            {
                Logger.Error($"Failed to load SDP file: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Logger.Error($"Inner exception: {ex.InnerException.Message}");
                    Logger.Verbose($"Inner exception type: {ex.InnerException.GetType().FullName}");
                    Logger.Verbose($"Inner exception stack trace: {ex.InnerException.StackTrace}");
                }
                return 1;
            }
            catch (ConversionException ex)
            {
                Logger.Error($"Conversion failed: {ex.Message}");
                Logger.Verbose(ex.StackTrace);
                return 2;
            }
            catch (IOException ex)
            {
                Logger.Error($"Failed to write output file: {ex.Message}");
                return 2;
            }
        }

        static string SerializeToJson(IdpConfig idpConfig)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            return JsonSerializer.Serialize(idpConfig, options);
        }
    }
}
