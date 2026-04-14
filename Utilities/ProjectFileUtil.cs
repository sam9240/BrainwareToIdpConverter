using System;
using System.Collections.Generic;
using SCBCdrPROJLib;

namespace InvoiceBA.ProjectFileUpgrade
{
    /// <summary>
    /// Minimal implementation of ProjectFileUtil for BrainwareToIdpConverter
    /// Only includes methods required for conversion - no BTE or advanced features
    /// </summary>
    public class ProjectFileUtil : IProjectFileUtil
    {
        /// <summary>
        /// Load cedar project file from a specified path
        /// </summary>
        public SCBCdrProject Get_LoadCedarProject(string path, SCBCdrPROJLib.CdrLoadMode cdrLoad)
        {
            try
            {
                SCBCdrProject cedarProject = new SCBCdrProject();
                cedarProject.LoadEx(path, cdrLoad);
                return cedarProject;
            }
            catch (Exception e)
            {
                throw new Exception("Failed to load cedar project from path : " + path + ". Error : " + e.Message);
            }
        }

        /// <summary>
        /// Get the list of all classes from a project file
        /// </summary>
        public List<string> GetAllClassNames(SCBCdrProject projectFile)
        {
            List<string> classNames = new List<string>();
            try
            {
                int count = projectFile.AllClasses.Count;
                for (int i = 1; i <= count; i++)
                {
                    classNames.Add(projectFile.AllClasses.ItemName[i]);
                }
                return classNames;
            }
            catch (Exception e)
            {
                throw new Exception("Failed to retrieve all the class name from the project file. Error : " + e.Message);
            }
        }

        /// <summary>
        /// Get all subclasses (derived classes) for a specific class
        /// </summary>
        public List<string> GetAllSubClassses(SCBCdrProject projectFile, string classname)
        {
            List<string> derivedclasses = new List<string>();
            try
            {
                SCBCdrDocClass docClass = projectFile.AllClasses.ItemByName[classname];
                Stack<SCBCdrDocClass> stack = new Stack<SCBCdrDocClass>();
                stack.Push(docClass);
                while (stack.Count > 0)
                {
                    SCBCdrDocClass topdocclass = stack.Pop();
                    int count = topdocclass.DerivedDocClasses.Count;
                    for (int i = 1; i <= count; i++)
                    {
                        derivedclasses.Add(topdocclass.DerivedDocClasses.ItemName[i]);
                        stack.Push(topdocclass.DerivedDocClasses.Item[i]);
                    }
                }
                return derivedclasses;
            }
            catch (Exception e)
            {
                throw new Exception("Failed to retrieve all the derived classes from the parent class " + classname + ". Error : " + e.Message);
            }
        }

        /// <summary>
        /// Get the list of all the fields from a specific class
        /// </summary>
        public List<string> GetAllFieldNames(SCBCdrProject projectFile, string className)
        {
            try
            {
                List<string> fieldNames = new List<string>();
                SCBCdrDocClass tempDocClass = projectFile.AllClasses.ItemByName[className];
                int count = tempDocClass.Fields.Count;
                for (int i = 1; i <= count; i++)
                {
                    fieldNames.Add(tempDocClass.Fields.ItemName[i]);
                }
                return fieldNames;
            }
            catch (Exception e)
            {
                throw new Exception("Failed to retrieve all the fields from class : " + className + ". Error : " + e.Message);
            }
        }

        /// <summary>
        /// Get only direct (immediate) child classes for a specific class
        /// Unlike GetAllSubClassses which traverses all descendants via DFS,
        /// this returns only the immediate DerivedDocClasses
        /// </summary>
        public List<string> GetDirectSubClasses(SCBCdrProject projectFile, string classname)
        {
            List<string> directChildren = new List<string>();
            try
            {
                SCBCdrDocClass docClass = projectFile.AllClasses.ItemByName[classname];
                int count = docClass.DerivedDocClasses.Count;
                for (int i = 1; i <= count; i++)
                {
                    directChildren.Add(docClass.DerivedDocClasses.ItemName[i]);
                }
                return directChildren;
            }
            catch (Exception e)
            {
                throw new Exception("Failed to retrieve direct subclasses from class " + classname + ". Error : " + e.Message);
            }
        }

        /// <summary>
        /// Get winwrap script code from a specific class.
        /// To get project level script, classname should be NULL
        /// </summary>
        public string GetScriptPage(SCBCdrProject sourceCedarProject, string classname)
        {
            try
            {
                string classLevelScriptPage = "";
                SCBCdrScriptAccess sCBCdrScriptAccess = (SCBCdrScriptAccess)sourceCedarProject;
                sCBCdrScriptAccess.GetPageCode(classname, ref classLevelScriptPage);
                return classLevelScriptPage;
            }
            catch (Exception e)
            {
                throw new Exception("Failed to get winwrap scripts from the class " + classname + ". Error : " + e.Message);
            }
        }
    }
}
