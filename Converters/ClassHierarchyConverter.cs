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

            Logger.Verbose($"Found {allClassNames.Count} total classes in SDP");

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

            // Step 2: Identify root classes (classes that are not a child of any other class)
            var rootClassNames = allClassNames.Where(c => !allChildClassNames.Contains(c)).ToList();
            Logger.Verbose($"Identified {rootClassNames.Count} root classes");

            // Step 3: Build tree starting from roots only
            var processedClasses = new HashSet<string>();
            foreach (var rootName in rootClassNames)
            {
                try
                {
                    var node = BuildNodeRecursive(sdpProject, rootName, null, 0, processedClasses, directChildrenMap);
                    rootNodes.Add(node);
                }
                catch (Exception ex)
                {
                    Logger.Warning($"Skipping class {rootName}: {ex.Message}");
                }
            }

            return rootNodes;
        }

        private BrainwareClassNode BuildNodeRecursive(SCBCdrProject sdpProject, string className, BrainwareClassNode parent, int level, HashSet<string> processedClasses, Dictionary<string, List<string>> directChildrenMap)
        {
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

            // Get direct child classes from pre-built map
            if (directChildrenMap.ContainsKey(className))
            {
                foreach (var childName in directChildrenMap[className])
                {
                    if (!processedClasses.Contains(childName))
                    {
                        var childNode = BuildNodeRecursive(sdpProject, childName, node, level + 1, processedClasses, directChildrenMap);
                        node.Children.Add(childNode);
                    }
                }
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

                // Process children (only level 1 - IDP supports max 2-level hierarchy)
                FlattenNodeRecursive(root, flattenedClasses);
            }

            return flattenedClasses;
        }

        private void FlattenNodeRecursive(BrainwareClassNode node, List<BrainwareClassNode> flattenedList)
        {
            foreach (var child in node.Children)
            {
                flattenedList.Add(child);

                if (child.Level == 1)
                {
                    Logger.Verbose($"Added child class: {child.Name} (parent: {node.Name})");
                }
                else if (child.Level >= 2)
                {
                    // Level 2+ classes are flattened: promoted to child of root with concatenated name
                    Logger.Verbose($"Added flattened class: {child.GetFlattenedName()} (originally level {child.Level}, promoted to child of root)");
                }

                // Recurse to process deeper levels
                FlattenNodeRecursive(child, flattenedList);
            }
        }

        private void CreateClassDefinitions(List<BrainwareClassNode> flattenedClasses, IdpConfig idpConfig, string projectName)
        {
            // First pass: create all class definitions and store their IDs
            var classIdMap = new Dictionary<string, string>();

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
                classIdMap[className] = classId;
            }

            // Second pass: create class definitions with parent references
            foreach (var classNode in flattenedClasses)
            {
                if (classNode == null || string.IsNullOrEmpty(classNode.GetFlattenedName()))
                    continue;

                string className = classNode.GetFlattenedName();
                string classId = classIdMap[className];

                // Determine parent class ID
                // Level 1: parent is the direct parent (root)
                // Level 2+: parent is the root ancestor (flattened to be child of root)
                string parentClassId = null;
                if (classNode.Level >= 1 && classNode.Parent != null)
                {
                    var rootAncestor = GetRootAncestor(classNode);
                    string rootName = rootAncestor.GetFlattenedName();
                    if (classIdMap.ContainsKey(rootName))
                    {
                        parentClassId = classIdMap[rootName];
                        Logger.Verbose($"Class {className} has parent: {rootName} (ID: {parentClassId})");
                    }
                }

                var classDefinition = new DocumentClassDefinition
                {
                    ParentClassId = parentClassId,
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

        private BrainwareClassNode GetRootAncestor(BrainwareClassNode node)
        {
            var current = node;
            while (current.Parent != null)
                current = current.Parent;
            return current;
        }

        private string GetNextColorCode()
        {
            string color = colorCodes[colorIndex];
            colorIndex = (colorIndex + 1) % colorCodes.Length;
            return color;
        }
    }
}
