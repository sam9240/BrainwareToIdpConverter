using System;
using System.Collections.Generic;
using System.IO;
using InvoiceBA.ProjectFileUpgrade;
using SCBCdrPROJLib;
using BrainwareToIdpConverter.Exceptions;

namespace BrainwareToIdpConverter.Utilities
{
    public class SdpProjectWrapper
    {
        private readonly IProjectFileUtil projectFileUtil;

        public SdpProjectWrapper()
        {
            projectFileUtil = new ProjectFileUtil();
        }

        /// <summary>
        /// Load SDP project file from path
        /// </summary>
        public SCBCdrProject LoadProject(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("File path cannot be null or empty", nameof(filePath));
            }

            if (!File.Exists(filePath))
            {
                throw new SdpLoadException($"SDP file not found: {filePath}");
            }

            try
            {
                Logger.Verbose($"Loading SDP file: {filePath}");
                var project = projectFileUtil.Get_LoadCedarProject(filePath, CdrLoadMode.CdrLoadModeReadWrite);
                Logger.Verbose("SDP file loaded successfully");
                return project;
            }
            catch (Exception ex)
            {
                Logger.Verbose($"Failed to load SDP file: {filePath}");
                throw new SdpLoadException($"Failed to load SDP file: {filePath}", ex);
            }
        }

        /// <summary>
        /// Get all root class names from project
        /// </summary>
        public List<string> GetAllClassNames(SCBCdrProject project)
        {
            if (project == null)
            {
                throw new ArgumentNullException(nameof(project));
            }

            try
            {
                return projectFileUtil.GetAllClassNames(project);
            }
            catch (Exception ex)
            {
                throw new ConversionException("Failed to retrieve class names from SDP", ex);
            }
        }

        /// <summary>
        /// Get all field names for a specific class
        /// </summary>
        public List<string> GetFieldNames(SCBCdrProject project, string className)
        {
            if (project == null)
            {
                throw new ArgumentNullException(nameof(project));
            }
            if (string.IsNullOrWhiteSpace(className))
            {
                throw new ArgumentException("Class name cannot be null or empty", nameof(className));
            }

            try
            {
                return projectFileUtil.GetAllFieldNames(project, className);
            }
            catch (Exception ex)
            {
                throw new ConversionException($"Failed to retrieve fields for class: {className}", ex);
            }
        }

        /// <summary>
        /// Get all subclasses (derived classes) for a specific class
        /// </summary>
        public List<string> GetSubClasses(SCBCdrProject project, string className)
        {
            if (project == null)
            {
                throw new ArgumentNullException(nameof(project));
            }
            if (string.IsNullOrWhiteSpace(className))
            {
                throw new ArgumentException("Class name cannot be null or empty", nameof(className));
            }

            try
            {
                return projectFileUtil.GetAllSubClassses(project, className);
            }
            catch (Exception ex)
            {
                throw new ConversionException($"Failed to retrieve subclasses for class: {className}", ex);
            }
        }

        /// <summary>
        /// Get only direct (immediate) child classes for a specific class
        /// </summary>
        public List<string> GetDirectSubClasses(SCBCdrProject project, string className)
        {
            if (project == null)
            {
                throw new ArgumentNullException(nameof(project));
            }
            if (string.IsNullOrWhiteSpace(className))
            {
                throw new ArgumentException("Class name cannot be null or empty", nameof(className));
            }

            try
            {
                return projectFileUtil.GetDirectSubClasses(project, className);
            }
            catch (Exception ex)
            {
                throw new ConversionException($"Failed to retrieve direct subclasses for class: {className}", ex);
            }
        }

        /// <summary>
        /// Get WinWrap script for a class (for Phase B)
        /// </summary>
        public string GetScriptPage(SCBCdrProject project, string className)
        {
            if (project == null)
            {
                throw new ArgumentNullException(nameof(project));
            }
            if (string.IsNullOrWhiteSpace(className))
            {
                throw new ArgumentException("Class name cannot be null or empty", nameof(className));
            }

            try
            {
                return projectFileUtil.GetScriptPage(project, className);
            }
            catch (Exception ex)
            {
                Logger.Warning($"Failed to retrieve script for class: {className}");
                throw new ConversionException($"Failed to retrieve script for class: {className}", ex);
            }
        }

        /// <summary>
        /// Extract project name from file path
        /// </summary>
        public string GetProjectName(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("File path cannot be null or empty", nameof(filePath));
            }
            return Path.GetFileNameWithoutExtension(filePath);
        }
    }
}
