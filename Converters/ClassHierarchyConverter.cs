using System;
using System.Collections.Generic;
using System.Linq;
using SCBCdrPROJLib;
using BrainwareToIdpConverter.Models;
using BrainwareToIdpConverter.Utilities;

namespace BrainwareToIdpConverter.Converters
{
    public class ClassHierarchyConverter : IConverter
    {
        private SdpProjectWrapper sdpWrapper;
        // Note: This class is not thread-safe due to mutable colorIndex field
        private static readonly string[] colorCodes = { "blue", "green", "purple", "orange" };
        private int colorIndex = 0;

        public ClassHierarchyConverter()
        {
            sdpWrapper = new SdpProjectWrapper();
        }

        public void Convert(SCBCdrProject sdpProject, IdpConfig idpConfig, string projectName)
        {
            Logger.Verbose("Starting class hierarchy conversion...");

            // Build class tree from SDP
            var rootNodes = BuildClassTree(sdpProject);
            Logger.Verbose($"Built class tree with {rootNodes.Count} root classes");

            // Flatten hierarchy and create document class definitions
            var flattenedClasses = FlattenHierarchy(rootNodes);
            Logger.Verbose($"Flattened to {flattenedClasses.Count} classes");

            // Create IDP class definitions
            CreateClassDefinitions(flattenedClasses, idpConfig, projectName);

            Logger.Verbose("Class hierarchy conversion complete");
        }

        private List<BrainwareClassNode> BuildClassTree(SCBCdrProject sdpProject)
        {
            var rootNodes = new List<BrainwareClassNode>();
            var allClassNames = sdpWrapper.GetAllClassNames(sdpProject);
            var processedClasses = new HashSet<string>();

            Logger.Verbose($"Found {allClassNames.Count} total classes in SDP");

            // Build tree by processing only unprocessed classes
            foreach (var className in allClassNames)
            {
                if (processedClasses.Contains(className))
                    continue;

                try
                {
                    var node = BuildNodeRecursive(sdpProject, className, null, 0, processedClasses);
                    if (node.Parent == null) // Root node
                    {
                        rootNodes.Add(node);
                    }
                }
                catch (Exception ex)
                {
                    Logger.Warning($"Skipping class {className}: {ex.Message}");
                }
            }

            return rootNodes;
        }

        private BrainwareClassNode BuildNodeRecursive(SCBCdrProject sdpProject, string className, BrainwareClassNode parent, int level, HashSet<string> processedClasses)
        {
            // Mark as processed immediately
            processedClasses.Add(className);

            var node = new BrainwareClassNode
            {
                Name = className,
                Level = level,
                Parent = parent,
                OriginalPath = BuildPath(parent, className)
            };

            // Get fields for this class
            try
            {
                node.FieldNames = sdpWrapper.GetFieldNames(sdpProject, className);
                Logger.Verbose($"Class {className} has {node.FieldNames.Count} fields");
            }
            catch (Exception ex)
            {
                Logger.Warning($"Failed to get fields for {className}: {ex.Message}");
            }

            // Get child classes
            try
            {
                var subClasses = sdpWrapper.GetSubClasses(sdpProject, className);
                foreach (var subClassName in subClasses)
                {
                    if (!processedClasses.Contains(subClassName))
                    {
                        var childNode = BuildNodeRecursive(sdpProject, subClassName, node, level + 1, processedClasses);
                        node.Children.Add(childNode);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Warning($"Failed to get subclasses for {className}: {ex.Message}");
            }

            return node;
        }

        private string BuildPath(BrainwareClassNode parent, string className)
        {
            if (parent == null)
                return className;
            return $"{parent.OriginalPath}/{className}";
        }

        private List<BrainwareClassNode> FlattenHierarchy(List<BrainwareClassNode> rootNodes)
        {
            var flattenedClasses = new List<BrainwareClassNode>();

            foreach (var root in rootNodes)
            {
                // Add root (level 0)
                flattenedClasses.Add(root);
                Logger.Verbose($"Added root class: {root.Name}");

                // Process children
                FlattenNodeRecursive(root, flattenedClasses);
            }

            return flattenedClasses;
        }

        private void FlattenNodeRecursive(BrainwareClassNode node, List<BrainwareClassNode> flattenedList)
        {
            foreach (var child in node.Children)
            {
                // Add all children (level 1 as-is, level 2+ with flattened names)
                flattenedList.Add(child);

                if (child.Level >= 2)
                {
                    Logger.Verbose($"Added flattened class: {child.GetFlattenedName()} (original: {child.OriginalPath})");
                }
                else
                {
                    Logger.Verbose($"Added level {child.Level} class: {child.Name}");
                }

                // Recurse to descendants
                FlattenNodeRecursive(child, flattenedList);
            }
        }

        private void CreateClassDefinitions(List<BrainwareClassNode> flattenedClasses, IdpConfig idpConfig, string projectName)
        {
            foreach (var classNode in flattenedClasses)
            {
                if (classNode == null)
                {
                    Logger.Warning("Encountered null class node, skipping");
                    continue;
                }

                string className = classNode.GetFlattenedName();
                if (string.IsNullOrEmpty(className))
                {
                    Logger.Warning($"Class node has no name, skipping");
                    continue;
                }

                string classId = DeterministicIdGenerator.GenerateId(projectName, "class", className);

                var classDefinition = new DocumentClassDefinition
                {
                    Id = classId,
                    Name = className,
                    Description = $"Document class imported from Brainware: {className}",
                    ColorCode = GetNextColorCode()
                };

                // Add to all required sections
                idpConfig.Configuration.Classification.DocumentClassDefinitions.Add(classDefinition);
                idpConfig.Configuration.Separation.DocumentClassDefinitions.Add(classDefinition);
                idpConfig.Configuration.Packaging.DocumentClassDefinitions.Add(new PackagingClassDefinition
                {
                    Id = classId
                });

                Logger.Verbose($"Created IDP class definition: {className} (ID: {classId})");
            }
        }

        private string GetNextColorCode()
        {
            string color = colorCodes[colorIndex];
            colorIndex = (colorIndex + 1) % colorCodes.Length;
            return color;
        }
    }
}
