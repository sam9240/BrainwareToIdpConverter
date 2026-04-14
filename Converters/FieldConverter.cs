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
            var allClassNames = sdpWrapper.GetAllClassNames(sdpProject);

            // Step 1: Discover direct parent-child relationships
            var directChildrenMap = new Dictionary<string, List<string>>();
            var allChildClassNames = new HashSet<string>();

            foreach (var className in allClassNames)
            {
                try
                {
                    var directChildren = sdpWrapper.GetDirectSubClasses(sdpProject, className);
                    directChildrenMap[className] = directChildren;
                    foreach (var child in directChildren)
                    {
                        allChildClassNames.Add(child);
                    }
                }
                catch (Exception ex)
                {
                    Logger.Warning($"Failed to get subclasses for {className}: {ex.Message}");
                    directChildrenMap[className] = new List<string>();
                }
            }

            // Step 2: Identify root classes (not a child of any other class)
            var rootClassNames = allClassNames.Where(c => !allChildClassNames.Contains(c)).ToList();

            // Step 3: Build tree from roots and cache all nodes
            var processedClasses = new HashSet<string>();
            foreach (var rootName in rootClassNames)
            {
                try
                {
                    var node = BuildClassNode(sdpProject, rootName, null, 0, processedClasses, directChildrenMap);
                    CacheNodeRecursive(node);
                }
                catch (Exception ex)
                {
                    Logger.Warning($"Failed to build node for class {rootName}: {ex.Message}");
                }
            }
        }

        private BrainwareClassNode BuildClassNode(SCBCdrProject sdpProject, string className, BrainwareClassNode parent, int level, HashSet<string> processedClasses, Dictionary<string, List<string>> directChildrenMap)
        {
            processedClasses.Add(className);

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
            catch (Exception ex)
            {
                Logger.Verbose($"No fields found for class {className}: {ex.Message}");
                node.FieldNames = new List<string>();
            }

            // Get direct children from pre-built map
            if (directChildrenMap.ContainsKey(className))
            {
                foreach (var childName in directChildrenMap[className])
                {
                    if (!processedClasses.Contains(childName))
                    {
                        var childNode = BuildClassNode(sdpProject, childName, node, level + 1, processedClasses, directChildrenMap);
                        node.Children.Add(childNode);
                    }
                }
            }

            return node;
        }

        private void CacheNodeRecursive(BrainwareClassNode node)
        {
            // Cache by original name
            classNodeCache[node.Name] = node;

            // Also cache by flattened name for level 2+ classes
            if (node.NeedsFlattening())
            {
                string flattenedName = node.GetFlattenedName();
                classNodeCache[flattenedName] = node;
            }

            foreach (var child in node.Children)
            {
                CacheNodeRecursive(child);
            }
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
            if (classNode == null)
            {
                Logger.Warning($"Class node for {className} is null, skipping fields");
                return;
            }

            var inheritedFields = classNode.GetInheritedFields();

            Logger.Verbose($"Class {className} has {inheritedFields.Count} inherited fields");

            if (inheritedFields.Count == 0)
            {
                Logger.Verbose($"Class {className} has no fields, skipping");
                return;
            }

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
            string idString = DeterministicIdGenerator.GenerateId("formmodel", "key", className);
            string suffix = idString.Length >= 5 ? idString.Substring(0, 5) : idString;
            return $"{key}-{suffix}";
        }
    }
}
