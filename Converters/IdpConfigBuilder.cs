using System;
using System.Collections.Generic;
using SCBCdrPROJLib;
using BrainwareToIdpConverter.Models;
using BrainwareToIdpConverter.Utilities;

namespace BrainwareToIdpConverter.Converters
{
    public class IdpConfigBuilder
    {
        private List<IConverter> converters;

        public IdpConfigBuilder()
        {
            converters = new List<IConverter>
            {
                new ClassHierarchyConverter(),
                new FieldConverter()
                // Phase B: Add new ScriptConverter() here
            };
        }

        /// <summary>
        /// Build complete IDP configuration from SDP project
        /// </summary>
        public IdpConfig Build(SCBCdrProject sdpProject, string projectName)
        {
            Logger.Info($"Building IDP configuration for project: {projectName}");

            // Initialize IDP config with base structure
            var idpConfig = InitializeConfig(projectName);

            // Run each converter in sequence
            foreach (var converter in converters)
            {
                try
                {
                    converter.Convert(sdpProject, idpConfig, projectName);
                }
                catch (Exception ex)
                {
                    Logger.Error($"Converter {converter.GetType().Name} failed: {ex.Message}");
                    throw;
                }
            }

            Logger.Info("IDP configuration build complete");
            return idpConfig;
        }

        private IdpConfig InitializeConfig(string projectName)
        {
            var config = new IdpConfig
            {
                Name = projectName,
                Key = DeterministicIdGenerator.GenerateProjectKey(projectName),
                Configuration = new Configuration
                {
                    Profiles = CreateDefaultProfiles(projectName),
                    Classification = new ClassificationConfig(),
                    Extraction = new ExtractionConfig(),
                    Separation = new SeparationConfig(),
                    Packaging = new PackagingConfig()
                }
            };

            return config;
        }

        private ProfilesConfig CreateDefaultProfiles(string projectName)
        {
            // Generate deterministic profile IDs
            string recognitionId = DeterministicIdGenerator.GenerateId(projectName, "profile", "recognition");
            string classificationId = DeterministicIdGenerator.GenerateId(projectName, "profile", "classification");
            string separationId = DeterministicIdGenerator.GenerateId(projectName, "profile", "separation");

            return new ProfilesConfig
            {
                Recognition = new ProfileReference { ProfileId = recognitionId },
                Classification = new ProfileReference { ProfileId = classificationId },
                Extraction = new ProfileReference { ProfileId = classificationId }, // Reuse classification
                Separation = new ProfileReference { ProfileId = separationId }
            };
        }
    }
}
