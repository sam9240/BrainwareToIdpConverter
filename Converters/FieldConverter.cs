using System;
using System.Collections.Generic;
using System.Linq;
using SCBCdrPROJLib;
using BrainwareToIdpConverter.Models;
using BrainwareToIdpConverter.Utilities;

namespace BrainwareToIdpConverter.Converters
{
    public class FieldConverter : IConverter
    {
        private SdpProjectWrapper sdpWrapper;
        private Dictionary<string, BrainwareClassNode> classNodeCache;

        public FieldConverter()
        {
            sdpWrapper = new SdpProjectWrapper();
            classNodeCache = new Dictionary<string, BrainwareClassNode>();
        }

        public void Convert(SCBCdrProject sdpProject, IdpConfig idpConfig, string projectName)
        {
            Logger.Verbose("Starting field conversion...");

            // Build class node cache for inheritance resolution
            BuildClassNodeCache(sdpProject, idpConfig);

            // Create field definitions for each class
            foreach (var classDefinition in idpConfig.Configuration.Classification.DocumentClassDefinitions)
            {
                CreateFieldDefinitions(classDefinition, idpConfig, projectName, sdpProject);
            }

            Logger.Verbose("Field conversion complete");
        }

        private void BuildClassNodeCache(SCBCdrProject sdpProject, IdpConfig idpConfig)
        {
            // Rebuild the class tree to get inheritance information
            var allClassNames = sdpWrapper.GetAllClassNames(sdpProject);

            foreach (var className in allClassNames)
            {
                try
                {
                    var node = BuildClassNode(sdpProject, className);
                    classNodeCache[node.GetFlattenedName()] = node;
                }
                catch (Exception ex)
                {
                    Logger.Warning($"Failed to build node for class {className}: {ex.Message}");
                }
            }
        }

        private BrainwareClassNode BuildClassNode(SCBCdrProject sdpProject, string className, BrainwareClassNode parent = null, int level = 0)
        {
            var node = new BrainwareClassNode
            {
                Name = className,
                Level = level,
                Parent = parent
            };

            // Get fields
            try
            {
                node.FieldNames = sdpWrapper.GetFieldNames(sdpProject, className);
            }
            catch
            {
                node.FieldNames = new List<string>();
            }

            // Get children
            try
            {
                var subClasses = sdpWrapper.GetSubClasses(sdpProject, className);
                foreach (var subClassName in subClasses)
                {
                    var childNode = BuildClassNode(sdpProject, subClassName, node, level + 1);
                    node.Children.Add(childNode);
                }
            }
            catch
            {
                // No children
            }

            return node;
        }

        private void CreateFieldDefinitions(DocumentClassDefinition classDefinition, IdpConfig idpConfig, string projectName, SCBCdrProject sdpProject)
        {
            string className = classDefinition.Name;

            if (!classNodeCache.ContainsKey(className))
            {
                Logger.Warning($"No class node found for {className}, skipping fields");
                return;
            }

            var classNode = classNodeCache[className];
            var inheritedFields = classNode.GetInheritedFields();

            Logger.Verbose($"Class {className} has {inheritedFields.Count} inherited fields");

            var fieldDefinitions = new List<FieldDefinition>();

            foreach (var fieldName in inheritedFields)
            {
                string fieldId = DeterministicIdGenerator.GenerateId(projectName, "field", $"{className}.{fieldName}");

                var fieldDefinition = new FieldDefinition
                {
                    Id = fieldId,
                    Name = fieldName,
                    Description = $"Field imported from Brainware: {fieldName}",
                    DataType = "Text",
                    DataSourceType = "TextLayout"
                };

                fieldDefinitions.Add(fieldDefinition);
                Logger.Verbose($"  Added field: {fieldName} (ID: {fieldId})");
            }

            // Create FieldDefinitionsByClass entry
            var fieldsByClass = new FieldDefinitionsByClass
            {
                DocumentClassId = classDefinition.Id,
                FieldDefinitions = fieldDefinitions,
                FormModelKey = GenerateFormModelKey(className)
            };

            idpConfig.Configuration.Extraction.FieldDefinitionsByClass.Add(fieldsByClass);
        }

        private string GenerateFormModelKey(string className)
        {
            string key = className.ToLower().Replace("_", "-");
            string suffix = DeterministicIdGenerator.GenerateId("formmodel", "key", className).Substring(0, 5);
            return $"{key}-{suffix}";
        }
    }
}
